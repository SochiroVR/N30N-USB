using System;
using System.IO;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace N30N {
interface ILink:IDisposable { Channel Open(string service); }
abstract class Channel:IDisposable {
    internal abstract byte[] Read();
    internal abstract void Send(byte[] buffer);
    public abstract void Dispose();
}
static class Bytes {
    internal static readonly Encoding Utf=new UTF8Encoding(false,true);
    internal static byte[] Text(string t){return Utf.GetBytes(t);}
    internal static uint Tag(string t){return BitConverter.ToUInt32(Text(t),0);}
    internal static byte[] Join(params byte[][] arrays){
        int n=arrays.Sum(x=>x.Length);var result=new byte[n];int pos=0;
        foreach(var b in arrays){Buffer.BlockCopy(b,0,result,pos,b.Length);pos+=b.Length;}
        return result;
    }
    internal static byte[] Words(params uint[] nums){var b=new byte[4*nums.Length];Buffer.BlockCopy(nums,0,b,0,b.Length);return b;}
}
sealed class DeviceKey : IDisposable {
    readonly RSACryptoServiceProvider rsa;
    public DeviceKey(){
        var parms=new CspParameters(24){KeyContainerName="N30N.USB.Frame.1",Flags=CspProviderFlags.UseNonExportableKey|CspProviderFlags.NoPrompt};
        rsa=new RSACryptoServiceProvider(2048,parms);
    }
    internal byte[] Sign(byte[] token) {
        if(token.Length!=20)throw new IOException("Unbekannte USB-Anmeldung.");
        return rsa.SignHash(token,"1.3.14.3.2.26");
    }
    internal byte[] PublicKey(){return Encode(rsa.ExportParameters(false));}
    // Serialize the public OS key to the Android wire format. Private material stays in Windows.
    internal static byte[] Encode(RSAParameters p){
        if(p.Modulus.Length!=256||!p.Exponent.SequenceEqual(new byte[]{1,0,1}))throw new IOException("USB-Schlüsselformat nicht unterstützt.");
        byte[] little=p.Modulus.Reverse().ToArray();
        BigInteger n=new BigInteger(Bytes.Join(little,new byte[]{0}));
        var square=BigInteger.ModPow(2,4096,n).ToByteArray();
        Array.Resize(ref square,256);
        var radix=BigInteger.One<<32;
        var factor=(uint)(radix-BigInteger.ModPow(n,(BigInteger.One<<31)-1,radix));
        var data=Bytes.Join(Bytes.Words(64,factor),little,square,Bytes.Words(65537));
        return Bytes.Text(Convert.ToBase64String(data)+" N30N@Windows\0");
    }
    public void Dispose(){rsa.Dispose();}
}
sealed class Direct : ILink {
    readonly IWire wire;uint size=262144,id;
    static readonly uint Connect=Bytes.Tag("CNXN"),Auth=Bytes.Tag("AUTH"),OpenId=Bytes.Tag("OPEN"),
        Ready=Bytes.Tag("OKAY"),Write=Bytes.Tag("WRTE"),End=Bytes.Tag("CLSE");
    internal static uint Sum(byte[] b){uint sum=0;foreach(byte v in b)sum+=v;return sum;}
    void Put(uint cmd,uint arg,uint other,byte[] body=null) {
        int n=body==null?0:body.Length;
        wire.Write(Bytes.Words(cmd,arg,other,(uint)n,n>0?Sum(body):0,~cmd));
        if(n>0)wire.Write(body);
    }
    struct Msg{public uint op,a,b;public byte[] body;}
    Msg Next(){
        var h=wire.Read(24);
        uint op=BitConverter.ToUInt32(h,0),n=BitConverter.ToUInt32(h,12);
        if(n>262144||BitConverter.ToUInt32(h,20)!=~op)throw new IOException("Ungültige USB-Antwort.");
        var payload=n==0?new byte[0]:wire.Read((int)n);
        if(Sum(payload)!=BitConverter.ToUInt32(h,16))throw new IOException("USB-Prüfsumme fehlerhaft.");
        return new Msg{op=op,a=BitConverter.ToUInt32(h,4),b=BitConverter.ToUInt32(h,8),body=payload};
    }
    internal Direct(IWire w,Action<string> hint,UsbSession session=null) {
        this.session=session;
        if(session!=null&&session.Resume){
            wire=w;size=session.MaxPayload;id=session.ChannelId;
            return;
        }
        wire=w;DeviceKey key=null;
        try{
            Put(Connect,0x01000000,size,Bytes.Text("host::\0"));
            for(int i=0;i<3;i++){
                var m=Next();
                if(m.op==Connect&&m.a>=0x01000000&&m.b>=4096){size=Math.Min(size,m.b);return;}
                if(m.op!=Auth||m.a!=1||m.body.Length!=20)break;
                if(i==0){key=new DeviceKey();Put(Auth,2,0,key.Sign(m.body));}
                else if(i==1){hint("USB-Verbindung in der Brille bestätigen.");Put(Auth,3,0,key.PublicKey());}
            }
            throw new IOException("Keine Freigabe. USB-Verbindung auf der Frame prüfen.");
        }catch{w.Dispose();throw;}finally{if(key!=null)key.Dispose();}
    }
    public Channel Open(string name){
        uint local=++id;byte[] service=Bytes.Text(name+"\0");
        if(service.Length>size)throw new IOException("Pfad für USB zu lang.");
        Put(OpenId,local,0,service);
        for(int i=0;i<10;i++){
            var m=Next();
            if(m.b!=local&&m.op==End)continue;
            if(m.op==Ready&&m.b==local&&m.a!=0)return new DirectChannel(this,local,m.a);
            break;
        }
        throw new IOException("Die Frame hat den Datenkanal abgelehnt.");
    }
    sealed class DirectChannel : Channel{
        readonly Direct d;readonly uint local,remote;bool closed;
        readonly Queue<byte[]> queue=new Queue<byte[]>();
        internal DirectChannel(Direct link,uint l,uint r){d=link;local=l;remote=r;}
        uint Pump(){
            var m=d.Next();
            if(m.b!=local||m.a!=remote)throw new IOException("USB-Kanal gewechselt.");
            if(m.op==Write){
                if(queue.Count>=16)throw new IOException("USB-Antwort zu groß.");
                queue.Enqueue(m.body);d.Put(Ready,local,remote);
            }else if(m.op==End){closed=true;d.Put(End,local,remote);}
            else if(m.op!=Ready)throw new IOException("Fehler im USB-Datenstrom.");
            return m.op;
        }
        internal override byte[] Read(){
            while(queue.Count==0&&!closed)Pump();
            return queue.Count==0?null:queue.Dequeue();
        }
        internal override void Send(byte[] buffer){
            for(int pos=0;pos<buffer.Length;){
                if(closed)throw new EndOfStreamException();
                int n=Math.Min((int)d.size,buffer.Length-pos);
                byte[] data=buffer;
                if(n!=buffer.Length){data=new byte[n];Buffer.BlockCopy(buffer,pos,data,0,n);}
                d.Put(Write,local,remote,data);
                while(Pump()!=Ready)if(closed)throw new EndOfStreamException();
                pos+=n;
            }
        }
        public override void Dispose(){if(!closed){closed=true;d.Put(End,local,remote);}}
    }
    readonly UsbSession session;
    bool verified,disposed;
    internal void Verified(){verified=true;}
    public void Dispose(){
        if(disposed)return;
        disposed=true;
        try{wire.Dispose();}
        finally{if(session!=null)session.Finish(verified,id,size);}
    }
}

// Optional, only after the user selects an already running local ADB server.
// No external process, wireless device or network discovery.
sealed class Local : ILink {
    readonly string transport;
    sealed class SocketChannel:Channel {
        readonly TcpClient client=new TcpClient(AddressFamily.InterNetwork);
        readonly NetworkStream io;
        internal SocketChannel(){
            try {
                client.SendTimeout=20000;client.ReceiveTimeout=20000;client.NoDelay=true;
                client.Connect(IPAddress.Loopback,5037);io=client.GetStream();
            } catch {client.Close();throw new IOException("Kein lokales ADB aktiv. SideQuest schließen und USB erneut verbinden.");}
        }
        internal override void Send(byte[] b){io.Write(b,0,b.Length);}
        internal override byte[] Read(){var b=new byte[32768];int n=io.Read(b,0,b.Length);if(n==0)return null;Array.Resize(ref b,n);return b;}
        internal string ReadN(int n){
            if(n<0||n>65535)throw new IOException("ADB-Antwort zu groß.");
            byte[] data=new byte[n];int offset=0;
            while(offset<n){int got=io.Read(data,offset,n-offset);if(got==0)throw new EndOfStreamException();offset+=got;}
            return Bytes.Utf.GetString(data);
        }
        internal void Request(string cmd){
            var b=Bytes.Text(cmd);
            Send(Bytes.Join(Bytes.Text(b.Length.ToString("X4")),b));
            if(ReadN(4)!="OKAY")throw new IOException("Lokales ADB meldet keine verfügbare Frame.");
        }
        public override void Dispose(){client.Close();}
    }
    internal static string Select(string list){
        var matches=list.Split('\n').Select(l=>l.Split(new[]{' ','\t','\r'},StringSplitOptions.RemoveEmptyEntries))
            .Where(p=>p.Length>=2&&p[0]=="frame"&&p[1]=="device").ToArray();
        if(matches.Length==1)foreach(string item in matches[0]){
            uint n;
            if(item.StartsWith("transport_id:",StringComparison.Ordinal)&&uint.TryParse(item.Substring(13),out n)&&n!=0)
                return "host:transport-id:"+n;
        }
        throw new IOException("ADB erkennt keine eindeutige USB-Frame. Kabel und Freigabe prüfen.");
    }
    internal Local(){
        using(var c=new SocketChannel()){c.Request("host:devices-l");transport=Select(c.ReadN(Convert.ToInt32(c.ReadN(4),16)));}
    }
    public Channel Open(string name){
        var c=new SocketChannel();
        try{c.Request(transport);c.Request(name);return c;}catch{c.Dispose();throw;}
    }
    public void Dispose(){}
}
}

param([ValidateSet("x64","x86")][string]$Arch="x64")
if($Arch -eq "x86" -and [Environment]::Is64BitProcess){
 & "$env:WINDIR\SysWOW64\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -File $PSCommandPath -Arch x86
 if($LASTEXITCODE){throw '32-bit build or verification failed'}
 return
}
Add-Type -AssemblyName System.IO.Compression
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& .\build.ps1 -Arch $Arch -Tests | Tee-Object -FilePath "qa\Testergebnis-$Arch.txt"
$exe=Join-Path $PSScriptRoot "dist\1.1.0\$Arch\N30N USB.exe"
$before=(Get-FileHash $exe).Hash
& .\build.ps1 -Arch $Arch
if($before -ne (Get-FileHash $exe).Hash){throw 'Build not reproducible'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$wanted=@('N30N USB.exe','START.txt','KOMPONENTEN.txt','LIZENZ.txt','OFL.txt')
Copy-Item -LiteralPath 'assets\OFL.txt','docs\START.txt','docs\KOMPONENTEN.txt','docs\LIZENZ.txt' -Destination "dist\1.1.0\$Arch"
$assembly=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe))
$refs=@($assembly.GetReferencedAssemblies()|ForEach-Object Name)
$allowed=@('mscorlib','System','System.Core','System.Windows.Forms','System.Drawing','System.Numerics')
if(Compare-Object $allowed $refs){throw 'Unexpected assembly'}
$methods=$assembly.GetTypes()|ForEach-Object {$_.GetMethods([Reflection.BindingFlags]'Static,Public,NonPublic') }
$dll=@($methods|ForEach-Object {$_.GetCustomAttributes([Runtime.InteropServices.DllImportAttribute],$false)}|Where-Object {$_}|ForEach-Object Value|Sort-Object -Unique)
if(Compare-Object @('winusb.dll','kernel32.dll','setupapi.dll','dwmapi.dll','shell32.dll','shlwapi.dll') $dll){throw 'Unexpected native imports'}
$depends=@{Logo='assets\Gaming-Logo.png';Wall='assets\Wand.png';Oxanium='assets\Oxanium-VariableFont_wght.ttf';'OFL.txt'='assets\OFL.txt'}
if(Compare-Object @($depends.Keys) $assembly.GetManifestResourceNames()){throw 'Unexpected embedded assets'}
foreach($r in $depends.Keys) {
 $stream=$assembly.GetManifestResourceStream($r)
 try{if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath $depends[$r]).Hash){throw "Resource mismatch $r"}}finally{$stream.Dispose()}
}
if((Get-FileHash "dist\1.1.0\$Arch\OFL.txt").Hash -ne 'FE17C0F2581D71B4E1EA7E636E7F4877C29223E11BB1DD1A871E8C3F2A86336B'){throw 'OFL changed'}
if((Get-FileHash 'assets\Oxanium-VariableFont_wght.ttf').Hash -ne '220DC25E12D15650758B2E93D9168998D4F34B3CEFCBB235BE5FC7F0299F1D64'){throw 'Font changed'}
$zip=Join-Path $PSScriptRoot "N30N-USB-Steam-Frame-1.1.0-win-$Arch.zip"
$memory=[IO.MemoryStream]::new()
$archive=[IO.Compression.ZipArchive]::new($memory,[IO.Compression.ZipArchiveMode]::Create,$true)
try{
 foreach($name in $wanted){
  $entry=$archive.CreateEntry($name)
  $entry.LastWriteTime=[DateTimeOffset]::new(2026,12,31,0,0,0,[TimeSpan]::Zero)
  $raw=[IO.File]::ReadAllBytes((Join-Path (Join-Path $PSScriptRoot "dist\1.1.0\$Arch") $name))
  $stream=$entry.Open()
  try{$stream.Write($raw,0,$raw.Length)}finally{$stream.Dispose()}
 }
}finally{$archive.Dispose()}
$memory.Position=0
$read=[IO.Compression.ZipArchive]::new($memory,[IO.Compression.ZipArchiveMode]::Read,$true)
try{
 if(Compare-Object $wanted @($read.Entries.FullName)){throw 'Invalid package'}
 foreach($entry in $read.Entries){
  $stream=$entry.Open()
  try{if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath ("dist\1.1.0\$Arch\"+$entry.FullName)).Hash){throw 'ZIP mismatch'}}finally{$stream.Dispose()}
 }
}finally{$read.Dispose()}
[IO.File]::WriteAllBytes($zip,$memory.ToArray())
$memory.Dispose()
$proof=@("N30N USB für Steam Frame 1.1.0 $Arch","ZIP-Inhalt und SHA-256 abgeglichen","EXE in zwei Durchläufen bytegleich","Direkte .NET-Verweise: $($refs -join ', ')","Native Importe: $($dll -join ', ')","Ressourcen einzeln auf Bytegleichheit geprüft: $($depends.Keys -join ', ')","")
foreach($n in $wanted){$proof+=((Get-FileHash "dist\1.1.0\$Arch\$n").Hash+'  '+$n)}
$proof|Set-Content "qa\Paketpruefung-$Arch.txt" -Encoding utf8
((Get-FileHash $zip).Hash+'  '+(Split-Path $zip -Leaf))|Set-Content ($zip+'.sha256') -Encoding ascii
Get-Content "qa\Paketpruefung-$Arch.txt"
Get-Content ($zip+'.sha256')

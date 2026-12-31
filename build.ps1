param([switch]$Tests,[ValidateSet('x64','x86')][string]$Arch='x64')
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$dotnet=(Get-Command dotnet.exe).Source
$sdk=(& $dotnet --list-sdks | Where-Object {$_ -match '^8\.'}|Select-Object -Last 1)
if(!$sdk){throw 'Build requires .NET 8 SDK'}
$compiler=Join-Path ($sdk.Split('[')[1].TrimEnd(']')) ($sdk.Split(' ')[0]+'\Roslyn\bincore\csc.dll')
$fw="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
if($Arch -eq "x86"){$fw=$fw.Replace("Framework64","Framework")}
$refs=@('mscorlib','System','System.Core','System.Windows.Forms','System.Drawing','System.Numerics','System.Security')|ForEach-Object {"/r:$fw\$_.dll"}
$opts=@('/noconfig','/nostdlib+','/warnaserror+','/nologo','/langversion:7.3','/optimize+','/deterministic+',"/platform:$Arch",'/debug-','/win32icon:assets\N30N.ico','/resource:assets\Gaming-Logo.png,Logo','/resource:assets\Wand.png,Wall','/resource:assets\Oxanium-VariableFont_wght.ttf,Oxanium','/resource:assets\OFL.txt,OFL.txt','/win32manifest:src\app.manifest')
New-Item -ItemType Directory -Force -Path "dist\1.1.0\$Arch" | Out-Null
$file="dist\1.1.0\$Arch\N30N USB.exe"
$src=@('src\Language.cs','src\Words.cs','src\Usb.cs','src\Session.cs','src\Protocol.cs','src\Files.cs','src\Receive.cs','src\Ui.cs','src\V15.cs','src\WindowsShell.cs','src\ExplorerDrag.cs','src\Manage.cs','src\Actions.cs')
& $dotnet $compiler @opts @refs /target:winexe "/out:$file" @src src\App.cs
if($LASTEXITCODE){throw 'Build error'}
if($Tests){
 & $dotnet $compiler @opts @refs /define:QA /target:exe "/out:qa\Test-$Arch.exe" @src qa\Test.cs
 if($LASTEXITCODE){throw 'Test build error'}
 if(!$env:N30N_TEST_SHELL){ $env:N30N_TEST_SHELL=Join-Path (Split-Path (Split-Path (Get-Command git).Source)) 'usr\bin\sh.exe' }
 & ".\qa\Test-$Arch.exe" $Arch
 if($LASTEXITCODE){throw 'Test error'}
}

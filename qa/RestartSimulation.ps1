param([string]$Root,[string]$Arch,[int]$Round,[long]$Arrival,[bool]$Fresh)
$ErrorActionPreference='Stop'
$flags=[Reflection.BindingFlags]'NonPublic,Public,Instance'
$a=[Reflection.Assembly]::LoadFrom((Resolve-Path "$PSScriptRoot\Test-$Arch.exe").Path)
function New-TestInstance([string]$Name,[object[]]$Values){
 [Activator]::CreateInstance($a.GetType("N30N.$Name"),$flags,$null,$Values,$null)
}
$session=New-TestInstance 'UsbSession' @($Root,'testpath',$Arrival)
if($session.GetType().GetField('Resume',$flags).GetValue($session) -eq $Fresh){throw 'Wrong attachment detected'}
$wire=New-TestInstance 'Peer' @($Root)
$direct=New-TestInstance 'Direct' @($wire,[Action[string]]{param($message)},$session)
$frame=New-TestInstance 'Frame' @($direct)
$direct.GetType().GetMethod("Verified",$flags).Invoke($direct,$null)
$frame.Dispose()
$channel=$wire.GetType().GetProperty('LastChannel',$flags).GetValue($wire)
if($wire.Logins -ne [int]$Fresh -or $channel -ne $Round){throw 'Wrong number of logins or channels'}
"PID $PID | $Arch | arrival $Arrival | login $($wire.Logins) | channel $channel"


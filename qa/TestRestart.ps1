$ErrorActionPreference='Stop'
$root=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ('N30N-Reopen-'+[Guid]::NewGuid().ToString("N")))
foreach($i in 1..6){
 $arch='x64';$d='System32'
 if($i -in 2,3,5){$arch='x86';$d='SysWOW64'}
 $arrival=100;$round=$i
 if($i -ge 5){$arrival=200;$round=$i-4}
 $fresh=if($round -eq 1){'$true'}else{'$false'}
 & "$env:WINDIR\$d\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -Command "& '$PSScriptRoot\RestartSimulation.ps1' '$($root.FullName)' '$arch' $round $arrival $fresh"
 if($LASTEXITCODE){throw 'Simulation failed'}
}
if($root.Parent.FullName -eq (Get-Item -LiteralPath $env:TEMP).FullName -and $root.Name -like 'N30N-Reopen-*'){
Remove-Item -LiteralPath (Join-Path $root.FullName 'connection-v1.txt')
Remove-Item -LiteralPath $root.FullName
}

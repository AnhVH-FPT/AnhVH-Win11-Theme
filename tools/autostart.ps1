# The Windows task that runs switch.ps1 after signing in and after unlocking (it starts the dock, the bar, the panels and the button). -Remove takes it away.
# With "byClock": true in config.json also when day and night begin.
param([switch]$Remove)
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\common.ps1"
if ($Remove) { if (Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue) { Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false; "removed the task $TaskName" }; return }
$me = "$env:USERDOMAIN\$env:USERNAME"; $c = Get-Config
# conhost --headless: no window flashes up.
$act = New-ScheduledTaskAction -Execute "$env:SystemRoot\System32\conhost.exe" -Argument "--headless powershell.exe -NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot\switch.ps1`"" -WorkingDirectory $PSScriptRoot
$trg = @(New-ScheduledTaskTrigger -AtLogOn -User $me)
if ($c.byClock) { foreach ($h in $c.dayStarts, $c.nightStarts) { $trg += New-ScheduledTaskTrigger -Daily -At ([datetime]::Today.AddHours($h)) } }
$cls = Get-CimClass -Namespace ROOT\Microsoft\Windows\TaskScheduler -ClassName MSFT_TaskSessionStateChangeTrigger
$trg += New-CimInstance -CimClass $cls -Property @{ StateChange = 8; UserId = $me } -ClientOnly   # 8: unlocked
$set = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -StartWhenAvailable -ExecutionTimeLimit (New-TimeSpan -Minutes 5) -MultipleInstances IgnoreNew -Priority 4
$who = New-ScheduledTaskPrincipal -UserId $me -LogonType Interactive -RunLevel Limited
Register-ScheduledTask -TaskName $TaskName -Action $act -Trigger $trg -Settings $set -Principal $who -Description 'Starts the dock, the bar, the panels and the button of AnhVH-Win11-Theme' -Force | Out-Null
"registered the task $TaskName"

# The picture of the lock screen; Windows shows the same one while the password is typed.
#   lockscreen.ps1              the still Descent picture
#   lockscreen.ps1 -Picture x   another one
#   lockscreen.ps1 -Undo        the picture of Windows, as before
#   lockscreen.ps1 -Check       only says what is set
param([string]$Picture, [switch]$Undo, [switch]$Check)
$ErrorActionPreference = 'Stop'
if (-not $Picture) { $Picture = "$(Split-Path $PSScriptRoot)\wallpapers\still\Descent lock.jpg" }
if ($Undo) { $Picture = "$env:WINDIR\Web\Screen\img100.jpg" }
Add-Type -AssemblyName System.Runtime.WindowsRuntime
[void][Windows.System.UserProfile.LockScreen, Windows.System.UserProfile, ContentType = WindowsRuntime]
[void][Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
$ext = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 }
if (-not $Check) {
  $file = ($ext | Where-Object { $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' }).MakeGenericMethod([Windows.Storage.StorageFile]).Invoke($null, @([Windows.Storage.StorageFile]::GetFileFromPathAsync($Picture)))
  if (-not $file.Wait(15000)) { throw 'no answer from Windows' }
  $set = ($ext | Where-Object { $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' -and -not $_.IsGenericMethod }).Invoke($null, @([Windows.System.UserProfile.LockScreen]::SetImageFileAsync($file.Result)))
  if (-not $set.Wait(15000)) { throw 'no answer from Windows' }
}
# Spotlight was on before; Windows ends it when a picture is set.
if ($Undo) { Set-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager' RotatingLockScreenEnabled 1 }
"lock screen: $([Windows.System.UserProfile.LockScreen]::OriginalImageFile)"
$c = Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager' -ErrorAction SilentlyContinue
"spotlight: $($c.RotatingLockScreenEnabled); tips on it: $($c.RotatingLockScreenOverlayEnabled)"
"same picture at sign-in: $((Get-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\System' -ErrorAction SilentlyContinue).DisableLogonBackgroundImage -ne 1)"
"transparency (blurs it behind the password): $((Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize').EnableTransparency)"

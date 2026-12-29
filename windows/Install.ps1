[CmdletBinding()]
param([switch]$Elevated,[switch]$BuildOnly,[switch]$Remove,[switch]$Start,[switch]$TrayOnly,[switch]$UserTray,
      [ValidateRange(1,65535)][int]$Threads=1,[switch]$ResetThreads,
      [ValidatePattern('^S-1-[0-9-]+$')][string]$OwnerSid)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$stage=Join-Path $root 'build\install'
$bin=Join-Path $env:ProgramFiles 'SheldonMirror'
$data=Join-Path $env:ProgramData 'SheldonMirror'
$tray=Join-Path $bin 'SheldonTray.exe'
$run='HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$userBin=Join-Path $env:LOCALAPPDATA 'SheldonMirror\Tray'
$userExe=Join-Path $userBin 'SheldonTray.exe'
if ($UserTray) {
    if ($Elevated) {throw 'Use UserTray without elevation'}
    $TrayOnly=$true
}
if ($TrayOnly -and ($Remove -or $Start -or $ResetThreads)){throw 'TrayOnly only updates the notification application'}
if (!$Elevated) {
    if (!$Remove) {
        dotnet publish "$root\src\Tray" -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$stage\TrayBundle"
        if ($LASTEXITCODE) {throw 'Tray publish failed'}
    }
    if (!$Remove -and !$TrayOnly) {
        dotnet publish "$root\src\SheldonMirror" -c Release -r win-x64 --self-contained false -o "$stage\SheldonMirror"
        if ($LASTEXITCODE) {throw 'Service publish failed'}
        $zip=Join-Path $root 'build\pc.zip'
        $sha='bb9b23bc3520fcc7ecbb63f16f4b23f33d2672aae776206ab3993c1b17c96cfd'
        if (!(Test-Path $zip)) {
            Invoke-WebRequest 'https://github.com/kimwalisch/primecount/releases/download/v9.1/primecount-9.1-win-x64.zip' -OutFile $zip -UseBasicParsing
        }
        if ((Get-FileHash $zip).Hash -ne $sha){throw 'primecount checksum mismatch'}
        Expand-Archive $zip "$stage\SheldonMirror" -Force
    }
    if ($BuildOnly){return}
    if ($UserTray){
        if (!(Get-Service SheldonMirror -ErrorAction SilentlyContinue)){throw 'Install SheldonMirror first'}
        New-Item -ItemType Directory -Force -Path $userBin | Out-Null
        $session=(Get-Process -Id $PID).SessionId
        Get-Process -Name SheldonTray -ErrorAction SilentlyContinue | Where-Object {
            $_.SessionId -eq $session -and $_.Path -in $tray,$userExe
        } | ForEach-Object {
            Stop-Process -Id $_.Id
            $_.WaitForExit()
        }
        Copy-Item -LiteralPath "$stage\TrayBundle\SheldonTray.exe" -Destination $userExe -Force
        New-ItemProperty $run -Name SheldonMirror -Value ('"'+$userExe+'"') -PropertyType String -Force | Out-Null
        Start-Process -FilePath $userExe -ArgumentList '--statistics' -WindowStyle Normal
        return
    }
    $currentSid=[System.Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    $options="-Elevated -Threads $Threads -OwnerSid $currentSid"
    if ($PSBoundParameters.ContainsKey('Threads')){$options+=' -ResetThreads'}
    if ($Remove){$options+=' -Remove'}
    if ($Start){$options+=' -Start'}
    if ($TrayOnly){$options+=' -TrayOnly'}
    $p=Start-Process -FilePath "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Verb RunAs -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File ""$PSCommandPath"" $options" -Wait -PassThru
    if ($p.ExitCode){throw "Installation failed ($($p.ExitCode)). See build\install.log"}
    Get-Process -Name SheldonTray -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $userExe} | Stop-Process
    if ($Remove){
        Remove-ItemProperty $run -Name SheldonMirror -ErrorAction SilentlyContinue
    } else {
        New-ItemProperty $run -Name SheldonMirror -Value ('"'+$tray+'"') -PropertyType String -Force | Out-Null
        if ($TrayOnly) {Start-Process -FilePath $tray -ArgumentList '--statistics' -WindowStyle Normal}
        else {Start-Process -FilePath $tray -WindowStyle Hidden}
    }
    return
}

try {
    $svc=Get-Service -Name SheldonMirror -ErrorAction SilentlyContinue
    if ($TrayOnly) {
        if (!$svc -or !(Test-Path -LiteralPath $tray)){throw 'Install SheldonMirror first'}
        if ((Get-Item -LiteralPath $bin).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Unexpected link'}
        Get-Process -Name SheldonTray -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $tray} | ForEach-Object {
            Stop-Process -Id $_.Id -Force
            $_.WaitForExit()
        }
        Copy-Item -LiteralPath "$stage\TrayBundle\SheldonTray.exe" -Destination $tray -Force
        return
    }
    $command='"'+$bin+'\SheldonMirror.exe" service --db "'+$data+'\search.db" --threads '+$Threads
    if ($svc){
        $old=Get-CimInstance Win32_Service -Filter "Name='SheldonMirror'"
        if (!$old.PathName.StartsWith('"'+$bin+'\SheldonMirror.exe" service ')){throw 'Service name already used'}
        if ($svc.Status -eq 'Running' -and !$Remove){$Start=$true}
        Stop-Service SheldonMirror
        $svc.WaitForStatus('Stopped',[timespan]::FromSeconds(30))
        $svc.Dispose()
    }
    Get-Process -Name SheldonTray -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $tray} | Stop-Process
    if ($Remove){
        if ($svc){
            sc.exe delete SheldonMirror
            if ($LASTEXITCODE){throw 'Service removal failed'}
        }
        return
    }
    foreach ($dir in $bin,$data){
        if (!(Test-Path -LiteralPath $dir)){New-Item -ItemType Directory -Path $dir | Out-Null}
        if ((Get-Item -LiteralPath $dir).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Unexpected link'}
    }
    icacls.exe $data /inheritance:r /grant:r '*S-1-5-18:(OI)(CI)F' '*S-1-5-32-544:(OI)(CI)F' '*S-1-5-19:(OI)(CI)M' '*S-1-5-32-545:(OI)(CI)RX'
    if ($LASTEXITCODE){throw 'Data ACL failed'}
    if (Test-Path -LiteralPath "$data\search.db") {
        # With the writer stopped, preserve the DB and any WAL as a single snapshot.
        $backup=Join-Path $data ('backup-'+(Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
        New-Item -ItemType Directory -Path $backup | Out-Null
        foreach ($file in 'search.db','search.db-wal','search.db-shm','search.log','threads.txt'){
            if (Test-Path -LiteralPath "$data\$file"){
                Copy-Item -LiteralPath "$data\$file" -Destination $backup
                if ((Get-FileHash "$data\$file").Hash -ne (Get-FileHash "$backup\$file").Hash){throw 'Backup mismatch'}
            }
        }
    }
    $setting=Join-Path $data 'threads.txt'
    if ((Test-Path $setting) -and ((Get-Item $setting).Attributes -band [IO.FileAttributes]::ReparsePoint)){throw 'Unexpected link'}
    if ($ResetThreads -or !(Test-Path $setting)) {
        [IO.File]::WriteAllText($setting,[string]$Threads,[Text.Encoding]::ASCII)
    }
    icacls.exe $setting /grant:r "*${OwnerSid}:(R,W)"
    if ($LASTEXITCODE){throw 'Settings ACL failed'}
    Copy-Item "$stage\SheldonMirror\*" -Destination $bin -Force -Recurse
    Copy-Item -LiteralPath "$stage\TrayBundle\SheldonTray.exe" -Destination $tray -Force
    $mode=if ($Start){'auto'}else{'demand'}
    $action=if ($svc){'config'}else{'create'}
    & sc.exe $action SheldonMirror binPath= ($command.Replace('"','\"')) start= $mode obj= 'NT AUTHORITY\LocalService'
    if ($LASTEXITCODE){throw 'Cannot register service'}
    $actual=Get-CimInstance Win32_Service -Filter "Name='SheldonMirror'"
    if ($actual.PathName -ne $command){throw "Unexpected service path $($actual.PathName)"}
    if ($Start){Start-Service SheldonMirror}
} catch {
    $_ | Out-String | Set-Content "$root\build\install.log"
    exit 1
}

[CmdletBinding()]
param([switch]$Elevated,[switch]$BuildOnly,[switch]$Remove,[switch]$Start,[ValidateRange(1,128)][int]$Threads=1)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$stage=Join-Path $root 'build\install'
$bin=Join-Path $env:ProgramFiles 'SheldonMirror'
$data=Join-Path $env:ProgramData 'SheldonMirror'
$tray=Join-Path $bin 'SheldonTray.exe'
$run='HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
if (!$Elevated) {
    if (!$Remove) {
        foreach ($app in 'SheldonMirror','Tray') {
            dotnet publish "$root\src\$app" -c Release -r win-x64 --self-contained false -o "$stage\$app"
            if ($LASTEXITCODE) {throw 'Publish failed'}
        }
        $zip=Join-Path $root 'build\pc.zip'
        $sha='bb9b23bc3520fcc7ecbb63f16f4b23f33d2672aae776206ab3993c1b17c96cfd'
        if (!(Test-Path $zip)) {
            Invoke-WebRequest 'https://github.com/kimwalisch/primecount/releases/download/v9.1/primecount-9.1-win-x64.zip' -OutFile $zip -UseBasicParsing
        }
        if ((Get-FileHash $zip).Hash -ne $sha){throw 'primecount checksum mismatch'}
        Expand-Archive $zip "$stage\SheldonMirror" -Force
        if ($BuildOnly){return}
    }
    $options="-Elevated -Threads $Threads"
    if ($Remove){$options+=' -Remove'}
    if ($Start){$options+=' -Start'}
    Get-Process -Name SheldonTray -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $tray} | Stop-Process
    $p=Start-Process -FilePath "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Verb RunAs -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File ""$PSCommandPath"" $options" -Wait -PassThru
    if ($p.ExitCode){throw "Installation failed ($($p.ExitCode)). See build\install.log"}
    if ($Remove){
        Remove-ItemProperty $run -Name SheldonMirror -ErrorAction SilentlyContinue
    } else {
        New-ItemProperty $run -Name SheldonMirror -Value ('"'+$tray+'"') -PropertyType String -Force | Out-Null
        Start-Process -FilePath $tray -WindowStyle Hidden
    }
    return
}

try {
    $svc=Get-Service -Name SheldonMirror -ErrorAction SilentlyContinue
    $command='"'+$bin+'\SheldonMirror.exe" service --db "'+$data+'\search.db" --threads '+$Threads
    if ($svc){
        $old=Get-CimInstance Win32_Service -Filter "Name='SheldonMirror'"
        if (!$old.PathName.StartsWith('"'+$bin+'\SheldonMirror.exe" service ')){throw 'Service name already used'}
        if ($svc.Status -eq 'Running' -and !$Remove){$Start=$true}
        Stop-Service SheldonMirror
        $svc.Dispose()
    }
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
    foreach ($app in 'SheldonMirror','Tray'){Copy-Item "$stage\$app\*" -Destination $bin -Force -Recurse}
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

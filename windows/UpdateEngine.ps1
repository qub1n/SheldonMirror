[CmdletBinding()]
param([switch]$Elevated,[switch]$BuildOnly)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$stage=Join-Path $root 'build\engine'
$bin=Join-Path $env:ProgramFiles 'SheldonMirror'
$data=Join-Path $env:ProgramData 'SheldonMirror'
if (!$Elevated) {
    dotnet publish "$root\src\SheldonMirror" -c Release -r win-x64 --self-contained false -o $stage
    if ($LASTEXITCODE) {throw 'Publish failed'}
}
foreach ($file in 'SheldonMirror.runtimeconfig.json','SheldonMirror.deps.json') {
    if ((Get-FileHash "$bin\$file").Hash -ne (Get-FileHash "$stage\$file").Hash) {
        throw 'Dependencies changed. Use the full installer.'
    }
}
if ($BuildOnly){return}
if (!$Elevated) {
    $p=Start-Process -FilePath "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Verb RunAs -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File ""$PSCommandPath"" -Elevated" -Wait -PassThru
    if ($p.ExitCode){throw "Upgrade failed ($($p.ExitCode)). See build\update.log"}
    return
}
try {
    $service=Get-Service SheldonMirror
    $old=Get-CimInstance Win32_Service -Filter "Name='SheldonMirror'"
    if (!$old.PathName.StartsWith('"'+$bin+'\SheldonMirror.exe" service --db "'+$data+'\search.db"')){throw 'Wrong service path'}
    foreach ($dir in $bin,$data){
        if ((Get-Item -LiteralPath $dir).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Unexpected link'}
    }
    $resume=$service.Status -eq 'Running'
    $backup=Join-Path $data ('backup-'+(Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
    New-Item -ItemType Directory -Path $backup | Out-Null
    $files='SheldonMirror.dll','SheldonMirror.pdb'
    foreach ($file in $files){Copy-Item -LiteralPath "$bin\$file" -Destination $backup}
    Stop-Service SheldonMirror
    $service.WaitForStatus('Stopped',[timespan]::FromSeconds(30))
    try {
        if (!(Test-Path -LiteralPath "$data\search.db")){throw 'No checkpoint'}
        foreach ($file in 'search.db','search.db-wal','search.db-shm','search.log','threads.txt'){
            if (Test-Path -LiteralPath "$data\$file"){
                Copy-Item -LiteralPath "$data\$file" -Destination $backup
                if ((Get-FileHash "$data\$file").Hash -ne (Get-FileHash "$backup\$file").Hash){throw 'Backup mismatch'}
            }
        }
        foreach ($file in $files){Copy-Item -LiteralPath "$stage\$file" -Destination $bin -Force}
        if ($resume){
            Start-Service SheldonMirror
            Start-Sleep -Seconds 4
            if ((Get-Service SheldonMirror).Status -ne 'Running'){throw 'Service did not stay running'}
        }
    } catch {
        Stop-Service SheldonMirror
        foreach ($file in $files){Copy-Item -LiteralPath "$backup\$file" -Destination $bin -Force}
        if ($resume){Start-Service SheldonMirror}
        throw
    }
} catch {
    $_ | Out-String | Set-Content "$root\build\update.log"
    exit 1
}

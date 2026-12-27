param([string]$UnityEditor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if (!(Test-Path -LiteralPath $UnityEditor)) { throw "Unity Editor not found: $UnityEditor. Install Unity 6000.7.1f1 or pass -UnityEditor." }
New-Item -ItemType Directory -Force (Join-Path $projectRoot 'Logs') | Out-Null
$buildLog = Join-Path $projectRoot 'Logs/build.log'
$buildArguments = @('-batchmode', '-quit', '-projectPath', ('"' + $projectRoot + '"'), '-executeMethod', 'ProjectBuilder.BuildWindows', '-logFile', ('"' + $buildLog + '"'))
$buildProcess = Start-Process -FilePath $UnityEditor -ArgumentList $buildArguments -WindowStyle Hidden -PassThru -Wait
if ($buildProcess.ExitCode -ne 0) { throw 'Unity build failed. See Logs/build.log.' }

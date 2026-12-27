$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
Add-Type -Path (Join-Path $projectRoot 'Assets/Scripts/Core/LudoRules.cs'), (Join-Path $projectRoot 'Tests/RulesTests.cs')
[RulesTests]::Run()

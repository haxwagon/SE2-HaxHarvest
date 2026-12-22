#requires -Version 7.0
[CmdletBinding()]
param([switch]$WithPlugin, [switch]$WithInventory, [switch]$NativePower, [switch]$CheckOnly, [switch]$FreshTest,
      [ValidatePattern('^trial-[0-9]{8}-[0-9]{6}-[0-9]{3}$')][string]$ResumeTrial)
$ErrorActionPreference = 'Stop'
$finder = Join-Path $PSScriptRoot 'Plugin/tools/find-game.ps1'
$found = (& $finder -First | Select-Object -First 1) -split '\|'
if ($found[0] -ne 'Steam' -or $found[2] -ne '4.1.1.97') {
    throw "Expected Steam SE2 4.1.1.97. Found $found. Check compatibility before changing versions."
}
$game = $found[1]
$root = Split-Path $game -Parent
$name = (Get-Item "$PSScriptRoot/Mod/*/*.vrgproj").BaseName
$buildFilter = if ($NativePower) { 'power-build-*' } else { 'build-*' }
if ($ResumeTrial -and (Test-Path -LiteralPath "$PSScriptRoot/bin/$ResumeTrial/native-power.txt") -ne [bool]$NativePower) {
    throw 'Use the same power profile as the saved trial.'
}
$latest = Get-ChildItem "$PSScriptRoot/bin" -Directory -Filter $buildFilter | Sort-Object Name -Descending | Select-Object -First 1
if (!$latest) { throw 'Run Build-Mod.ps1 first.' }
$mod = Join-Path $latest.FullName $name
$project = Join-Path $mod "$name.vrgproj"
function Assert-File([string]$File) {
    if (!(Test-Path -LiteralPath $File -PathType Leaf) -or !(Get-Item -LiteralPath $File).Length) {
        throw "Missing $File. Rebuild before launch."
    }
}
Assert-File "$game/SpaceEngineers2.exe"
Assert-File $project
Assert-File "$mod/Content/definitionsets.vrb"
Assert-File "$mod/Content/contentcache.vrb"
Assert-File "$root/GameData/Vanilla/Vanilla.vrgproj"
Assert-File "$root/VRage/GameData/Engine/Engine.vrgproj"
$definitions=(Get-Content -Raw "$PSScriptRoot/tools/sdk-ids.json" | ConvertFrom-Json -AsHashtable).blocks
foreach ($key in $definitions.Keys) {
    Assert-File "$mod/Content/$key/$($key)_Block.def"
    Assert-File "$mod/Content/$key/Geometry/$key.vrm"
    if ($definitions[$key].feeds.Count -gt 0) {
        Assert-File "$mod/Content/$key/$($key)_Seeds.def"
        if ($definitions[$key].feeds.Count -gt 1) {
            foreach ($feed in 2..($definitions[$key].feeds.Count)) { Assert-File "$mod/Content/$key/$($key)_Seeds$feed.def" }
        }
        Assert-File "$mod/Content/$key/$($key)_Harvest.def"
    }
}
foreach ($key in 'LettuceCartridge','DriftLettuce','FirstHarvestSalad','TomatoCartridge','WheatCartridge','OrbitTomato','SunWheat','TomatoSalad','TomatoFlatbread','DeadPlantMatter','EmptyCartridge') {
    Assert-File "$mod/Content/Items/$key.def"
}
$options = @(
    "-projectPaths:$project"
    "-globalProjectDirs:$root\GameData;$root\VRage\GameData"
)
# Use a new profile even for a resumed test so autosave cannot change its source.
if ($FreshTest -and $ResumeTrial) { throw 'Choose FreshTest or ResumeTrial.' }
if (!$CheckOnly -and (Get-Process -Name SpaceEngineers2 -ErrorAction SilentlyContinue)) { throw 'Close SE2 before launching.' }
$trialPath = Join-Path $PSScriptRoot ('bin/trial-' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
if (!$CheckOnly) { $null = New-Item -ItemType Directory -Path $trialPath -ErrorAction Stop }
if ($NativePower -and !$CheckOnly) { Set-Content -LiteralPath "$trialPath/native-power.txt" -Value 'Native rated load' }
$options += "-appData:$trialPath"
if ($ResumeTrial) {
    $sourceData = Join-Path $PSScriptRoot "bin/$ResumeTrial/AppData"
    $settings = Get-Content -Raw -LiteralPath "$sourceData/EngineOptions/GameOptions" | ConvertFrom-Json
    $saveId = $settings.'$Value'.LatestGame.Name
    if (!$saveId -or $saveId -match '[/\\:]|^\.{1,2}$') { throw 'Missing or invalid last save.' }
    Assert-File "$sourceData/SaveGames/$saveId/savegame.vrb"
    if (!$CheckOnly) {
        Copy-Item -LiteralPath $sourceData -Destination "$trialPath/AppData" -Recurse -Force
        Assert-File "$trialPath/AppData/SaveGames/$saveId/savegame.vrb"
    }
    Write-Output "Resuming a copy of $saveId from $ResumeTrial in $trialPath"
    $options += '-startLast'
} else {
    $options += "-startContent:EmptyWorld"
}
if ($WithPlugin) {
    $plugin = "$PSScriptRoot/Plugin/bin/Debug/$name.dll"
    $paired = Join-Path $latest.FullName "Plugin/$name.dll"
    if ((Test-Path -LiteralPath $paired) -and (!(Test-Path -LiteralPath $plugin) -or
        (Get-Item -LiteralPath $paired).LastWriteTimeUtc -gt (Get-Item -LiteralPath $plugin).LastWriteTimeUtc)) {
        $plugin = $paired
    }
    Assert-File (Join-Path (Split-Path $plugin) '0Harmony.dll')
    Assert-File $plugin
    $options += "-plugins:$plugin"
}
if ($ResumeTrial -and (Test-Path -LiteralPath "$PSScriptRoot/bin/$ResumeTrial/with-inventory.txt")) { $WithInventory=$true }
if ($WithInventory) {
    if (!$WithPlugin) { throw 'Use -WithPlugin with -WithInventory.' }
    $parent = Split-Path $PSScriptRoot -Parent
    $inventoryRoot = Join-Path $parent 'SE2-HaxInventory'
    if (!(Test-Path -LiteralPath "$inventoryRoot/Plugin/HaxInventory.csproj" -PathType Leaf)) {
        $inventoryRoot = Join-Path $parent 'HaxInventory'
    }
    if (!(Test-Path -LiteralPath "$inventoryRoot/bin" -PathType Container)) {
        throw 'Build SE2-HaxInventory in a sibling folder before using -WithInventory.'
    }
    $invBuild = Get-ChildItem -LiteralPath "$inventoryRoot/bin" -Directory -Filter 'build-*' | Sort-Object Name -Descending | Select-Object -First 1
    if (!$invBuild) { throw 'Build HaxInventory before using -WithInventory.' }
    $invProject = Join-Path $invBuild.FullName 'HaxInventory/HaxInventory.vrgproj'
    $invDll = "$inventoryRoot/Plugin/bin/Debug/HaxInventory.dll"
    Assert-File $invProject
    Assert-File $invDll
    foreach ($dep in '0Harmony','HaxInventory.Core','HaxInventory.Production') { Assert-File "$inventoryRoot/Plugin/bin/Debug/$dep.dll" }
    foreach ($data in 'definitionsets','contentcache') { Assert-File (Join-Path (Split-Path $invProject) "Content/$data.vrb") }
    $options = foreach ($entry in $options) {
        if ($entry.StartsWith('-projectPaths:')) { "$entry;$invProject" }
        elseif ($entry.StartsWith('-plugins:')) { "$entry;$invDll" }
        else { $entry }
    }
    if (!$CheckOnly) { Set-Content -LiteralPath "$trialPath/with-inventory.txt" -Value 'HaxInventory' }
}
if ($CheckOnly) {
    Write-Output "Local files verified for $name. Plugin requested = $WithPlugin"
    Write-Output $options
    return
}
if (Get-Process -Name SpaceEngineers2 -ErrorAction SilentlyContinue) { throw 'Close SE2 before launching.' }
$arguments = $options | ForEach-Object { '"' + $_ + '"' }
Start-Process -FilePath "$game/SpaceEngineers2.exe" -WorkingDirectory $game -ArgumentList $arguments

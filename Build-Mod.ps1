#requires -Version 7.0
[CmdletBinding()]
param([string]$SdkRoot, [switch]$FullSdk)
$ErrorActionPreference = 'Stop'
if (!$SdkRoot -and (Test-Path "$PSScriptRoot/Plugin/tools/find-game.ps1")) {
    $game = (& "$PSScriptRoot/Plugin/tools/find-game.ps1" -First | Select-Object -First 1) -split '\|'
    if ($game[0] -eq 'Steam') {
        $common = Split-Path (Split-Path $game[1])
        $SdkRoot = Join-Path $common 'Space Engineers 2 - Mod SDK'
    }
}
if (!$SdkRoot -or !(Test-Path "$SdkRoot/Editor/VRage.ContentPipeline.Builder.dll")) {
    throw 'Supply -SdkRoot pointing to the installed Space Engineers 2 - Mod SDK folder.'
}
$SdkRoot = (Resolve-Path $SdkRoot).Path
$editor = Join-Path $SdkRoot 'Editor'
$source = Get-Item "$PSScriptRoot/Mod/*/*.vrgproj"
$name = $source.BaseName
$build = Join-Path $PSScriptRoot ('bin/build-' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
$package = Join-Path $build $name
$project = Join-Path $package "$name.vrgproj"
$tool = "$PSScriptRoot/bin/tool"
$reference = "$SdkRoot/GameData"

# The assembler delta appends recipes by index. A game update can reorder or
# extend this keyed list even if the SDK still accepts the older override.
$assemblerFile = "$reference/Vanilla/Assets/Blocks/Assembler/Assembler/500/Assembler_ItemRecipesDefinition.def"
$assembler = Get-Content -LiteralPath $assemblerFile -Raw | ConvertFrom-Json -AsHashtable
$override = Get-Content -LiteralPath "$($source.DirectoryName)/Assets/Recipes/AssemblerHarvest.partialdef" -Raw | ConvertFrom-Json -AsHashtable
$stock = @($assembler.'$Value'.Recipes | ForEach-Object { $_.Key })
$delta = $override.'$Value'.Manipulator.Recipes
$seeds = 'LettuceCartridge','TomatoCartridge','WheatCartridge'
if ($assembler.'$Value'.Guid -ne $override.'$Value'.BaseDefinition -or
    $delta.Keys.Count -ne $stock.Count + $seeds.Count -or
    ($delta.Keys[0..($stock.Count - 1)] -join ',') -ne ($stock -join ',') -or
    $delta.Removed.Count -or $delta.Changed.Count -ne $seeds.Count) {
    throw 'The Assembler recipe list changed. Rebase AssemblerHarvest.partialdef on the installed SDK before building.'
}
for ($i = 0; $i -lt $seeds.Count; $i++) {
    $recipe = Get-Content -LiteralPath "$($source.DirectoryName)/Assets/Recipes/$($seeds[$i]).def" -Raw | ConvertFrom-Json -AsHashtable
    $change = $delta.Changed[$i]
    if ($change.Kind -ne 'Insert' -or $change.Index -ne $stock.Count + $i -or $change.Value -ne $recipe.'$Value'.Guid) {
        throw "Missing assembler recipe for $($seeds[$i])."
    }
}

dotnet build "$PSScriptRoot/tools/sdk-host/ContentBuilder.csproj" "-p:EditorDir=$editor" -o $tool --nologo -v:q
if ($LASTEXITCODE) { throw 'Failed to build the local SDK host.' }
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($entry in @($source.Name, 'Assets.meta', 'Assets')) {
    Copy-Item -LiteralPath (Join-Path $source.DirectoryName $entry) -Destination $package -Recurse
}
# Local -projectPaths builds load at startup. English strings must be present
# before TextManager initializes. Keep the editable World project usable for
# late-mounted mods, which cannot push another Core definition set.
$localeMeta = Join-Path $package "Assets/${name}_Locale.def.meta"
$locale = Get-Content -LiteralPath $localeMeta -Raw | ConvertFrom-Json -AsHashtable
$locale.'$Value'.InternalItems = @($locale.'$Value'.InternalItems | Where-Object { !$_.DefinitionSetName }) + @(
    [ordered]@{ '$Type'='VRage:Keen.VRage.ContentPipeline.Definitions.DefinitionSetItem'; DefinitionSetName='Core' }
)
$locale | ConvertTo-Json -Depth 64 | Set-Content -LiteralPath $localeMeta -Encoding utf8NoBOM
$startupProject = Get-Content -LiteralPath $project -Raw | ConvertFrom-Json -AsHashtable
$startupProject.'$Value'.DefinitionSetNames = @('World','Core')
$startupProject | ConvertTo-Json -Depth 64 | Set-Content -LiteralPath $project -Encoding utf8NoBOM
if (!$FullSdk) {
    # A clean copy of the SDK templates and materials needed for inheritance avoids
    # re-indexing the entire game. These inputs stay outside the mod's package.
    $reference = Join-Path $build 'References'
    function Copy-SdkInput([string]$RelativePath) {
        $file = Join-Path $reference $RelativePath
        if (Test-Path -LiteralPath $file) { return }
        $null = New-Item -ItemType Directory -Path (Split-Path $file) -Force
        Copy-Item -LiteralPath "$SdkRoot/GameData/$RelativePath" -Destination $file
    }
    foreach ($base in 'Engine','Vanilla') {
        Copy-SdkInput "$base/$base.vrgproj"
        Copy-SdkInput "$base/Assets.meta"
        $null = New-Item -ItemType Directory "$reference/$base/Assets"
    }
    foreach ($file in Get-Content "$PSScriptRoot/tools/sdk-inputs.txt") {
        Copy-SdkInput $file
        Copy-SdkInput "$file.meta"
        $parent = Split-Path $file
        while ($parent -and (Split-Path $parent -Leaf) -ne 'Assets') {
            if (Test-Path "$SdkRoot/GameData/$parent.meta") { Copy-SdkInput "$parent.meta" }
            $parent = Split-Path $parent
        }
        $compiled = $file -replace '/Assets/','/Content/' -replace '\.partialdef$','.def' -replace '\.comptex$','.dds'
        if (Test-Path "$SdkRoot/GameData/$compiled") { Copy-SdkInput $compiled }
    }
}
$opts = @('--project',$project,'--globalProjectDirs',$reference,'--globalAssemblyDirs',$editor,'--verbose')
function Invoke-Pipeline([string]$Stage, [string[]]$Extra) {
    $log = "$build/$Stage.log"
    Write-Host "Running SDK $Stage for $name. Log at $log"
    & dotnet "$tool/ContentBuilder.dll" $editor @opts @Extra *> $log
    if ($LASTEXITCODE -or (Select-String -Path $log -Pattern '(?:fail|crit|error): ' -Quiet)) {
        throw "SDK $Stage failed. See $log"
    }
}
$pathBefore = $env:PATH
try {
    $env:PATH = "$editor\runtimes\win-x64\native;$editor;$env:PATH"
    Invoke-Pipeline 'build'
    Invoke-Pipeline 'cache' @('--generateCaches','--metadata')
} finally {
    $env:PATH = $pathBefore
}
function Assert-Output([string]$File) {
    $path = Join-Path "$package/Content" $File
    if (!(Test-Path -LiteralPath $path -PathType Leaf) -or !(Get-Item -LiteralPath $path).Length) {
        throw "Missing SDK output $path. See $build/build.log"
    }
}
$blocks = @(Get-ChildItem "$package/Assets" -Directory | Where-Object { $_.Name -notin "Items", "Recipes" })
foreach ($block in $blocks) {
    $key = $block.Name
    Assert-Output "$key/Geometry/$key.vrm"
    Assert-Output "$key/Geometry/$($key)_Foundation.vrm"
    Assert-Output "$key/Geometry/$($key)_Assembly.vrm"
    Assert-Output "$($key)/$($key)_Icon.png"
    foreach ($part in 'Block','Binding','Model','Server','Client','ServerComposition','ClientComposition','Kind') {
        Assert-Output "$key/$($key)_$part.def"
    }
    if ($key -in 'HydroponicPod','HydroponicRack','GardenBed') {
        $plots = if ($key -eq 'HydroponicPod') { 1 } else { 4 }
        $prefix = "$key/$($key)_"
        $composition = (Get-Content "$package/Content/${prefix}ServerComposition.def" -Raw | ConvertFrom-Json -AsHashtable).'$Value'
        $builders = (Get-Content "$package/Content/${prefix}Server.def" -Raw | ConvertFrom-Json -AsHashtable).'$Value'._entity.ObjectBuilders
        $tags = @{}
        foreach ($entry in $composition.TagSlots.ModifiedKeys) { $tags[$entry.'$Key'] = $entry.'$Value' }
        for ($i = 1; $i -le $plots + 1; $i++) {
            $suffix = if ($i -eq 1) { '' } else { "$i" }
            $harvest = $i -gt $plots
            $part = if ($harvest) { 'Harvest' } else { "Seeds$suffix" }
            $stacks = if ($harvest) { $plots } else { 1 }
            $tag = if ($harvest) { 'InventoryOutput' } else { "InventoryInput$suffix" }
            $file = "$prefix$part.def"
            Assert-Output $file
            $inventory = (Get-Content "$package/Content/$file" -Raw | ConvertFrom-Json -AsHashtable).'$Value'
            $components = $composition.Components
            $bound = @($components.Changed | Where-Object { $_.Value.Definition -eq $inventory.Guid })
            if ($inventory.MaxStacks -ne $stacks -or $bound.Count -ne 1 -or
                $components.Keys[$bound[0].Index] -ne $tags[$tag] -or $tags[$tag] -notin $builders.Keys) {
                throw "Invalid compiled $key $part inventory binding."
            }
        }
    }
}
Assert-Output "HydroponicPod/HydroponicPod_Group.def"
Assert-Output "HaxHarvest_Locale.def"
Assert-Output "GardenBed/Geometry/Soil.def"
Assert-Output "GardenBed/Geometry/Soil_cm.dds"
Assert-Output "GardenBed/Geometry/Soil_nr.dds"
$items = $seeds + @('DriftLettuce','FirstHarvestSalad','OrbitTomato','SunWheat','TomatoSalad','TomatoFlatbread','DeadPlantMatter')
foreach ($item in $items) {
    Assert-Output "Items/$item.def"
    Assert-Output "Items/$($item)_Icon.png"
}
Assert-Output "Recipes/AssemblerHarvest.def"
foreach ($seed in $seeds) { Assert-Output "Recipes/$seed.def" }
Assert-Output 'definitionsets.vrb'
Assert-Output 'contentcache.vrb'
& "$PSScriptRoot/tools/sdk-ports.ps1" -SdkRoot $SdkRoot -Package $package
$warnings = 0
foreach ($meta in Get-ChildItem "$package/Assets" -Recurse -Filter '*.meta') {
    $doc = Get-Content $meta.FullName -Raw | ConvertFrom-Json -AsHashtable
    foreach ($item in $doc.'$Value'.InternalItems) {
        foreach ($problem in $item.Problems) {
            if ($problem.Severity -eq 'Warning') { $warnings++ }
            if ($problem.Severity -in 'Error','Fatal') { throw "SDK error in $($meta.FullName). See $build/build.log" }
        }
    }
}
if ($warnings) { Write-Warning "$warnings SDK warnings. Review $build/build.log before using this build." }
Write-Host "Verified $($blocks.Count) farming blocks with welding stages, $($items.Count) inventory items, three recipes, menu definitions and both caches."
Write-Output $project

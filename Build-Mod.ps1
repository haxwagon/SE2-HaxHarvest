#requires -Version 7.0
[CmdletBinding()]
param([string]$SdkRoot, [switch]$FullSdk, [switch]$NativePower)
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
$destination = if ($NativePower) { 'bin/power-build-' } else { 'bin/build-' }
$build = Join-Path $PSScriptRoot ($destination + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
$package = Join-Path $build $name
$project = Join-Path $package "$name.vrgproj"
$tool = if ($NativePower) { "$PSScriptRoot/bin/tool-power" } else { "$PSScriptRoot/bin/tool" }
$reference = "$SdkRoot/GameData"

# The assembler delta appends recipes by index. A game update can reorder or
# extend this keyed list even if the SDK still accepts the older override.
$assemblerFile = "$reference/Vanilla/Assets/Blocks/Assembler/Assembler/500/Assembler_ItemRecipesDefinition.def"
$assembler = Get-Content -LiteralPath $assemblerFile -Raw | ConvertFrom-Json -AsHashtable
$override = Get-Content -LiteralPath "$($source.DirectoryName)/Assets/Recipes/AssemblerHarvest.partialdef" -Raw | ConvertFrom-Json -AsHashtable
$stock = @($assembler.'$Value'.Recipes | ForEach-Object { $_.Key })
$delta = $override.'$Value'.Manipulator.Recipes
$catalog = Get-Content -LiteralPath "$PSScriptRoot/tools/sdk-ids.json" -Raw | ConvertFrom-Json -AsHashtable
$seeds = @(Get-ChildItem "$($source.DirectoryName)/Assets/Recipes" -Filter '*.def' -File)
# A saved queue may still reference any one of the original 56 recipes.
# Keep the definitions, but only register the six starters and blank shells.
$retained = @($catalog.crops.Values | ForEach-Object { $_.seed }) + @($catalog.emptyCartridge)
$expected = @($catalog.starters | ForEach-Object { $catalog.crops[$_].seed }) + @($catalog.emptyCartridge)
if ($seeds.Count -ne 57 -or $retained.Count -ne 57 -or $expected.Count -ne 7 -or
    ($catalog.starters -join ',') -ne 'lettuce,tomato,wheat,potato,soy,fungus') { throw 'Incomplete cartridge recipe set.' }
if ($assembler.'$Value'.Guid -ne $override.'$Value'.BaseDefinition -or
    $delta.Keys.Count -ne $stock.Count + $expected.Count -or
    ($delta.Keys[0..($stock.Count - 1)] -join ',') -ne ($stock -join ',') -or
    $delta.Removed.Count -or $delta.Changed.Count -ne $expected.Count) {
    throw 'The Assembler recipe list changed. Rebase AssemblerHarvest.partialdef on the installed SDK before building.'
}
$recipes = @{}
foreach ($seed in $seeds) {
    $doc = Get-Content -LiteralPath $seed.FullName -Raw | ConvertFrom-Json -AsHashtable
    $recipe = $doc.'$Value'
    $product = $recipe.Outputs[0].Value
    if ($recipe.Outputs.Count -ne 1 -or $product.Item -notin $retained -or $product.Amount -ne 4) {
        throw "Unexpected assembler output on $($seed.Name)."
    }
    $recipes.Add($recipe.Guid, $product.Item)
    $retained = @($retained | Where-Object { $_ -ne $product.Item })
}
for ($i = 0; $i -lt $delta.Changed.Count; $i++) {
    $change = $delta.Changed[$i]
    if ($change.Kind -ne 'Insert' -or $change.Index -ne $stock.Count + $i -or $recipes[$change.Value] -notin $expected) {
        throw "Missing or duplicate assembler recipe at index $i."
    }
    $expected = @($expected | Where-Object { $_ -ne $recipes[$change.Value] })
}

dotnet build "$PSScriptRoot/tools/sdk-host/ContentBuilder.csproj" "-p:EditorDir=$editor" -o $tool --nologo -v:q
if ($LASTEXITCODE) { throw 'Failed to build the local SDK host.' }
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($entry in @($source.Name, 'Assets.meta', 'Assets')) {
    Copy-Item -LiteralPath (Join-Path $source.DirectoryName $entry) -Destination $package -Recurse
}
if ($NativePower) {
    Write-Host 'Native power trial for fresh worlds only. Enabled devices draw their full rating continuously.'
    node "$PSScriptRoot/tools/sdk-power.cjs" stage $SdkRoot $package
    if ($LASTEXITCODE) { throw 'Could not stage the native power trial.' }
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
if ($blocks.Count -ne 25 -or (Compare-Object @($catalog.blocks.Keys) @($blocks.Name))) {
    throw 'Incomplete HaxHarvest block set.'
}
foreach ($block in $blocks) {
    $key = $block.Name
    Assert-Output "$key/Geometry/$key.vrm"
    Assert-Output "$key/Geometry/$($key)_Foundation.vrm"
    Assert-Output "$key/Geometry/$($key)_Assembly.vrm"
    Assert-Output "$($key)/$($key)_Icon.png"
    foreach ($part in 'Block','Binding','Model','Server','Client','ServerComposition','ClientComposition','Kind') {
        Assert-Output "$key/$($key)_$part.def"
    }
    if ($key -in 'HydroponicPod','HydroponicRack','GardenBed','CultureCabinet','CompactGardenBed','CulturePod') {
        $plots = if ($key -in 'HydroponicPod','CompactGardenBed','CulturePod') { 1 } else { 4 }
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
    } elseif ($key -notin 'Kitchen','IceProcessor','IceProcessorLarge') {
        $prefix = "$key/$($key)_"
        Assert-Output "${prefix}Inventory.def"
        $inv = (Get-Content "$package/Content/${prefix}Inventory.def" -Raw | ConvertFrom-Json -AsHashtable).'$Value'
        $composition = (Get-Content "$package/Content/${prefix}ServerComposition.def" -Raw | ConvertFrom-Json -AsHashtable).'$Value'
        $bound = @($composition.Components.Changed | Where-Object { $_.Value.Definition -eq $inv.Guid })
        if (!$inv.WhitelistedItems.Count -or $inv.Guid -ne $catalog.blocks[$key].inventory -or
            $bound.Count -ne 1 -or $bound[0].Index -ne 4) { throw "Invalid inventory binding for $key." }
        if ($key -in 'GeneticsLab','CompactGeneticsLab') {
            $allowed = @($catalog.crops.Values | ForEach-Object { $_.seed; $_.produce }) + @($catalog.emptyCartridge,$catalog.nutrient,$catalog.dead)
            if (Compare-Object $allowed @($inv.WhitelistedItems)) { throw "Incorrect genetics ingredient filter for $key." }
        }
    }
}
foreach ($leader in 'HydroponicPod','IngredientMill','Kitchen','ColdLocker') {
    Assert-Output "$leader/$($leader)_Group.def"
}
Assert-Output "HaxHarvest_Locale.def"
Assert-Output "GardenBed/Geometry/Soil.def"
Assert-Output "GardenBed/Geometry/Soil_cm.dds"
Assert-Output "GardenBed/Geometry/Soil_nr.dds"
$items = @(Get-ChildItem "$package/Assets/Items" -Filter '*.def' -File | Select-Object -ExpandProperty BaseName)
if ($items.Count -ne 305) { throw 'Incomplete inventory item set.' }
foreach ($item in $items) {
    Assert-Output "Items/$item.def"
    Assert-Output "Items/$($item)_Icon.png"
}
Assert-Output "Recipes/AssemblerHarvest.def"
foreach ($seed in $seeds) { Assert-Output "Recipes/$($seed.Name)" }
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
if ($NativePower) {
    node "$PSScriptRoot/tools/sdk-power.cjs" verify $SdkRoot $package
    if ($LASTEXITCODE) { throw 'Compiled native power trial is incomplete.' }
}
Write-Host "Verified $($blocks.Count) farming blocks with welding stages, $($items.Count) inventory items, $($delta.Changed.Count) assembler recipes, menu definitions and both caches."
Write-Output $project

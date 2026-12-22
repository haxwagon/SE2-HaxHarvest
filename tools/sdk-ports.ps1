#requires -Version 7
[CmdletBinding()]
param([Parameter(Mandatory)][string]$SdkRoot, [Parameter(Mandatory)][string]$Package)
$ErrorActionPreference = 'Stop'
function Read-AssetValue([string]$Path) {
    (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json -AsHashtable).'$Value'
}
$vanilla = "$SdkRoot/GameData/Vanilla/Assets"
$config = Read-AssetValue "$vanilla/System/GridConveyorSystem.def"
$actions = Read-AssetValue "$vanilla/System/UseActions/UseActionBindings.def"
$mounts = Read-AssetValue "$vanilla/System/Configurations/BlockMountPointsGeneratorConfiguration.def"
$stock = Read-AssetValue "$vanilla/Blocks/Conveyors/ConveyorJunctionNode/50/ConveyorNodeJunction50_BlockModelDefinition.partialdef"
$junction = @{}
foreach ($change in $stock.Manipulator.Dummies.Changed) {
    $junction[($change.Value.Name -replace '01$','')] = $change.Value
}
# Place the native 50 cm node beside each port. Its centre must be reachable
# in whole 25 cm steps. A native use dummy can be slightly inset into its face.
$opposite = @{
    ConveyorLeft='ConveyorRight'; ConveyorRight='ConveyorLeft'
    ConveyorTop='ConveyorBottom'; ConveyorBottom='ConveyorTop'; ConveyorBack='ConveyorFront'
}
$count = 0
$catalog = Get-Content -LiteralPath "$PSScriptRoot/sdk-ids.json" -Raw | ConvertFrom-Json -AsHashtable
foreach ($key in $catalog.blocks.Keys) {
    $model = Read-AssetValue "$Package/Content/$key/$($key)_Model.def"
    $shape = Get-Content "$Package/Assets/$key/Geometry/$($key)_collision.gltf" -Raw | ConvertFrom-Json -AsHashtable
    foreach ($i in 0..2) {
        $extent = $shape.accessors[0].max[$i] - $shape.accessors[0].min[$i]
        if ($extent -le 0 -or ($extent % .5) -ne 0) { throw "$key uses a dimension outside 0.5 m increments." }
    }
    $ports = @($model.Dummies.Changed | ForEach-Object { $_.Value } | Where-Object { $_.Name -like 'Conveyor*' })
    $expected = if ($key.StartsWith('IceProcessor')) {5} elseif ($key -in 'HydroponicPod','HydroponicRack','GardenBed','CompactGardenBed','CulturePod') {3} else {4}
    if ($ports.Count -ne $expected) { throw "$key requires $expected conveyors." }
    foreach ($port in $ports) {
        $label = "$key/$($port.Name)"
        $ref = $junction[$port.Name]
        $mate = $junction[$opposite[$port.Name]]
        if (!$ref -or !$mate -or $ref.Type -ne $port.Type -or
            $port.Type -notin $config.PipeableDummies -or $port.Type -notin $config.InteractableDummies -or
            $port.Type -notin $mounts.PrimaryMountPointDummies -or !$actions.DummyTypesMap[$port.Type]) {
            throw "$label lacks a native small conveyor binding."
        }
        foreach ($axis in 'X','Y','Z','W') {
            $q = $port.Transform.Transform.Orientation[$axis]
            $r = $ref.Transform.Transform.Orientation[$axis]
            if ([Math]::Abs($q-$r) -gt 1e-6) { throw "$label faces the wrong direction." }
        }
        $i = 0
        foreach ($axis in 'X','Y','Z') {
            if ($ref.Scale[$axis] -ne $port.Scale[$axis]) { throw "$label size mismatch." }
            $direction = [Math]::Sign([double]($ref.Transform.Transform.Position[$axis] - .125))
            $surface = $port.Transform.Transform.Position[$axis]
            $extent = $shape.accessors[0].max[$i]
            $relative = $surface - $shape.nodes[0].translation[$i]
            if ($direction -ne 0) {
                if ($relative -ne $direction * $extent) { throw "$label is off the collision face." }
            } elseif ([Math]::Abs($relative) + .25 -gt $extent) { throw "$label exceeds block bounds." }
            $offset = $surface + $direction * .25 - .125
            if (($offset % .25) -ne 0) { throw "$label misses the 25 cm placement grid." }
            $gap = [Math]::Abs($offset + $mate.Transform.Transform.Position[$axis] - $surface)
            if ($gap -gt $mate.Scale.Z / 2) { throw "$label misses its stock node by $gap m." }
            $i++
        }
        $count++
    }
}
if ($count -ne 97) { throw "Expected 97 functional conveyor ports, found $count." }
Write-Host "Verified $count compiled ports against the SDK 50 cm conveyor junction, use bindings and mounting grid."

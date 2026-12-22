# HaxHarvest crop models

[Open the 56-species harvest sheet](crop-atlas.png). Each specimen is scaled individually to show its shape. The original studies below also show the five growth stages.

| Plant | Stages | Close-up |
|---|---|---|
| Drift lettuce | [Seed to harvest](lettuce.png) | [Mature head](lettuce-close.png) |
| Orbit tomato | [Seed to harvest](tomato.png) | [Mature vine](tomato-close.png) |
| Sun wheat | [Seed to harvest](wheat.png) | [Mature grain](wheat-close.png) |

## Planting space

The pod and rack each support 38 crops, including 12 that need low gravity. Garden beds support 29 crops. Fifteen varieties grow in both hydroponics and garden beds. The culture cabinet has two shelves for the four dark cultures.

| Planter | Width × height × depth in metres | Deck above floor | Number of plots |
|---|---|---|---|
| Hydroponic pod | 0.5 × 1.5 × 0.5 | 600 mm | 1 |
| Hydroponic rack | 2.5 × 1.5 × 0.5 | 600 mm | 4 |
| Garden bed | 2.5 × 0.5 × 0.5 | 470 mm | 4 |
| Culture cabinet | 1.5 × 2 × 1 | 750 and 1,400 mm | 4 |

[PlantLayout](runtime/PlantLayout.cs) converts the root from the authoring frame (+Z up) into the block frame (+Y up). The centre of each block is 125 mm from its origin on each axis. The hydroponic rack has 567.5 mm spacing. Garden spots have 560 mm spacing. Culture plots sit 250 mm toward the front from the block centre and 330 mm to either side. Feeds 1 and 2 supply the lower shelf.

The pod keeps each plant at full height and uses 78% of its width and depth. The rack and bed keep the full width and use 78% depth. Garden plants alternate by half a turn. Wheat gets four clumps per plot, each at 50% width and depth and 95% height. Cultures use their original dimensions.

## Rebuild

From this directory, use Python 3, Blender 5 and .NET 10.

```powershell
python bake.py
dotnet run --project checks/Botany.Checks.csproj
blender --background --factory-startup --python-exit-code 1 --python render.py -- --atlas
blender --background --factory-startup --python-exit-code 1 --python render.py -- barley oyster --export --close
```

The last command accepts any space-separated plant IDs from [catalog.js](../catalog.js). Add `--no-render` for exports alone. Each export writes 20 FBX files per species to the ignored `bin/` folder. Blender prepares smooth shading, planar UVs and tangents for each mesh. The tray in each stage study is a display stand.

## Runtime rendering

[crops.py](crops.py) and [flora.py](flora.py) define the leaf, flower, grain, fruit, mushroom and stem geometry. [bake.py](bake.py) produces the C# data and [geometry report](report.json) for all 56 crops at five stages and four levels of detail. Use `--pack-only` to regenerate C# alone or `--validate-only` to check source geometry.

The renderer reads [PlantMesh](runtime/PlantMesh.cs) through `PlantMesh.Get(stage, far, kind)`. The three original plants use individually packed meshes. The remaining 53 share a library of 26 closed shapes. Each part stores colour IDs and a local transform. The renderer expands a model on first use and caches the result. Treat its returned arrays as immutable. Edit [PlantMesh.template](PlantMesh.template) to change decoding.

Near models use LOD 2, except for lettuce which uses LOD 1. Far models use LOD 3. A 6.5–7.5 m transition band prevents repeated replacements near the boundary. Geometry is grouped by tint using the game's FabricColorable material. Dense groups split across batches to keep every draw within 16-bit index limits. Temporary grid-relative models use third-person render flags and deferred disposal. Plant meshes have no collision.

## Checks before sharing

Source and runtime checks cover topology, normals, finite positions, paired edges, winding, triangle budgets, catalog keys, growth stages and both runtime viewing distances. Individual plots are tested against the four SDK colliders, planting surfaces, cabinet shelves, pane clearances and overhead fixtures. The tests include the 2 mm render margin.

In a test world, check mixed plantings and full rows, both culture shelves, moving grids, rotated pods, repeated harvesting, camera turns, alt-tab, distance changes and reloads. Look for flickering, black triangles and stale displays. Offline tests cannot verify the live game renderer.

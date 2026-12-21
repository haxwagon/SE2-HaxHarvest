# Crop geometry

Every plant grows in block-local metres along +Z. Place the origin at the centre of the seed sleeve on the planting surface. The tray in each review render is a display stand. The exported plant contains the small coir plug, the crop and its seed or fruit.

| Crop | Growth studies | Detail | Intended clearance |
|---|---|---|---|
| Drift lettuce | [Stages](lettuce.png) | [Mature](lettuce-close.png) | Ø 550 mm × 460 mm |
| Orbit tomato | [Stages](tomato.png) | [Mature](tomato-close.png) | Ø 550 mm × 1 m |
| Sun wheat | [Stages](wheat.png) | [Mature](wheat-close.png) | Ø 550 mm × 1 m |

The study sheets scale each species independently. The pod and rack share the same planting height and hydroponic crops.

## Rebuild

Run from this directory with Python 3, Blender 5 and .NET 10.

```powershell
python bake.py
dotnet run --project checks/Botany.Checks.csproj
blender --background --factory-startup --python-exit-code 1 --python render.py -- lettuce tomato wheat --export --close
```

The Python generator validates four levels of detail at five growth stages for each crop. [report.json](report.json) records bounds and mesh sizes. Blender validates the mesh, planar UV projections and tangents before writing 60 FBX files to the ignored `bin/` folder. Add `--no-render` for export-only builds. FBXs use the same axis, unit and tangent conventions as HaxInventory. The material names identify the botanical palette. The live renderer uses the game's FabricColorable material, tinted separately for each of eight botanical colours.

## Runtime contract

The generated [PlantMesh](runtime/PlantMesh.cs) contains 30 meshes. Use `PlantMesh.Get(stage, far, kind)` with stages 0 through 4 and a `PlantKind`. Near uses LOD 1 for lettuce and LOD 2 for tomato and wheat. Far uses LOD 3. Each colour byte belongs to one triangle. Treat all returned arrays as read-only. Each plant uses local metres with unsigned height and signed horizontal coordinates.

[PlantLayout](runtime/PlantLayout.cs) places the plants in the block frame. The up axis in this frame is +Y. All three growers are 500 mm deep. The block centre lies 125 mm from the origin on each axis. Positions below are in metres, with i from 0 to 3.

| Planter | Width × height × depth | Deck above floor | Root (X, Y, Z) | Planting |
|---|---|---|---|---|
| Pod | 0.5 × 1.5 × 0.5 | 0.6 | (0.125, −0.025, 0.125) | One lettuce or tomato |
| Rack | 2.5 × 1.5 × 0.5 | 0.6 | (0.125 − (i − 1.5) × 0.5675, −0.025, 0.125) | Lettuce or tomato in each socket |
| Garden bed | 2.5 × 0.5 × 0.5 | 0.47 | (0.125 − (i − 1.5) × 0.56, 0.345, 0.125) | One tomato or four wheat clumps per spot |

The compact pod keeps both hydroponic crops at full height and scales its width and depth to 78%. The rack and garden bed keep the original width of lettuce and tomatoes and use 78% depth. The tomato plants in the bed alternate by half a turn. Wheat clumps sit at offsets of ±100 mm in X and ±94 mm in Z. The renderer varies their rotation and uses 50% width and depth and 95% height. Each half of the bed has its own colour batches to keep a full stand of wheat within 16-bit indices.

The Python and C# checks reject invalid indices, zero-area triangles, open edges and positions outside the planting space. The generator also rejects duplicate triangles and enforces a 16-bit index budget even after splitting every triangle corner. The leaves have thickness. Organic layers may intersect, particularly inside a leaf rosette.

The C# layout checks exercise all species combinations across five stages and both viewing distances. A second pass reads the three SDK collision models and tests each socket separately against the planting surface, overhead fixtures and a 218 mm depth allowance on either side of the centre. The pod also has a 218 mm radial limit to clear all four corner posts. The test includes the 2 mm render margin and checks neighboring rows spaced 500 mm apart.

The renderer tracks the eight nearest planted blocks within 22 m and updates at most one block's geometry per frame. It uses grid-relative temporary models, third-person render flags, deferred disposal and a 6.5–7.5 m transition band. Plant meshes have no collision. Test camera turns, moving grids, repeated harvesting, LOD crossings, alt-tab and reload for black triangles. Geometry validation alone cannot verify the renderer.

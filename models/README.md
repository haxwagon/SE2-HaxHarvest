# HaxHarvest block models

Run these commands from the HaxHarvest directory with Blender 5.0.1 on PATH. Build the final housings first so each construction stage can reference the finished block's collider. The verifier reads all 281 exported FBXs into a clean scene and checks them against the definitions. The three review commands render the 69 highest-detail meshes in [Construction.png](Construction.png), [Equipment.png](Equipment.png) and [Compact.png](Compact.png) and save the corresponding Blender scenes.

```powershell
blender -b --factory-startup --python-exit-code 1 --python models/blocks.py -- --fit
blender -b --factory-startup --python-exit-code 1 --python models/construction.py
blender -b --factory-startup --python-exit-code 1 --python models/verify.py
blender -b --factory-startup --python-exit-code 1 --python models/review.py
blender -b --factory-startup --python-exit-code 1 --python models/review.py -- --equipment
blender -b --factory-startup --python-exit-code 1 --python models/review.py -- --compact
```

To refresh a single preview and its editable scene without rewriting SDK assets, use `-- --previews --fit GardenBed`. The `--fit` flag uses the local botany module to place sample crops after saving the static block scene. Omit that flag to render only the hardware. Use `-- --icons-only` to export all game assets while skipping the larger studio renders and scene files.

The procedural sources are `blocks.py`, `equipment.py`, `compact.py`, `construction.py`, `soil.py` and `sdk.py`. Regenerating scenes replaces edits made directly in the generated .blend files. The SDK project loads geometry and icon files from `Mod/HaxHarvest/Assets/<block>`. The Garden Bed also uses a 512² procedural soil texture set, packed in the studio file and exported as SDK composite textures. Run the SDK build again after changing these assets.

The open frame appears at the start of welding. At 53.33%, the intake, couplings and each machine’s internal mechanisms appear. At full integrity the sealed cabinet and service controls replace the open assembly. Each stage shares a rigid box with the final block, so its footprint remains consistent while welding.

| Block | Game dimensions in metres, X × Y × Z | LODs, foundation / assembly / complete | Finished triangles from near to far |
|---|---|---|---|
| [Hydroponic Pod](HydroponicPod-fit.png) | 0.5 × 1.5 × 0.5 | 4 / 4 / 4 | 5842 / 1300 / 180 / 12 |
| [Ice Processor, small](IceProcessor.png) | 0.5 × 1.5 × 0.5 | 4 / 4 / 4 | 8546 / 1608 / 256 / 12 |
| [Ice Processor, large](IceProcessorLarge.png) | 1.5 × 2 × 1.5 | 5 / 5 / 5 | 9566 / 1988 / 256 / 28 / 12 |
| [Garden Bed](GardenBed-fit.png) | 2.5 × 0.5 × 0.5 | 4 / 4 / 4 | 8216 / 1140 / 216 / 12 |
| [Hydroponic Rack](HydroponicRack-fit.png) | 2.5 × 1.5 × 0.5 | 4 / 4 / 4 | 9508 / 1788 / 180 / 12 |
| [Kitchen](Kitchen.png) | 2.5 × 2.5 × 1 | 4 / 5 / 5 | 9050 / 1176 / 180 / 28 / 12 |
| [Culture Cabinet](CultureCabinet-fit.png) | 1.5 × 2 × 1 | 4 / 4 / 4 | 8952 / 1140 / 336 / 12 |
| [Ingredient Mill](IngredientMill.png) | 1 × 1 × 1 | 4 / 4 / 4 | 8460 / 1288 / 240 / 12 |
| [Prep Counter](PrepCounter.png) | 2 × 1 × 1 | 4 / 4 / 4 | 8458 / 1280 / 312 / 12 |
| [Fermenter](Fermenter.png) | 1 × 1.5 × 1 | 4 / 4 / 4 | 9220 / 1396 / 228 / 12 |
| [Vacuum Dryer](VacuumDryer.png) | 1.5 × 1 × 1 | 4 / 4 / 4 | 8080 / 1064 / 288 / 12 |
| [Cold Locker](ColdLocker.png) | 1 × 2 × 1 | 4 / 4 / 4 | 8308 / 1128 / 288 / 12 |
| [Nutrient Recycler](NutrientRecycler.png) | 1 × 1.5 × 1 | 4 / 4 / 4 | 9006 / 1152 / 228 / 12 |
| [Meal Dispenser](MealDispenser.png) | 1 × 1.5 × 1 | 4 / 4 / 4 | 8300 / 1068 / 312 / 12 |

## Compact family

[Review the nine blocks at all three stages](Compact.png). Every stage uses four LODs. The appliances are 500 × 500 × 1000 mm wide, deep and tall. The galley is 1000 × 500 × 1500 mm. Their side and rear conveyor centres sit 250 mm off the floor. The galley rear and bottom ports are offset 250 mm from the centre along negative game X.

The 500 mm garden cube uses the same 470 mm soil surface as the wide garden bed, with a single plant centred at (0.125, 0.345, 0.125). The 500 × 500 × 1500 mm culture pod has a single root at (0.125, 0.125, 0.125). Both use left, right and bottom ports.

## Coordinate contract

The Blender scenes have the origin at the bottom centre with X right, Y rear and Z up. Geometry is authored in millimetres and exported in metres. Every dimension is a multiple of 0.5 m, so the centre of each block is (0.125, 0.125, 0.125) in local game space. Plant mesh offsets map as `(-x, z, y)`. The hydroponic root deck is 0.60 m above the base. The Garden Bed planting surface is 0.47 m above its base. Use these anchors relative to the block pose. The index i ranges from 0 through 3.

| Block | Plant root in block space, m |
|---|---|
| Pod | (0.125, −0.025, 0.125) |
| Rack | (0.125 − (i − 1.5) × 0.5675, −0.025, 0.125) |
| Bed | (0.125 − (i − 1.5) × 0.56, 0.345, 0.125) |
| Culture Cabinet, 01 and 02 | (0.455 or −0.205, −0.125, −0.125) |
| Culture Cabinet, 03 and 04 | (0.455 or −0.205, 0.525, −0.125) |

The Culture Cabinet roots sit 0.75 and 1.40 m above the floor. The inspection glass and rear plenum leave a 520 mm wide, 400 mm deep and 410 mm high growing volume above each socket. The fit check tests all four species at each age and level of detail at full scale. In the Blender scene, cell 01 is front left and cell 02 front right. Cells 03 and 04 sit directly above them.

The eight models on the Equipment sheet share four recessed conveyors. Each side port sits 25 cm above the floor and 25 cm from the rear. The bottom port sits on the same depth axis. The back port and front terminal share the side port height. The verifier tests the terminal target with nine rays and checks all three stages against their game definitions.

The clear space between hydroponic panes is 458 mm deep and the Pod also has 458 mm of clear width. In the Pod, lettuce and tomato meshes use 78% width and depth at their original heights. The fit render shows a mature tomato. Generating it checks both crops at all five growth stages and all four mesh resolutions for clearance around the panes, corners and lights. The Rack and Garden Bed use 78% depth and full width for leafy and fruit crops. The Garden Bed has a 442 mm soil opening. Its wheat grows in groups of four with 100 mm lateral and 94 mm depth offsets from the planting centre.

Every block has a bottom port and two side ports 25 cm above the base. Both processors and the Kitchen also have a rear port at this height. The processors have a fifth port in the centre of the top face. The Kitchen is 1 m deep. Its side and bottom port centres sit 25 cm from the rear face, at local Z = 0.375 m. The front terminal is centred 0.75 m above the base. The verification script checks that the visible yellow rings align with the conveyor dummies in the first two LODs of the assembly and finished stages. It also checks the build-stage references, collider vertices and winding, FBX bounds, metadata references, material assignments, triangle budgets, UVs, normals and tangents.

The Pod and Rack lights sit 1.44 m above the base, 10 mm below the ceiling. All five planting spots have 840 mm between socket and lights. The tallest tomato mesh measures 781.6 mm, leaving 58.4 mm overhead. The verifier measures these dimensions against the highest-detail FBX using rays from each planting spot.

## Processor gauges

Each processor has ten unlit slots and eleven tick marks. For width W and height H in metres, draw each live segment facing −Z in block space with the following dimensions. The index i runs from 0 at the bottom to 9 at the top.

| Property | Value |
|---|---|
| Centre X | 0.125 |
| Centre Y | 0.125 − H/2 + 0.5 + (0.238 + i × 0.040) × (H − 0.5) |
| Centre Z | 0.125 − 0.432 × W |
| Width | 0.132 × W |
| Height | 0.026 × (H − 0.5) |

The nearest three LODs retain the unlit backing at 0.125 − 0.427 × W. The verifier casts through each planned segment's centre and four corners to confirm the surfaces are unobstructed. The studio renders show the unlit state.

## Live checks

The studio renders approximate SE2 lighting and stock materials. The `-fit.png` images show sample plant placement only. The static housing contains no crops. In a test world, inspect the glass, the seam between soil and crop roots, and LOD transitions from several angles. Test a rotated pod on a moving grid and re-enter its view after switching cameras. Check that the shadow and ray-tracing behavior of any separately rendered growth stages stays stable. Connect stock conveyors to every port face and verify item transfer.

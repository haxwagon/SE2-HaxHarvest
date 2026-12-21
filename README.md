# HaxHarvest

[Open the portable product brief](HaxHarvest.html) · [Execution checklist](TASKS.md) · [Block models](models/README.md) · [Plant models](botany/README.md)

Single-player development build for Steam Space Engineers 2 4.1.1.97. Six blocks, three crops and three dishes are wired to the game. The brief includes future equipment, recipes, mastery and combat effects.

**Use a fresh Creative world for the first test.** Loading a trial from the original single-inventory build can discard cargo because the input now only accepts seeds. Leave those trials on their original build. Resizing a pod or rack can also change where it attaches or cause it to overlap nearby blocks.

## Build and launch

Use PowerShell 7 in this folder with the SE2 Mod SDK, .NET 10 SDK, .NET 9 runtime and Node installed.

```powershell
.\Test.ps1 -Plugin
.\Build-Mod.ps1
.\Start-Mod.ps1 -WithPlugin -CheckOnly
.\Start-Mod.ps1 -WithPlugin -FreshTest
```

Omit `-WithPlugin` for a content-only render test. The launcher checks the game version and local files. Nothing is published.

To revisit a two-inventory test, close SE2 and run `.\Start-Mod.ps1 -WithPlugin -ResumeTrial <folder-name>` with the source profile’s `trial-*` folder name from `bin`. Each run creates an isolated copy and loads its last saved world. Use the new folder printed by the launcher to resume subsequent progress. Autosave only changes that copy.

## Place the blocks

Open **G → Logistics → Storage → HaxHarvest**. Add the group to your toolbar. Use Ctrl+Shift+scroll to cycle variants. Place complete blocks on a powered grid you own. Connect a yellow small port on each grower to a processor, directly or through a working conveyor path in both directions.

| Block | Width × depth × height (m) | Role |
| --- | --- | --- |
| Hydroponic pod | 0.5 × 0.5 × 1.5 | 1 lettuce or tomato cell, any orientation |
| Hydroponic rack | 2.5 × 0.5 × 1.5 | 4 lettuce or tomato cells, any orientation |
| Garden bed | 2.5 × 0.5 × 0.5 | 4 wheat or tomato plots, sunlight and gravity |
| Small ice processor | 0.5 × 0.5 × 1.5 | 2 kg/min |
| Large ice processor | 1.5 × 1.5 × 2 | 8 kg/min |
| Kitchen | 2.5 × 1 × 2.5 | Local ingredient and meal storage, cooking and eating |

All dimensions use 0.5 m increments. Both processors have left, right, top, bottom and low rear ports. The Kitchen has left, right, bottom and rear ports, plus a front terminal. This is a separate block. The vanilla kitchen stays unchanged.

## First crop

1. Load ice in the processor and connect a powered, two-way conveyor route to the grower. Ice melts on demand. The front gauge measures the local reserve at maximum output. Each bar covers up to one minute. Ten bars span 20 kg on the small processor or 80 kg on the large one. Green means over four minutes, amber means four or less, red means two or less. A red exclamation mark means empty. The Control Panel reports the exact mass. Light demand makes the same ice last longer.
2. Make reusable seed cartridges in an Assembler. Each numbered **Seed feed** plants just its matching plot. For a mixed rack put lettuce in feeds 1 and 3 and tomatoes in 2 and 4. A stack of four in feed 1 still plants only plot 1. The pod has one feed. Each heading starts with the grower’s name.
3. Removing a cartridge pauses its crop. Put it back to resume. Switching varieties before ripening restarts only that plot. Ripe crops wait for picking. Both hydroponic sizes accept the same crops and use the same resources per plant.
4. Lettuce takes 12 simulation minutes and 0.75 kg of ice in free fall. **Tend +1** adds one unit after five seconds with the block selected. Press again to resume interrupted tending.
5. Use **Harvest** for one ripe plant or **Harvest ripe** for the whole grower. Each plot deposits a separate stack in **Harvest**. Untended plants yield six lettuce leaves, eight tomatoes or eight wheat. If space is full, make room and pick again. Empty a plot’s entire output stack by hand or conveyor to let it restart with the loaded cartridge.

After four continuous simulated hours without water or power, an active plant yields one **Dead plant matter**. Clear that stack to reuse the plot. Restoring the supply resets the timer. Shade or low gravity alone pauses a garden bed.

For optional restocking with the companion HaxInventory development build, set a Loadout minimum for each desired input. Keep the seed stock in ordinary cargo. HaxHarvest only uses items already in the local grower, processor or kitchen. HaxInventory is optional.

The empty test world is suitable for hydroponics. Garden beds require at least 0.30 g into the soil and sunlight. The current shade check tests the nearest 200 m. Distant obstructions and eclipses still need verification.

## Cook and eat

Move produce into the Kitchen. Select the Kitchen in the normal Control Panel. Queue **Cook 1** or **Cook 5** up to 32 servings. Jobs continue with the panel closed. They wait for missing ingredients, power or room to deliver. **Clear queue** keeps unused ingredients. **Eat** consumes a local serving, even at full hunger, and replaces your current meal effect.

| Trial dish | Ingredients | Time | Hunger | Benefit |
| --- | --- | --- | --- | --- |
| First harvest salad | 2 lettuce | 1 min | +18 | 15% faster tending for 8 min |
| Tomato salad | 2 lettuce + 1 tomato | 1 min | +26 | 15% faster cooking while the Kitchen is selected for 12 min |
| Tomato flatbread | 2 wheat + 1 tomato | 2 min | +38 | 20% slower hunger loss for 16 min |

## Limits and acceptance tests

- Native inventory changes, including ice spent, can survive saving. The plugin records outstanding output counts. Growth, outage timers, tending, cooking queues, hunger and buffs are session state. Test reloads only in throwaway worlds.
- Verify filter and stacking behavior, conveyor reachability, output rejection, terminal interaction and transfers in SE2. Cross-mod restocking still needs a live test.
- The simulation checks grid power. Dedicated electricity loads are design targets. Hunger has no penalties yet. No multiplayer or combat hooks are enabled.
- Compare fresh blocks with and without the plugin, including construction stages, ceilings, moving grids, close passes, shadows, alt-tab, removal and exit. Check for black triangles, flicker, loose crops and misaligned ports. Static shells use SDK geometry. Nearby crops and processor gauges use temporary grid-local rendering. Offline tests cannot verify GPU behavior.
- Run `node build.cjs` to regenerate the self-contained review page, recipe table and numerical checks after editing the brief.

## License

Original HaxHarvest work is available under the [MIT license](LICENSE). Retain the [Keen prototype notice](licenses/Keen-prototype.txt) for the bundled helpers. The game, SDK, referenced game assets and external dependencies keep their own terms.

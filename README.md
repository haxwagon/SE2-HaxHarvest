# HaxHarvest

[Portable field guide and design brief](HaxHarvest.html) · [Test checklist](TASKS.md) · [Compact lineup](models/Compact.png) · [Equipment renders](models/Equipment.png) · [Plant atlas](botany/crop-atlas.png)

Single-player test build for Space Engineers 2 **4.1.1.97**. The content project supplies blocks, items and Assembler recipes. The gameplay plugin runs the farms, food controls, cooking, hunger and meal effects. Launch them together.

## Try the first harvest

From this folder in PowerShell 7 run `.\Play.ps1`. This starts the native-power build with a new profile and an empty test world. Use **a fresh world**. Keep a separate copy of any trial you care about. Loading an older single-inventory block or a resized block can lose items or change how it attaches.

1. In **G → Logistics → Storage**, search for **HaxHarvest**. Add **Grow / Create** and **Prepare** to your toolbar. Press the selected number again to switch machines. Press **R** to switch sizes. On a powered grid you own, place a small ice processor, a hydroponic pod and a Kitchen. Allow 15 kW plus your grid’s other loads. Mate the pod and processor at their yellow ports, directly or with a two-way conveyor route.
2. Put **1 kg of ice** in the processor. Make **Drift lettuce** cartridges at an Assembler. One glass and one wire produce four cartridges. Put one in the pod’s **Seed feed**. There are no resource grants, seed selection buttons or time skips.
3. At zero g, check the pod in the Control Panel. Lettuce takes 12 simulation minutes and 0.75 kg of ice. **Tend +1** adds a leaf after five seconds with that plot selected. Resume interrupted work by selecting it again.
4. At maturity press **Harvest**. Move the resulting six leaves, or seven if tended, into the Kitchen. The cartridge stays in place. The plot restarts when the entire output stack is collected.
5. In the Kitchen, open **This station → Ready only** and select **First harvest salad**. Choose **Queue 1** three times. Each salad takes two leaves and one minute. Close the panel and let it run. Eat here or move one serving into your backpack and confirm **Eat** on the character inventory screen.
6. Creative pauses hunger by default. Use **More → Hunger → Standard** in a food station to enable Standard. Check the remaining effect time, save partway through the next crop and reload a copy. See [the acceptance checklist](TASKS.md).

### Launch choices

| PowerShell command | Purpose |
| --- | --- |
| `.\Play.ps1 -CheckOnly` | Check both local components and print the selected paths without opening SE2. |
| `.\Play.ps1` | Fresh test with native, continuous rated electrical demand. |
| `.\Play.ps1 -WithInventory` | Fresh test with the local HaxInventory companion. Resume remembers this selection. |
| `.\Play.ps1 -GridPower` | Fresh comparison using grid availability without a separate electrical load. |
| `.\Play.ps1 -ResumeTrial trial-YYYYMMDD-HHMMSS-fff` | Load a copy of a previous save. Substitute its folder name from `bin`. The launcher selects the matching electrical model. |
| `.\Start-Mod.ps1 -NativePower -FreshTest` | Content-only graphics comparison. Simulation and crop displays require the plugin. |

Each launch creates a separate `bin/trial-*` directory. Save in SE2 before exiting. Resume the newest directory that contains the save you want. Never mix the two electrical models in the same world.

## Choosing a galley

Each of the four HaxHarvest groups gets its own G-menu tile. With the gameplay plugin in single player, press the active group number again to change type. Press **R** to toggle sizes. The prep counter has one size. Stock blocks keep their normal controls. Replace the old Farm utilities toolbar slot with Grow / Create or Process.

| Toolbar group | Machine types in cycle order |
| --- | --- |
| Grow / Create | Hydroponics, garden, culture, ice processor |
| Process | Mill, fermenter, dryer, nutrient recycler |
| Prepare | Kitchen or compact galley, prep counter |
| Store | Cold locker, meal dispenser |

The compact galley combines basic hot and cold dishes. Use the Prep counter and Kitchen for the full menus.

| Setup | Equipment | Enabled load |
| --- | --- | ---: |
| Compact galley starter | Small ice processor, hydroponic pod and compact galley. Grow lettuce for salads or load raw ingredients for soups. | 12 kW |
| Salad starter | Ice processor, hydroponic pod, Prep counter. Two Drift lettuce make First harvest salad. | 10 kW |
| Hot starter | Ice processor, hydroponic pod, Kitchen. Also makes the starter salad. | 15 kW |
| Long voyage | Ice processor, hydroponic pod, Vacuum dryer. Two Dwarf apples make Airlock apple chips that keep for 18 months. | 29 kW |
| Complete kitchen with supplied crops | Kitchen, Prep counter, Ingredient mill, Fermenter and Vacuum dryer. Supply the listed crops, cultures and process ice. | 35 kW |
| Orbital farm and complete kitchen | Add one small Ice processor, one hydroponic rack and one Culture cabinet to the complete kitchen. Import surface produce. | 64 kW |

Loads exclude the rest of the grid. Bring reusable cartridges or assemble them separately. To grow the full catalog yourself, also run a sunlit garden bed with water on the surface. Ship ingredients to the cook. The kitchen itself can operate in either environment.

## Compact kitchen

[View all nine models](models/Compact.png). Each block is 0.5 m deep. The six small appliances fit in a 3 m row with the galley adding 1 m. Leave the fronts accessible. Their small conveyor ports connect left, right, back and down, with side and rear ports 0.25 m above the floor. The galley’s rear and bottom ports align under its right half when facing the controls. The two single-plot growers use left, right and bottom ports.

| Group | Compact variant | Width × depth × height (m) | Rated kW | Tradeoff |
| --- | --- | --- | ---: | --- |
| Grow / Create | Compact genetics laboratory | 0.5 × 0.5 × 1.5 | 15 | One project at half speed |
| Grow / Create | Garden bed | 0.5 × 0.5 × 0.5 | 0.5 | One sunlit plot, all garden crops |
| Grow / Create | Culture pod | 0.5 × 0.5 × 1.5 | 2 | One dark cell, all cultures |
| Process | Nutrient recycler | 0.5 × 0.5 × 1 | 1.5 | Half speed, 2 stacks and 25 kg |
| Process | Ingredient mill | 0.5 × 0.5 × 1 | 2 | Half speed, 8 stacks |
| Process | Fermenter | 0.5 × 0.5 × 1 | 2 | Half speed, 8 stacks |
| Process | Vacuum dryer | 0.5 × 0.5 × 1 | 10 | Half speed, 8 stacks |
| Prepare | Galley | 1 × 0.5 × 1.5 | 3 | 33 basic meals at half speed, 8 stacks |
| Store | Cold locker | 0.5 × 0.5 × 1 | 1 | 12 stacks and 2 minutes of cooling reserve |
| Store | Meal dispenser | 0.5 × 0.5 × 1 | 0.25 | 8 stacks |

The appliances and galley have a 100 kg limit except the recycler. Half speed doubles production time without affecting recipe yield or expiry. The galley takes raw crops and ice for non-gourmet Kitchen or Prep counter meals with up to three ingredient types. This covers 31 catalog meals and both legacy tomato dishes. Use dedicated stations for intermediate ingredients, gourmet meals and propagation. The six appliances and galley draw 19.75 kW together.

## Standard equipment

| Toolbar group | Block | Width × depth × height (m) | Rated kW | Purpose |
| --- | --- | --- | ---: | --- |
| Grow / Create | Hydroponic pod | 0.5 × 0.5 × 1.5 | 4 | One closed cell in any orientation |
| Grow / Create | Hydroponic rack | 2.5 × 0.5 × 1.5 | 16 | Four closed cells, same crop list as the pod |
| Grow / Create | Garden bed | 2.5 × 0.5 × 0.5 | 2 | Four open, sunlit plots with at least 0.30 g into the soil and up to 30° tilt |
| Grow / Create | Genetics laboratory | 1.5 × 1.5 × 2 | 60 | Three simultaneous projects |
| Grow / Create | Culture cabinet | 1.5 × 1 × 2 | 8 | Four dark culture cells |
| Grow / Create | Ice processor | 0.5 × 0.5 × 1.5 | 5 | 2 kg/min |
| Grow / Create | Large ice processor | 1.5 × 1.5 × 2 | 20 | 8 kg/min |
| Process | Nutrient recycler | 1 × 1 × 1.5 | 3 | Two units of dead matter make one nutrient |
| Process | Ingredient mill | 1 × 1 × 1 | 4 | Grains, oils and other ingredients |
| Process | Fermenter | 1 × 1 × 1.5 | 4 | Fermented ingredients |
| Process | Vacuum dryer | 1.5 × 1 × 1 | 20 | Long-life rations |
| Prepare | Kitchen | 2.5 × 1 × 2.5 | 6 | Cooked meals and beginner recipes |
| Prepare | Prep counter | 2 × 1 × 1 | 1 | Cold dishes and copies of stable strains |
| Store | Cold locker | 1 × 1 × 2 | 2 | Four times the shelf life for perishables while chilled |
| Store | Meal dispenser | 1 × 1 × 1.5 | 0.5 | Eat stored meals, soonest expiry first |

Native-power blocks draw their full rating while enabled, including idle time. The original fourteen draw 95.5 kW combined. One of each of the 25 blocks draws 192.75 kW. The processor's ten bars show minutes of ice at maximum flow, with 20 kg or 80 kg at full scale. The Control Panel shows exact stock. Both sizes have side, top, bottom and low rear ports.

## Reading the front panel

Look within 12 m of the block. The lights use the small pads on the control panel. Both ice processors retain their separate ten-bar water gauges.

| Lights | Meaning |
| --- | --- |
| One cyan light | Powered and idle. A grower may be waiting for a cartridge or suitable conditions. |
| Amber strip filling | Current job progress or the most advanced growing crop. |
| Full green strip | Product available, harvest ready or collected, dispenser stocked, or locker actively cooling. |
| Two red end lights | Check inputs, output space, circulation or expired stock in the Control Panel. |
| Amber strip shrinking on a locker | Running on backup cooling. Restore power before the last light goes out. |
| Dark | No power or no cooling reserve left. Only completed blocks show lights. |

## Farm operation

- Each numbered feed controls one plot. For a mixed rack put lettuce in 1 and 3 and tomatoes in 2 and 4. Extra cartridges in one stack do not plant other plots. Removing a cartridge pauses that crop. Replacing its variety restarts the unfinished plot.
- A ripe crop waits for **Harvest** or **Harvest ripe**. A full output blocks delivery. Empty each stack by hand or conveyor to release its plot. Four uninterrupted simulation hours without power or water kill a plant and leave dead matter for collection. Shade and low gravity pause the affected garden plots.
- Hydroponics run in any orientation. Space specialists require at most 0.10 g. Growers sample twice per second and subtract the acceleration of the plot, including rotation, from local gravity. The calculation accounts for the world's physics multiplier to stay on the cockpit's g scale. Weight readings are averaged over ten seconds. A change in growth band takes twenty seconds to settle. Garden beds use the sun and a 200 m obstruction check. Test them on a planet. The empty test world is suitable for hydroponics and cultures.
## Genetics laboratory

![Genetics labs](models/Labs.png)

The Assembler makes **Drift lettuce, Orbit tomato, Sun wheat, Iron potato, Meep bean and Cap cluster** cartridges, plus empty cartridges. One wire and one glass make four of a selected kind. The other 50 genomes are available through cultivation and research. Old cartridges still grow, and retired recipes remain defined for existing queues.

1. Put two Orbit tomato cartridges in separate feeds. Harvest each plant by hand. Keep at least two produce from each plot for breeding.
2. Place a **Genetics laboratory** or **Compact genetics laboratory** from **Grow / Create**. Supply power, fresh samples, empty cartridges and nutrients. The laboratory uses its own inventory. To get nutrients before a plant dies, use **Make trimmings** twice. Each project turns two spare produce into one dead plant matter. Recycle two dead plant matter into a nutrient.
3. Select the laboratory in the Control Panel and choose **Open laboratory**. Choose a goal, pick a crop, then review the supplies. **Back** returns one step, **Lab home** changes the goal and **Control Panel** closes the lab. **Research bays and inventory** shows active jobs and stored samples.
4. To discover a variety, choose **Research a new crop** and a crop. For example, Engine pepper needs three Meep beans, two Orbit tomatoes and one blank. Foundation projects take five minutes. Specialist projects take 15 minutes and require grade 3 inputs plus one nutrient. Exotic projects take 30 minutes and require grade 4 or better plus two nutrients. No encounter or point of interest is required.
5. **Archive a sample** consumes two fresh units of an unfamiliar variety and archives its base genome in two minutes. **Make a seed cartridge** writes a known base genome onto a blank in one minute. These operations never restore a lost special strain. Archive snapshots accompany the engineer and laboratory saves within this world.
6. **Breed a strain** requires two fresh units apiece from two independent plots of the same variety, one blank and one nutrient. Choose parents A and B, compare grades and vigor, then select a trial trait. The preview assumes a stable line, no tending, 1 g for a garden or free fall for hydroponics. A trial cartridge takes five minutes to produce. **Copy a strain** preserves a selected stable line with two matching units and a blank in 90 seconds. A Prep counter can also propagate the first stable pair in its inventory.
7. Put the trial cartridge in a compatible grower and finish three harvests. Established traits work immediately. The selected trait activates after the third harvest. Cross stable descendants to retain up to two existing traits and test a third. Shared traits take priority, followed by parent A's traits in the order below. Compare forecasts before starting. Keep backups of your best physical strains.

Projects consume their listed inputs at start and run while the terminal is closed. Compact times are doubled. Power loss pauses work and full outputs wait for space. Completed cartridges of the same crop can stack. The lab reports their lineages separately. A feed uses the first cartridge in its stack, so keep experimental strains separate.

Seed vigor runs from 1 to 5. Stock starts at 3. A cross averages both parents’ vigor and harvest grades, rounded half up. Each point above or below 3 shortens or lengthens growth by 5%. Vigor 5 adds a grade, vigor 1–2 costs a grade. Tending adds a grade and a unit of produce. Ingredient quality carries into the prepared meal.

| Strain | Change |
| --- | --- |
| Yield | Two more units, 20% more ice |
| Early | 20% shorter growth before minute rounding, one grade lower |
| Water saver | 25% less ice, 15% longer growth before rounding |
| Nutrition | One grade higher, one fewer unit |
| Hardy | Eight hours of outage tolerance, 10% longer growth |
| Keeping | 50% longer life after harvest, one fewer unit |
| Adapted | Reduces gravity penalties within the permitted growing environment |

## Meal types

Each recipe has a fixed shelf life. Cook it wherever the right equipment and ingredients are available. Time counts only while the world is simulating, with 24 hours per day and 30 days per month.

| Type | Recipes | Ambient shelf life | Food | Max bonus | Duration | Mass |
| --- | ---: | --- | ---: | ---: | --- | ---: |
| Space ration | 32 | 6–24 months | 20–35 | 20% | 10–20 min | 0.15 kg |
| Fresh meal | 92 | 3–7 days | 35–55 | 40% | 20–30 min | 0.5 kg |
| Gourmet meal | 36 | 1–3 days | 50–80 | 50% | 30–45 min | 0.8 kg |

Every ration can be supplied in space. Of the 92 fresh recipes, 32 need space-grown crops, 32 need surface crops and 28 can be supplied by either farm. Each gourmet dish requires both sources. The two starter recipes from early tests, Tomato salad and Tomato flatbread, remain available as additional fresh meals outside this count. Individual effects can have lower caps.

The cookbook filters recipes by type and shows the farm requirements, ambient lifetime and effect. Chilling perishable meals quadruples their storage time. Space rations need no cooling and age at the same rate in all storage. Older saves with tracked food retain their approximate remaining fraction of shelf life. Expired items remain expired.

## Cook and eat

Open a block’s Control Panel to see its purpose, available products and required inputs. A grower’s **Compatible crops** list shows cartridge, base yield, ice use and gravity restrictions. The machines list ready products first. Put ingredients and any listed recipe ice into that machine. Pick a product for its controls. **Ingredient sources** explains earlier processing steps and where to grow each crop.

The Kitchen, compact galley, Prep counter and both dryers have a **Cookbook**. **This station** lists only local recipes. **All meals** lists all 162 dishes and tells you where to prepare them. Use the category, benefit and ingredient menus without typing. **Ready only** shows recipes with the ingredients on hand. **Eat** lists available portions, and **More** contains hunger and reclamation controls.

- **Queue 1** and **Queue 5** add manual orders up to 32. Missing inputs, power loss or a full output pause the job. **Clear queue & target** leaves unspent inputs in storage. **Keep 5** maintains one local product without training the cook. Automatic batches use novice proficiency.
- Raw crops last 90 minutes and intermediate products last 120 minutes, or 480 for dried ingredients. Preserver extends the life of crops picked by hand. A charged locker keeps cooling for up to ten minutes without power. Reclaim expired food where dead matter is accepted. Transfer it to the Kitchen if needed.
- Each dish tracks its own skill. Manual completions award credit for up to five servings per dish per ten simulated minutes. The five ranks start at 0, 5, 15, 35 and 70 credits. Quality is derived from raw ingredients and carried through processing. Cooking skill is captured at the start of each serving.
- **Space-ghetti and Meepballs** requires orbital Stardust pepper and surface-grown wheat for the pasta. It grants 66 food and 8% faster welding for 35 minutes at novice and grade 3. At master and grade 3 the bonus is 40% for 43 minutes. Grade 5 raises it to 50% for 45 minutes.
- One meal effect is active at a time. Check the preview before replacing it. Standard hunger lasts 100 minutes at normal activity. Seated consumption is 60% and strenuous activity is 150%. Expedition increases consumption by another 25%. Starvation slows hand tools and stamina recovery without causing damage. Creative mode can pause hunger only in a Creative world.
- **Surveyor** shows permitted in-range antenna counts and distance in the suit inventory. Its percentage controls how early signals are marked weak. **Diver** triggers one carried vanilla oxygen charge at 5% plus the listed percentage points. A charge is indivisible. **Sentinel** reduces camera kick.

## Development and limits

Run these commands after a clean checkout with the Steam game and Mod SDK, Node, .NET SDK and PowerShell 7 installed.

```powershell
.\Test.ps1 -Plugin
.\Build-Mod.ps1
.\Build-Mod.ps1 -NativePower
.\Play.ps1 -CheckOnly
```

[Model pipeline](models/README.md) · [Plant pipeline](botany/README.md). Run `node build.cjs` to regenerate the review page and gameplay catalog. The review page includes longer-term design proposals. The live test checklist is authoritative for readiness.

The plugin handles one local player and up to 128 growing blocks. It saves growth, collection locks, jobs, food history and the living engineer's skill and hunger in world snapshots. It does not grant items on load. The food history retains up to 448 batches per entity and merges older batches conservatively when necessary. Metadata on dropped loose items, destroyed backpacks, third-party transfer paths and legacy saves still needs testing.

### Optional conveyor automation

HaxHarvest works alone. With both local plugins enabled, put a powered HaxInventory manager on the same conveyor network. Open **Control Panel → Hax Inventory Manager → Storage → Find inventory**. Select the equipment by name. Under **Item rules**, select an item, use a quantity button and choose a mode. **Apply rules** saves all edits for that inventory. No typing or manual scan is necessary.

| Inventory | Suggested starting rule |
| --- | --- |
| Ice Processor | **Ice → 10 → Minimum**. Leave spare ice in cargo. |
| Hydroponic Rack | Choose **Seed feed 1**, then **Drift lettuce cartridge → 1 → Minimum**. Set feed 2 to **Orbit tomato cartridge**. Configure feeds 3 and 4 separately. |
| Garden Bed | **Sun wheat cartridge → 1 → Minimum** on a feed. The picker filters by growing medium. |
| Harvest | Harvest ripe plants manually. Matching destinations can then collect loose output stacks. **Locked** keeps them on the grower and the plot waits for pickup. |
| Ingredient Mill | **Sun wheat → 4 → Minimum** and **Flour → Export**. Choose a flour job at the mill. |
| Cold Locker | **Collect compatible items** stores leftovers and allows the locker to supply other blocks' finite requests. |
| Prep Counter | Set minimums of 2 Drift lettuce and 1 Orbit tomato, then **Tomato salad → Export**. Choose Tomato salad in its cookbook. |
| Meal Dispenser | **Tomato salad → 2 → Minimum**. |
| Nutrient Recycler | Choose dead plant matter as an input and set a minimum. Export the finished nutrient to a matching destination. |

Watch **Activity** on the manager. These rules move existing items. Recipe selection, cooking, growth, tending and harvesting remain under Harvest's controls. A feed with a different cartridge needs to be emptied before a replacement can arrive. Leave room for machine output. A continuous cooking target paired with **Export** can keep making food as long as ingredients and destinations are available.

For a portable alternative, add `[Ice=10M]` to a processor's Control Panel name or `[#2 Orbit tomato cartridge=1M]` to a rack's name. Confirm the slot number on the manager. **Apply rules** overrides that inventory's name tags. **Use block rules** returns to its name tags. **[Locked]** in the name takes precedence.

Harvest advertises compatible input and output IDs for 40 inventories on 25 blocks. No plugin depends on the other. Run `node tools/loadout-check.cjs` with the sibling HaxInventory source tree for the optional combined simulation. Live conveyor behavior, save round trips and UI layout still need an in-game test. Docked equipment transfers and multiplayer simulation are outside this build.

## License

Original HaxHarvest work is available under the [MIT license](LICENSE). Retain the [Keen prototype notice](licenses/Keen-prototype.txt) for the bundled helpers. The game, SDK, referenced game assets and external dependencies keep their own terms.


## Control panel groups

Harvest ripe crops across selected growers. Multiple kitchens offer their shared recipes, queue commands and Keep 5 or Off for the selected recipe. Off preserves a different recipe target. Hunger applies to your engineer once. Prep counters can also copy a cartridge per selected counter. Mixed means the selected blocks have different settings. Choose a value to apply it to the group.

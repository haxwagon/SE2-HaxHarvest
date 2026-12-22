# HaxHarvest execution and acceptance checklist

[Player guide](README.md) · [Design brief](HaxHarvest.html) · [Block models](models/README.md) · [Plant library](botany/README.md)

The checkboxes distinguish local implementation and offline tests from observations that require an actual world. No Workshop or PluginHub release has been made for this expansion.

## 1. Save and farm foundations

- [x] Preserve numbered physical feeds, manual harvest, split collection locks, tending and the four-hour water or power outage rule. No cheat controls.
- [x] Offer reusable Assembler recipes in place of free starter grants. Support a pure grid-powered build and a separate fresh-world build using native rated loads.
- [x] Check two-way conveyor reachability, pump capacity, grams consumed, local ownership, sun direction, obstruction and gravity. Show pump reserve in-world and in the Control Panel.
- [x] Sample apparent weight at the plot, including rotation. Test free fall, support, sustained burns, tilted trays, spin, teleport and threshold changes.
- [x] Serialize versioned crop progress, credit, grades, lineages, plot origins, pending harvest stacks, station orders, freshness, mastery, hunger, stamina and current effect. Only restore marked world bundles. Preserve core progress separately if food history is too large.
- [ ] Save during growth, tending, outage, a queued recipe and partial collection. Reopen a copy and compare every state and native item count. Check a copied blueprint, respawn, grinder removal, floating pickups and exit.
- [ ] Verify ports and rated draw with a battery. Disconnect, overload, restore power and use one-way sorters. Recheck the sun ray in glass, shadow, night, near a cliff and during an eclipse. The local ray is limited to 200 m.

## 2. Equipment

- [x] Add the culture cabinet, mill, prep counter, fermenter, dryer, cold locker, nutrient recycler and meal dispenser to the existing six blocks.
- [x] Provide physical models, collision, LODs, staged welding geometry, conveyor dummies and inventory filters. Check half-metre dimensions, icon bindings, four functional toolbar groups and all 89 port positions. Process the SDK projects in both electrical configurations.
- [x] Add nine half-metre-deep compact variants with native filters, reduced processing rates or capacities, individual models, single-plot save support and separate conveyor bindings.
- [ ] Check the front strips from 1–12 m while moving or rotating the ship, before and after a reload. Block a job, clear it, take its product, pick a crop, and cut locker power. Check the existing ice gauges and crop meshes alongside the lights.
- [ ] Test the compact row with a bottom and a rear feed, transfer items through adjoining side ports, verify partial-batch reload and time the two-minute cold reserve.
- [ ] In G → Logistics → Storage, search for HaxHarvest. Pin all four tiles. Repeat a slot number to change machine type and press R for the other size. Check the single-size prep counter, locked recipes, stock blocks, scroll controls and toolbar reload. Verify 8 Grow / Create blocks, 8 Process, 3 Prepare and 4 Store.
- [ ] Check the product and ingredient cards on every station, test all five cookbook locations and verify that a different station’s recipe cannot be queued here. Confirm compatible cartridge lists and no keyboard entry needed.
- [ ] Place and connect every face in SE2. Examine each stage at close range and distance, on a moving grid, after alt-tab and on reload. Test the content-only and plugin builds separately. Reject black triangles, flicker, reversed normals and bad highlight positions.

## 3. Plants and breeding

- [x] Add five stages for all 56 varieties. Test 560 packed meshes, 2,180 layouts, 3,220 placements and clearance. Match both hydroponic sizes and validate all four growers' native seed and harvest filters.
- [x] Add all four strain tradeoffs, three qualifying harvests, propagation, two-source parent validation, nutrients, five produce grades, plant death and compost.
- [ ] Complete a trial with two separate plots. Move a trained seed stack, collect a mixed-grade harvest through a conveyor, reload and grow a copy. Verify actual 24-orientation plant placement and dense rows with the lights on.

## 4. Food and cooking

- [x] Assign fixed types and shelf lives. Check the farming requirements behind 32 space rations, 92 fresh dishes and 36 gourmet meals, including all intermediate ingredients. Confirm legacy shelf-life migration and ambient and cold expiry.
- [x] Support 160 catalog dishes, two additional legacy meals, 28 intermediates and one nutrient recipe. Verify ingredient graphs, station filters, ice costs, blocked delivery and rollback.
- [x] Provide a searchable cookbook, source instructions, availability filters, individual and batch queues, a local keep-five target, eating from the station and suit inventory, and confirmation of each meal.
- [x] Track portions by inventory and definition, maintain selected stack identity, prioritize expiry when serving, age chilled food at quarter speed and allow ten minutes of cold reserve. Keep consumable metadata bounded.
- [ ] Try physical transfers through split stacks, drop/pickup, HaxInventory, a full station and a reloaded world. Test actual screen layout with keyboard, mouse and several UI scales. Verify meal selection when stock changes during confirmation.

## 5. Mastery

- [x] Per-recipe skill, five ranks, a rolling credit limit and zero XP from stock maintenance. Freeze rank for a serving when work starts. Carry grade through multiple processing steps.
- [x] Check 4,000 cookbook combinations. The grade 5 master signature dish reaches +50% for 45 minutes. Verify skill survives a simulated save, respawn and meal replacement.
- [ ] Measure the actual welder and timer on the same block before and after a meal. Repeat after trading via cargo and reloading the world.

## 6. Hunger and effects

- [x] Standard, Expedition and Creative hunger modes, seated and strenuous activity, nonlethal fatigue, stamina and one active meal. Supply role-specific descriptions for all 32 benefits.
- [x] Bind work, suit, exploration, movement, personal combat, healing, growing, cooking and preservation effects in the local player context. Check game member references and install the actual Harmony wrappers inside the isolated compatibility host.
- [x] Adapt Surveyor to report signals within transmitter range. Diver uses the native oxygen charge. Sentinel reduces camera kick. Quartermaster speeds up attended drying.
- [ ] Measure each effect in a live single-player world. Check slope and jump transitions, medical stations, suit fuel, detector expiry, reload interruption, recoil, weapon draws, damage exclusions, cooldowns, death and respawn. Confirm no effect on other actors or grid tools.

## 7. Logistics

- [x] Local targets, missing-input messages, packaging, reserve gauges, shelf warnings, spoilage and waste recovery. Standard inventory paths support optional external restocking.
- [x] Advertise 38 inventories across 23 blocks through optional item-direction metadata. Exercise named slot policies, processing, cold storage and dispenser rules in the combined offline check. Protect seed selection, processor ice and separate harvest stacks. Preflight a combined trial with `.\Play.ps1 -WithInventory -CheckOnly`.
- [ ] Confirm HaxInventory item rules and per-slot name tags with real seed and meal stacks. Add opt-in network reservations, protected ice, permission-aware transfer across docks, multi-site production orders and return of unclaimed meals. The HTML route planner remains a simulation.
- [ ] Support optional substrate upkeep, water conversion when available, and recovery of food metadata across loose item drops and third-party moves.

## 8. Performance and distribution

- [x] Run a 500-plot water accounting test. Bound station processing per frame, cache food aging, limit metadata, validate both builds and preflight open and resume paths without launching.
- [ ] Benchmark 500 actual cells, 100 visible plants, inventory throughput, frame time, memory, renderer cleanup, save sizes and game shutdown. Test with companions and without them.
- [ ] Validate upgrades and removal on copied saves. Prepare screenshots, player installation checks, Workshop dependencies, catalog pin, license notices and platform testing before publication.
- [ ] Revisit liquid water, airtightness, temperature, native hunger and multiplayer authority when supported. Keep multiplayer inactive until server validation is complete.

## Genetics laboratory
- [x] Six Assembler starters and blanks, 50 researchable genomes, two laboratory sizes, stock G group and job lights.
- [x] Terminal workspace with archive, quality requirements, donor navigation, parent comparison and projected traits.
- [x] Preserve known genomes and active paid projects. Verify a path to every genome, inherited traits, saving, blocked delivery and selected parent debits offline.
- [ ] Verify in SE2 on a new trial and an isolated save copy. Check terminal focus and scroll at several scales, reload mid-research, split a mixed strain stack, then grow the trial across three harvests.

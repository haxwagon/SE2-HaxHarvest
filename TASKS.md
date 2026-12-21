# HaxHarvest execution checklist

The design reference is [review edition 07](HaxHarvest.html). A checked automated test is separate from an observed game result. Use a disposable single-player world for live tests. No existing world should change simply because the mod loaded.

## Current build

[Trial guide](README.md) · [Block renders and pivots](models/README.md) · [Plant studies](botany/README.md)

Use a fresh Creative profile. The earlier trial confirmed basic placement and terminal access. Its single inventory is incompatible with the new filtered seed input. Never load that save with this build. Test the six new blocks independently.

- [x] Limit every footprint and height to 0.5 m increments in the brief and SDK validation.
- [x] Add large and small processors with five supply ports, four-plot beds and racks and a one-plot pod. Separate local seed and harvest inventories. Give each plot a numbered seed feed.
- [x] Add a ten-bar water reserve display to both processors and the Control Panel. Check empty, low, full and over-scale inputs.
- [ ] Test the gauge in game after reload, refilling, power loss and irrigation. Check colors in daylight and darkness.
- [x] Add an independent Kitchen with four small conveyor ports, local storage, three recipes, a batch queue and three timed meal effects.
- [ ] Check port alignment and dual-bin transfers in a fresh world, including optional HaxInventory restocking. Test old-world migration only on copies after preserving existing cargo.

- [x] Keep ripe crops on the plant until manually picked. Send picked crops or dead plant matter to separate stacks. Hold each plot until its stack is cleared. Test partial collection, retries and four simulated hours without water or power.
- [ ] Check native hand and conveyor pickups, identical crops in adjacent plots, reloads and dead matter in game.

## 1. First harvest

- [x] Freeze the reviewed 56 crops, 28 intermediate ingredients, 160 dishes, rank and grade curves, 14 equipment concepts and irrigation rules as testable data.
- [x] Trace the prior black-triangle work in HaxDocking, HaxTethers and HaxInventory. Apply the rendering checks below.
- [x] Build the Ice processor, one-cell Hydroponic pod, four-cell rack and open Garden bed as SDK models with recessed small ports, collision, icons and a common G-menu group. Verify FBX exports, port positions, simplified collisions and distance meshes.
- [ ] Replace repeated finished meshes at construction levels with distinct build stages. Check construction progression and actual in-game port mating.
- [x] Author Drift lettuce, Orbit tomato and Sun wheat. Validate 60 meshes at five stages and four levels of detail. Inspect Blender fit previews. Check the 30 packed meshes for all three trial crops.
- [x] Register the cartridge, leaves, salad and Assembler recipe. Verify icon and content references.
- [ ] Check native inventory filtering, stacking, recipe availability and inventory transfers in game.
- [x] Implement simulation time, measured ice consumption, shared pump throttling, loss of supply and automatic resumption. Test the 12-minute, 0.75 kg, six-leaf harvest at zero g.
- [x] Bind the normal block inspector to an owned, single-player server. Check power, bidirectional routes and processor inventory. Never create food from stale client state.
- [x] Render three-dimensional lettuce separately from the housing. Reuse unchanged geometry, select nearby planted growers and switch detail with hysteresis.
- [x] Add a five-second optional tending action for a seventh leaf. Check the Grower time reduction and equal distribution with one gram per second shared by three pods.
- [x] Connect harvesting, salad preparation, hunger and Grower to block actions. Test simulated output rejection, hunger, buff duration and once-only harvest.
- [ ] In game, harvest once, recover the same seed, prepare three salads from six leaves, eat and restore hunger. Refuse a blocked output without losing the input.
- [ ] Verify native electricity demand and supply, secure one-time starter kit, player inventory use and food metadata. Test across save/load, blueprint copy, destruction and grid splits.
- [x] Process assets and generate both caches with the installed SDK. Build the plugin and check game types, members, feature bindings and the local launcher.
- [ ] Launch a content-only comparison and the plugin trial. Observe actual power checks, blocked ports, failure recovery, production and visual behavior. Test missing companion content.

## 2. Render and model acceptance for every asset

- [ ] Match the reviewed silhouettes at real scale. Give every block a distinct working mechanism, readable service side, chamfered armor, recessed fasteners, vents, protected wiring, access markings and flush mounting faces. Keep collision, service clearance, cartridge paths and conveyor centerlines in the same coordinate frame.
- [ ] Inspect large rendered views at front, three-quarter, back and gameplay distance. Check material separation, the brightest and darkest values, decal legibility, light leaks, clipping and shading. Render real G-menu thumbnails. Rework visible defects before marking an asset complete.
- [ ] Reject invalid mesh streams, non-finite or collapsed triangles, invalid indices, bad normals, singular UVs and overlapping coplanar shells. Check actual exported coordinates and each LOD, including transitions, bounding boxes, pivots and collision. Use a separate simplified collision mesh and no collision for plant leaves.
- [x] Keep permanent housings in the SDK. For disposable dynamic geometry follow HaxInventory PanelRenderer, HaxDocking DockVisual and HaxTethers MountRenderer. Use local coordinates, a grid parent, valid bounds and the temporary third-person render flag. Retire models after their entity is detached. Check shadows in the live rendering pass below.
- [ ] In game, compare content-only and plugin runs with ray tracing on and off. Test fresh blocks before interaction, all orientations, sunlight and dark interiors, camera sweeps, stage changes, tab away and back, reload, grid motion, removal and exit. Reject large black triangles, shimmer, stale props or new renderer errors. Repeat with 100 visible plants.

## 3. Complete the farms

- [ ] Add the culture cabinet. Check the rack and garden bed in game. Validate all 24 orientations for hydroponics and the gravity component into soil for beds. Verify sunlight per row, eclipses, glass, night and shade. Unknown conditions must never silently produce a harvest.
- [ ] Verify tomato and wheat in game. Convert the remaining 53 varieties to reviewed assets and five identifiable growth stages each. Work in batches by plant family, with distinct recognizable fruit, foliage, root shapes and silhouette variation. Check clearance in every allowed module.
- [ ] Build the nutrient recycler. Keep spare cartridges in normal cargo. Preserve seed lineages, three trial harvests, one stable trait, grade, protected parents, substrate and waste handling. Cover the five quality levels and all four breeding tradeoffs.
- [ ] Validate existing saves, one-time starter grants, checkpoint consistency, interrupted jobs, clone prevention and lossless rollback. Keep the mod removable using the preparation workflow in the brief.

## 4. Kitchen and player

- [x] Assign 160 recipes across 32 benefits. Check all 4,000 rank and grade combinations against the cookbook. Add six offline combat rules and test replacement, trigger thresholds, source exclusions and cooldowns.
- [ ] Confirm usable events for reload, recoil recovery, draw speed, projectile and blast damage and emergency sprint. Bind only verified effects. Keep multiplayer combat changes disabled pending server validation.

- [ ] Build the prep counter, mill, fermenter and vacuum dryer with working mechanisms and panel queues. Author food, package, utensil and inventory art. Validate every ingredient chain against the reference catalog.
- [ ] Add the cold locker and dispenser with oldest-first servings, freshness history, powered cooling, outages, drying penalties and return of unclaimed orders.
- [ ] Implement the three world presets, activity-based hunger, nonlethal penalties, one active effect and all 32 proposed player effects. Show status in inventory and block controls. Avoid additional hotkeys and persistent overlays.
- [ ] Store mastery per cook and recipe. Confirm the five standard welding bonuses of 8, 14, 22, 30 and 40 percent. Test the exceptional master plate at 50 percent for 29.7 minutes, including trade and reload. Time actual welding, drilling, fuel use and other affected actions.

## 5. Logistics, scale and release

- [ ] Implement stock targets, reservations, forecast spoilage, protected ice, dock permissions, optional HaxInventory coordination, two-site routing and the 36 recipes requiring both environments. Neither HaxInventory nor HaxOrbital is mandatory.
- [ ] Measure 500 grow cells, frame time, memory, LOD churn and simulation budgets. Test mod combinations, missing dependencies, update recovery and Linux before making compatibility claims.
- [ ] Verify content and plugin installation independently. Prepare player guide, screenshots, required dependency links, license notices, workshop validation and catalog review. No public release until requested.
- [ ] Future gates include liquid-water input, pressure and temperature, native hunger integration and multiplayer authority. Validate each against the shipping API before enabling it.

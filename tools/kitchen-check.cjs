// Run with Node alone, or add --sdk "<Space Engineers 2 - Mod SDK>" for stock comparisons.
const fs = require('node:fs')
const assert = require('node:assert/strict')
const path = require('node:path')
const root = path.resolve(__dirname, '..')
const assets = path.join(root, 'Mod', 'HaxHarvest', 'Assets')
const kitchen = path.join(assets, 'Kitchen')
const text = file => fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '')
const json = file => JSON.parse(text(file))
const read = file => json(file).$Value
const asset = file => '{G}' + read(path.join(kitchen, file + '.meta')).AssetID

// The kitchen leads the Prepare group. Every partial must copy its base.
function definition(name) {
    const file = path.join(kitchen, 'Kitchen_' + name + (name === 'Kind' ? '.def' : '.partialdef'))
    const data = read(file)
    if (name !== 'Kind') {
        assert.equal(data.PartialDefinitionKind, 'Copy')
        assert.notEqual(data.Manipulator.Guid, data.BaseDefinition)
        assert.equal(data.PriorityOverride, false)
    }
    const body = data.Manipulator ?? data
    assert.equal(body.Guid, read(file + '.meta').AssetID)
    return body
}
const kind = definition('Kind'), block = definition('Block')
const model = definition('Model'), binding = definition('Binding')
const group = read(path.join(kitchen, 'Kitchen_Group.def'))
const labels = json(path.join(assets, 'HaxHarvest.loc-texts'))
assert.equal(labels[group.Name], 'HaxHarvest · Prepare')
assert.equal(kind.OrderingPriority, 1)
assert.deepEqual(kind.BlockGroups.map(g => g.Value), [group.Guid])
assert.equal(block.BlockKind, kind.Guid)
assert.equal(block.UIData.Name, kind.Name)
assert(labels[kind.Name] && labels[kind.Description])
assert.equal(block.UIData.Icon, asset('Kitchen_Icon.png'))
assert(text(path.join(root, 'Plugin', 'Game', 'LogisticsOffers.cs')).includes(block.Guid))
const recipes = text(path.join(root, 'Plugin', 'Catalog.g.cs'))
for (const meal of ['FirstHarvestSalad', 'TomatoSalad', 'TomatoFlatbread']) {
    const item = read(path.join(assets, 'Items', meal + '.def'))
    assert(recipes.includes(item.Guid), meal + ' missing from the kitchen recipe table')
    assert.equal(item.Flags, 'Stackable')
    assert(item.MassPerUnit > 0 && labels[item.DisplayName])
}

const inventorySlot = '890eced6-417c-4097-a79b-a3a2f085713e'
const inventory = 'ea51881b-d3df-428b-9321-19ca4b06887a'
const conveyor = '60e7c36a-2b7a-4a26-bf52-3bf6a5278d7e'
for (const side of ['Server', 'Client']) {
    const prefab = definition(side), composition = definition(side + 'Composition')
    const components = composition.Components
    assert.equal(prefab._entity.Definition, composition.Guid)
    for (const table of [components, prefab._entity.ObjectBuilders]) {
        assert(table.Keys.includes(conveyor))
        assert.deepEqual(table.Removed, ['bc5652a0-1296-4040-adc3-a2b9c35d5afc'])
    }
    const ref = slot => components.Changed.find(c => components.Keys[c.Index] === slot).Value.Definition
    assert.equal(ref('d358358e-30b3-484a-b8b8-2e5568c7298b'), model.Guid)
    assert.equal(ref('91e12dcf-837b-4bec-8269-cf48c52a1e1f'), block.Guid)
    if (side === 'Server') {
        assert.equal(binding.ServerComposite, composition.Guid)
        assert.equal(ref(inventorySlot), inventory)
        assert(prefab._entity.ObjectBuilders.Keys.includes(inventorySlot))
        assert(!components.Changed.some(c => c.Value.Type?.endsWith('.InventoryComponent')))
    } else assert.equal(binding.ClientPrefab, prefab.Guid)
}

const footprint = [2.5, 2.5, 1]
const center = [.125, .125, .125]
const collider = json(path.join(kitchen, 'Geometry/Kitchen_collision.gltf'))
assert.deepEqual(collider.nodes.map(n => n.translation), [center])
assert.deepEqual(collider.accessors[0].max, footprint.map(n => n / 2))
assert.deepEqual(collider.accessors[0].min, footprint.map(n => -n / 2))
const stages = model.BuildProgressModels.map(entry => entry.Value)
assert.deepEqual(stages.map(stage => stage.BuildRatioLowerBound), [0, .5333, 1])
assert.equal(model.Model, stages[2].Model)
for (const [i, suffix] of ['_Foundation', '_Assembly', ''].entries()) {
    const stem = 'Geometry/Kitchen' + suffix
    assert.equal(stages[i].Model, asset(stem + '.model'))
    const data = read(path.join(kitchen, stem + '.model'))
    assert.equal(data.CollisionShapesAsset.AssetReference, asset('Geometry/Kitchen_collision.gltf'))
    // The SDK selects four levels for the open frame, five for both solid stages.
    assert.equal(data.GeometryAssets.length, i === 0 ? 4 : 5)
    for (const [level, lod] of data.GeometryAssets.entries()) {
        const file = stem + (level ? '_LOD' + level : '') + '.fbx'
        assert.equal(lod.AssetReference, asset(file))
        assert(fs.statSync(path.join(kitchen, file)).size > 0)
    }
}

const dummies = model.Dummies.Changed.map(c => c.Value)
const terminal = dummies.find(d => d.Name === 'TerminalFront')
assert.equal(terminal.Type, 'b15d441f-88d0-4722-a377-7adfd75579e7')
const front = terminal.Transform.Transform.Position
assert.deepEqual(front, {X:.125, Y:-.375, Z:-.357})
assert(front.Z - terminal.Scale.Z / 2 < center[2] - footprint[2] / 2, 'Terminal is behind the collider')
assert.deepEqual(dummies.find(d => d.Name === 'Particles').Transform.Transform.Position, {X:.125, Y:.125, Z:.125})
const ports = dummies.filter(d => d.Type === '29d45e5b-2ddf-4ba5-9031-885260550947')
assert.deepEqual(ports.map(d => [d.Name, ...Object.values(d.Transform.Transform.Position)]), [
    ['ConveyorLeft', -1.125, -.875, .375],
    ['ConveyorRight', 1.375, -.875, .375],
    ['ConveyorBottom', .125, -1.125, .375],
    ['ConveyorBack', .125, -.875, .625],
])
for (const d of ports) assert.deepEqual(d.Scale, {X:.5,Y:.5,Z:.05})
console.log('PASS Kitchen grouping, inventory, terminal, four ports, 14 meshes and three meals')

if (process.argv[2] === '--sdk') {
    const vanilla = path.join(process.argv[3], 'GameData/Vanilla/Assets')
    const sdk = file => read(path.join(vanilla, file))
    const actions = sdk('System/UseActions/UseActionBindings.def').DummyTypesMap
    const node = sdk('Blocks/Conveyors/ConveyorJunctionNode/50/ConveyorNodeJunction50_BlockModelDefinition.partialdef')
    const stock = node.Manipulator.Dummies.Changed.map(d => d.Value)
    assert(actions[terminal.Type])
    for (const port of ports) {
        const mate = stock.find(d => d.Name.replace(/01$/, '') === port.Name)
        assert(actions[port.Type] && mate && mate.Type === port.Type)
        for (const axis of ['X','Y','Z','W'])
            assert(Math.abs(port.Transform.Transform.Orientation[axis] - mate.Transform.Transform.Orientation[axis]) < 1e-6)
    }
    const bin = sdk('Blocks/Connectors/50/Connector50_InventoryDefinition.partialdef').Manipulator
    assert.equal(bin.Guid, inventory)
    assert.equal(bin.MaxMass, 4200)
    // Keep the stock width and height, rounding the depth up to the next half metre.
    const stockBody = json(path.join(vanilla,'Blocks/Kitchen/250/Models/NonFractured/Kitchen250_collision.gltf'))
    const solids = stockBody.nodes.filter(n => n.mesh != null && !n.name.startsWith('mountpoints_'))
    const bound = (n, axis, field) => n.translation[axis] +
        stockBody.accessors[stockBody.meshes[n.mesh].primitives[0].attributes.POSITION][field][axis]
    for (let i=0; i<3; ++i) {
        const span = Math.max(...solids.map(n => bound(n,i,'max'))) - Math.min(...solids.map(n => bound(n,i,'min')))
        assert.equal(Math.ceil((span-.00001)*2)/2, footprint[i])
    }
    console.log('PASS Kitchen250 dimensions rounded up to 0.5 m, standard inventory and native interaction bindings')
}

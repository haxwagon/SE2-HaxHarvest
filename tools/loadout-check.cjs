// Optional cross-mod check. Neither plugin references the other at build or runtime.
const fs=require('node:fs'), path=require('node:path'),{execFileSync}=require('node:child_process')
const root=path.resolve(__dirname,'..'), work=path.join(root,'bin','logistics-check')
const sibling=path.join(root,'../SE2-HaxInventory')
const other=path.resolve(process.argv[2]||(fs.existsSync(path.join(sibling,'Plugin/HaxInventory.csproj'))
    ? sibling : path.join(root,'../HaxInventory')))
const xml=p=>p.replaceAll('&','&amp;').replaceAll('"','&quot;')
const core=path.join(other,'native','HaxInventory.Core','HaxInventory.Core.csproj')
if(!fs.existsSync(core))throw Error('Pass the HaxInventory source directory to run the optional combined check.')
fs.mkdirSync(work,{recursive:true})
const checks=fs.readFileSync(path.join(root,'tests/harvest/Harvest.Checks.csproj'),'utf8')
const sources=checks.match(/<Compile Include="\.\.\/\.\.\/Plugin\/.*?\/>/g)
fs.writeFileSync(path.join(work,'Combined.csproj'),`<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net9.0</TargetFramework>
<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><NuGetAudit>false</NuGetAudit></PropertyGroup>
<ItemGroup>
<ProjectReference Include="${xml(core)}" />
${sources.join('\n')}
<Compile Include="../../tools/LogisticsCheck.cs" />
</ItemGroup></Project>`)
execFileSync('dotnet',['run','--project','Combined.csproj','-p:NuGetAudit=false'],{cwd:work,stdio:'inherit'})

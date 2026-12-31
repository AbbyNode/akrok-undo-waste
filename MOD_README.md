# Grukli Blood for Blood Any Target

Restores Grukli's **Blood for Blood** to its pre-v1.5 targeting: it can target
any monster, including monsters in the back row.

## Install

Install through r2modman or Thunderstore, with BepInExPack for Across the
Obelisk. The plugin is installed under `BepInEx/plugins`.

## Build

Build from a machine with the game and BepInEx installed:

```sh
dotnet build src/GrukliBloodForBloodAnyTarget.csproj \
  -p:GameDir="/path/to/Across the Obelisk"
```

The build creates the Thunderstore package contents under `package/`. Zip the
contents of that directory (not the directory itself) to make an r2modman
importable package.

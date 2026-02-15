# Sulfur-NoDropOnDeath

A mod for SULFUR that prevents players from dropping their items upon death.

## Usage

Players will no longer drop their items upon death, or upon exiting to the main menu from within a stage.
This also disables the reimbursement money from collection box.

## Requirements

- [BepInEx 5.x](https://github.com/BepInEx/BepInEx). Installation instructions [can be found here](https://docs.bepinex.dev/articles/user_guide/installation/index.html).
- SULFUR `v0.14.14`. Other versions will likely work, but it has not been tested.

## Installation 

Put NoDropOnDeath.dll into `..\steamapps\common\SULFUR\BepInEx\plugins\` after installing BepInEx. If the directory does not exist, either create it, or run the game with BepInEx at least once to generate it.

## Building

### Setup

The .NET Framework SDK (Developer Pack) is required to build this project, provided by the `dotnet-sdk` package on Arch.
I am using the latest version (v10.0.100), but anything above v6.0 should work.

I have only tested building on Linux; it should work on Windows, but I can't provide any details on how to do so.

The *.DLLs from `..\steamapps\common\SULFUR\Sulfur_Data\Managed` need to be copied (NOT symlinked) into `lib` folder in the project root.

### Compilation

The project can be built by running `dotnet build` in the root directory. 
This generates a lot of DLLs in the build folder, but the only important one is NoDropOnDeath.dll, which is the finished plugin.


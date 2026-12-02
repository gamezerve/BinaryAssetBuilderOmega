# Uprising Mod BuildStudio

Uprising Mod BuildStudio is a Windows SDK and asset compiler for **Command &
Conquer: Red Alert 3 Uprising 1.1**. It compiles mod sources, links them against
the game's existing assets, and produces BIG archives and a SKUDef for Uprising
to load.

## Install and build SampleMod

1. Run the single Setup EXE on 64-bit Windows 10 22H2 or Windows 11 with
   .NET Framework 4.8. Select your installed Uprising 1.1 folder. Setup defaults
   to `C:\Uprising MOD SDK` and reads the game archives to prepare local catalogs
   without changing the game. No separate `SDK-Data` folder or schema kit is needed.
2. Open `EALAModStudio.exe` and select **SampleMod**. For the first full build,
   enable **Build AptUI**, **Build Global Data**, **Build Static Data**,
   **Build Maps** and **Create BIG Files**.
3. Set **Mod Version** (for example, `1.00`) and click **Build Mod**. The finished
   Streams BIG, optional Misc BIG and SKUDef go to your Windows Documents
   folder under `Red Alert 3 Uprising/Mods/SampleMod`.

[Setup and requirements](docs/UPRISING_SDK_SETUP.md) ·
[Portable SDK documentation](alpha/Documentation/PortableSDK.md)

## Current build support

| Stage | What it builds |
| --- | --- |
| AptUI | Mod interface assets and their referenced resources. |
| Global Data | Supported global definitions and companion catalogs. |
| Static Data | Supported gameplay assets such as GameObjects, weapons, abilities and AI definitions, plus supported model, texture and audio resources. |
| Maps | Selected official-map folders, including the WorldBuilder map, local overrides and map resources. Keep custom changes in `overrides.xml` rather than the generated `map.xml`. |

The stages can be built separately. Packaging can reuse the last successful
outputs for stages you leave unchecked. Failed builds retain the previous
published package.

`AudioFile` builds use the included `sndconvert.exe` automatically when encoding
WAVs. The BuildStudio **Audio Encoder...** button has been removed. An existing
`uprising-audio-encoder.path` override still applies. Clear it to use the
default again. Ready-made `.easnd` files build without an encoder.

Compiler support does not cover every declaration exposed by the EA schemas.
Use the [decompilation review checklist](docs/UPRISING_DECOMPILATION_REVIEW_CHECKLIST.md)
for known gaps and their verification status.

## More documentation

- [AudioFile authoring](docs/AUDIOFILE_AUTHORING.md#supported-source-and-output)
- [W3D authoring](docs/W3D_AUTHORING_SUPPORT.md)
- [Build log and diagnostics](docs/RA3EP1_BUILD_LOG_CONTRACT.md)
- [Development history](docs/UPRISING_DEVELOPMENT_HISTORY.md)

The compiler's [MIT license](LICENSE) does not replace the terms of separately
licensed SDK components. See the [Setup component notices](docs/UPRISING_SDK_SETUP.md#packaging-and-notices)
for what's bundled and what's prepared from your game installation.

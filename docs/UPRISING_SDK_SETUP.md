# Uprising Mod BuildStudio Setup

<!-- Reborn: keep the Alpha layout and its editable sample together as loose release data. -->

Keep `SDK-Data` next to the Setup EXE. Run Setup, choose the installed Uprising 1.1 directory containing `Data/ra3ep1_1.1.game`, and leave the default destination `C:\Uprising MOD SDK` or choose an empty writable directory. No separate SDK kit is needed. Setup chooses a matching language/text audio pair from the installed game. It reads game archives to prepare catalogs locally and does not patch or launch the game.

Setup copies the `SDK-Data` directory contents into the SDK root, without a nested `SDK-Data` directory. `mods/SampleMod` is the Alpha sample with its original authoring inputs. Its generated `Misc/Data/Maps` subtree is not shipped. The compiler builds map outputs from `Data/Maps` when Build Maps is enabled. Shared `Art` and `Audio` remain at the SDK root, as in Alpha. `SageXML`, `Schemas` and native compiler schema/comparison inputs also come from the loose data tree. No placeholder sample or custom map extraction is used. Core tools, the Studio adapter, selected runtimes and notices are installed from the EXE. Published mods continue to go to the Windows Documents location. Uninstall preserves the editable `SampleMod` tree and the locally imported catalogs.

## Packaging and notices

| Component | Where supplied |
| --- | --- |
| Uprising compiler, adapter and SDK scripts | Setup EXE. Project MIT license in `LICENSE`. |
| EA Studio | Setup EXE. `notices/ea-mod-sdk` contains the original EA SDK EULA. |
| Alpha SampleMod and authoring data | The local `SDK-Data` companion folder. Includes the Alpha sample's map and art files as loose data. |
| SAGE Tools `sndconvert.exe` (Win32) | Setup EXE. `notices/sndconvert` contains corresponding source, GPL, LAME notice, upstream EA terms and build information. |
| DirectXTex, PowerShell, .NET, app-local VC runtime, Inno Setup | Setup EXE. Vendor notices are beside the tools or under `notices/`. |

No authoring payload, stock archive, catalog, `.game` binary or legacy `audio.dll` is embedded in the EXE. The loose companion is a local Alpha snapshot, not a grant to redistribute EA assets. Do not publicly share the EA components or external data without the relevant permission.

The unattended switches are `/DIR`, `/UPRISINGDIR`, `/ARCHIVELANGUAGE` and the usual Inno Setup command-line options. The supported target is x64 Windows 10 22H2 or Windows 11 with .NET Framework 4.8. Catalog creation failures are reported beside the Setup log. Setup and `SDK-Data` must remain together, but the destination must be separate from both the game and the loose distribution data.

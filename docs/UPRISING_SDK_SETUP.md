# Uprising Mod BuildStudio Setup

<!-- Reborn: one distributable EXE installs the editable Alpha layout without a separate data kit. -->

Run the Setup EXE by itself. No `SDK-Data` companion or separate schema kit is needed. Choose the installed Uprising 1.1 directory containing `Data/ra3ep1_1.1.game`, and leave the default destination `C:\Uprising MOD SDK` or choose an empty writable directory. Setup chooses a matching text and audio pair from the installed game. It reads game archives to prepare catalogs locally and does not patch or launch the game.

Setup installs the embedded authoring data directly to its normal SDK paths. `mods/SampleMod` is the Alpha sample with its original authoring inputs. Its generated `Misc/Data/Maps` subtree is not shipped. The compiler builds map outputs from `Data/Maps` when Build Maps is enabled. Shared `Art` and `Audio` remain at the SDK root, as in Alpha. `SageXML`, `Schemas`, the native compiler schema and comparison inputs, core tools, the Studio adapter, selected runtimes and notices all come from the EXE. Published mods continue to go to the Windows Documents location. Uninstall preserves the editable `SampleMod` tree and the locally imported catalogs.

## Packaging and notices

| Component | Where supplied |
| --- | --- |
| Uprising compiler, adapter and SDK scripts | Setup EXE. Project MIT license in `LICENSE`. |
| EA Studio | Setup EXE. `notices/ea-mod-sdk` contains the original EA SDK EULA. |
| Alpha SampleMod and authoring data | Setup EXE. The included map and art files are installed as editable SDK inputs. |
| SAGE Tools `sndconvert.exe` (Win32) | Setup EXE. `notices/sndconvert` contains corresponding source, GPL, LAME notice, upstream EA terms and build information. |
| DirectXTex, PowerShell, .NET, app-local VC runtime, Inno Setup | Setup EXE. Vendor notices are beside the tools or under `notices/`. |

No stock BIG archives, pre-extracted retail catalogs, game binaries or legacy `audio.dll` are embedded in the EXE. The embedded authoring data is a snapshot of the Alpha SDK, not a grant to redistribute EA assets. Do not publicly share the EA components or data without the relevant permission.

The unattended switches are `/DIR`, `/UPRISINGDIR`, `/ARCHIVELANGUAGE` and the usual Inno Setup command-line options. The supported target is x64 Windows 10 22H2 or Windows 11 with .NET Framework 4.8. Catalog creation failures are reported beside the Setup log. The destination must be separate from the game installation.

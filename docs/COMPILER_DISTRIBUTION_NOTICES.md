# Compiler distribution notices

<!-- Reborn: list both bundled components and prerequisites that are deliberately supplied by the user. -->

This inventory applies to the compiler-only distribution, not the complete local alpha SDK or a Reborn mod. See the manifest for individual file hashes. No endorsement by Electronic Arts or Microsoft is claimed.

| Component | How supplied | Attribution, license or setup |
| --- | --- | --- |
| Uprising compiler, including BinaryAssetBuilder Core, Utility, XmlCompiler, W3XCompiler and SageBinaryData | Bundled project assemblies and build scripts | See the root `LICENSE` for the MIT license and original Jana Mohn credit. [BinaryAssetBuilder upstream](https://github.com/Qibbi/BinaryAssetBuilder) |
| Jonathan Wilson's SAGE Tools sndconvert, including its linked simex, audiocore and LAME code | Bundled standalone Win32 EXE, launched as a separate process | `notices/sndconvert/` contains the upstream GNU GPL, LAME GNU Library GPL, Electronic Arts additional terms as supplied by upstream, exact source ZIP, build instructions, revision and hashes. [SAGE Tools upstream](https://github.com/jonwil/sagetools) |
| Microsoft DirectXTex texconv (x64) | Bundled unmodified | The MIT license accompanies the executable as `tools/compiler/DirectXTex-LICENSE.txt`. [DirectXTex upstream](https://github.com/microsoft/DirectXTex) |
| Microsoft .NET x86 framework-dependent apphost | Apphost is embedded in the compiler EXE | `notices/dotnet-apphost/` holds the unmodified license, third-party notice and version record from the x86 apphost package used for the build. See `candidate-manifest.json` for the package identity. |
| Microsoft .NET 8 Runtime (x86) | Separately installed | Runtime is not redistributed in this ZIP. Reference notices are in `notices/dotnet/`. [Official .NET 8 downloads](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) |
| Microsoft Visual C++ v14 Redistributable and Windows system libraries | Separately installed or supplied by the operating system | sndconvert uses the x86 redistributable. texconv uses the x64 redistributable, including OpenMP. This ZIP does not copy DLLs from Windows or include runtime installers. [Microsoft redistributable and terms](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) |
| Microsoft PowerShell 7, .NET Framework and EA Studio | Separately supplied when using the full local SDK or its UI | This compiler-only ZIP does not include them. PowerShell 7 runs the SDK scripts, and the EA Studio UI runs on .NET Framework. [Microsoft PowerShell](https://github.com/PowerShell/PowerShell) |
| EA data and legacy audio encoder | Not bundled | Matching SDK XML, schemas, retail catalogs and EA Studio are separate local inputs under their own terms. No game assets or legacy `audio.dll` are redistributed by this ZIP. |

The project license does not replace the separately supplied component terms. The bundled sndconvert and its source remain a separate work with their own notices. The complete local SDK is a different distribution target and is not cleared merely by this inventory.

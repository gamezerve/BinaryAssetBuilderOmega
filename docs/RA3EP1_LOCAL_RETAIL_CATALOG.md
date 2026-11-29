# Preparing the Uprising retail catalog locally

<!-- Reborn: this is an installer integration point, not a grant to distribute EA data. -->

Install the compiler and its x86 .NET runtime first. Then run `scripts/Prepare-Ra3Ep1RetailCatalogs.ps1` with `-GameDirectory` set to the installed Uprising 1.1 directory and `-SdkDirectory` set to the new SDK directory. Run it before the first BuildStudio build. The SDK and game directories must be separate. Leave `catalogs/ra3ep1` out of the installer payload, since the preparation step will not replace a pre-existing catalog.

The tool reads the retail BIG files in `Data` and creates the catalog under the SDK, not in the game. This produces linked Static, Global, Locale and Audio metadata streams, WorldBuilder sidecars, the active stock string table, and the three map-art providers used by the Yuri map resolver. It also extracts map texture TGAs from `Terrain.big`. The resolver searches normal mod and SDK `Art` paths first, then uses the imported terrain textures as a fallback. Stock music, video, game executables, and whole BIG archives are not copied. The SDK's normal schema and source library are separate inputs. English Steam Uprising 1.1 is the tested game layout. `-Language` can select matching locale archive names, but other layouts and languages are not qualified by that test.

The import validates stream headers and the matching sidecar checksums before publishing the catalog. `retail-catalog.json` records source archive entries, relative output names, SHA-256 hashes, and the two native GameObject verification record hashes. The compiler reads those records from the local Static BIN when needed. The compiler assembly carries the metadata rules, not the two original record blobs.

## Clean SDK regression

`scripts/Test-Ra3Ep1CleanCatalogBuild.ps1` takes the installed game directory and a new test output directory. It stages the current x86 compiler build and local SDK source/runtime inputs, starts without a catalog or prior build output, and imports the retail data from the installed game. It then builds and verifies Static, Global, AptUI and Maps through the BuildStudio build driver. Its report and logs are written to the test directory. The original game files are checked by hash before and after. The test does not start the game or install a mod into the user's Documents directory.

Keep the resulting `catalogs/ra3ep1` local. This mechanism replaces shipping the catalog. It does not establish redistribution rights for the separately sourced EA Studio, schemas, or XML library.

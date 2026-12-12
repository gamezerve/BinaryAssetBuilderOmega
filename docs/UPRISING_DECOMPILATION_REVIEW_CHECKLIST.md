# Uprising retail decompilation review checklist

<!-- Reborn: Tracks Mod Builder representations that conflict with read-only retail binary evidence. -->

This file is a review queue, not an authorization to change compiler layouts. Each item must be independently confirmed against the native asset stream and existing compiler tests before implementation.

## Open

- [ ] **AIStateTactic RoamingDefense — check authoring support for the unhandled retail selector.**
  - Reborn: The official and Mod Builder EP1 XSDs both list RoamingDefense. The Ep1Tactics model assigns it 11, and Marshaler.Ep1AIStrategicState.cs forwards that enum to the generic serializer, which writes the parsed numeric value.
  - Reborn: In Uprising 1.1, the native factory at 0093c470 returned null without allocation for selector 11. All other selectors 0 through 14 reached their constructor boundary. Initializer 0093f290 omitted the unsupported row while preserving neighboring valid rows. Evidence is in Reborn commit ea21d29f, Reconstruction/AITacticFactoryArchive.
  - Reborn: Build and load an authored EP1 asset to confirm end-to-end behavior. Consider a compatibility note if confirmed, and preserve enum numbering and wire layout. No compiler or gameplay change is suggested by the isolated replay alone.

- [ ] **RepairUpdate SelfAudio — refresh the historical support guide.**
  - Reborn: docs/RA3EP1_REPAIR_UPDATE.md still describes non-empty SelfAudio as rejected in its Supported scope section. The current RepairUpdateContract delegates populated reference validation to SchemaNativeContract, and the repair-audio regression fixture authors both sound references. The resolved compiler item below already records package readback.
  - Reborn: Update the current-support wording to match the covered optional strong imports. Preserve the initial 2026-10-23 rejection as historical, and keep the absence of an in-game playback test explicit. No compiler or runtime layout change is indicated by this documentation mismatch.

- [ ] **AssistedPlacementBehavior - check mixed NONE token lists.**
  - Reborn: The retail text parser at 0047ef50 calls 004681d0, which clears the mask and stops at the first NONE token. In a read-only retail replay, NONE FACING_TOWARDS and FACING_TOWARDS NONE ALLOW_SHROUDED both left 0x00000000.
  - Reborn: An isolated x86 little-endian fixture compiled the current Marshaler.Ep1AssistedPlacement.cs hint codec body and returned 0x00000002 and 0x00000008 respectively. Standalone NONE (0) and stock FACING_TOWARDS ALLOW_SHROUDED (0x0a) still match. The retail binary reader 004925f0 copies an explicit serialized mask literally. This is a text-codec parity difference, not a reproduced stock gameplay bug.
  - Reborn: Decide whether the compiler should stop at mixed NONE or reject it explicitly, and run both cases through full XML-to-native and metadata fixtures before changing the codec. Keep omitted, standalone NONE, and stock refinery inputs as controls.

- [ ] **FXList.CullTracking units for nonzero EP1 windows.**
  - Reborn: The deployed x86 FXList writer emits 1.5 for 1.5s and 2.0 for 2s at root +0x04, matching the base RA3 EA SDK. Retail Uprising 1.1 copies this word at 00488670. Its admission routine 005621b0 subtracts the value directly from the simulation frame number. A frame-100 entry with window 1.5 expired at 102. With window 2 it survived 102 and expired at 103.
  - Reborn: Check a full EP1 mod build with a nonzero authored window and compare with an original nonzero EP1 source/compiled pair if one becomes available. The 655 previously audited stock roots all have zero windows. The observed writer/runtime unit difference warrants review of the authoring behavior. The original EP1 compiler policy remains unknown. Reproduction and byte-level evidence are in the Reborn repository at Reconstruction/FxListRootLifecycle/analysis.md.

- [ ] **DeployStyleAIUpdate EP1 timing layout uses the legacy AI base.**
  - Reborn: Retail Uprising 1.1 reads `UnpackTime` from module data `+0x4c` at `0070e1a0` and `PackTime` from `+0x50` at `0070e220`. The verified consumers are the deploy and pack state deadlines at `0084200b` and `00842139`.
  - Reborn: The current `Marshaler.ModulesAIModuleData.cs` case for normalized type `0xee30dfd4` selects `DeployStyleAIUpdateModuleData` with the legacy `0x5c` base rather than the `0x4c` EP1 base. The installed x86 writer produced a `0x6c` record with explicit `1.25s` and `2.5s` at `+0x5c/+0x60`. The retail-reader offsets held `0x00000001/0x00000000`. The installed and EA EP1 XSDs agree, so this is not an XML declaration discrepancy.
  - Reborn: The retail tagged nested and standalone dispatchers for `0xee30dfd4` allocate `0x5c` and share reader `004b1c20`. Its field-hash cases put the modifier resolver destination at `+0x54` and the four bools at `+0x58..+0x5b`. Together with the time slots, all seven extension fields are shifted `+0x10` in the deployed x86 writer model. The native verifier and hash table are in Reborn commit `4ba91ad9`, `Reconstruction/DeployStyleAIAssetReader`.
  - Reborn: Before implementation, verify the linked EP1 GameObject path, omitted and unequal explicit times, representative flag values, and modifier relocation/import readback. Preserve the legacy writer routes. The reproduction in Reborn commit `a0a2331e`, `Reconstruction/DeployStyleAIUpdate`, covers the normalized AI-module dispatcher and relocatable payload. No linked retail asset-load or gameplay test has been run.
- [ ] **AssaultTransportAIUpdate EP1 — native module is missing from the AI writer dispatcher.**
  - Reborn: Retail tagged dispatch for `0x1ae125b4` allocates `0x54` and calls `004b17a0`. After the EP1 base, the reader binds `MembersGetHealedAtLifeRatio` at `+0x4c` (default 0) and `ClearRangeRequiredToContinueAttackMove` at `+0x50` (default 50). The retail transport update consumes the first field.
  - Reborn: The supplied EP1 XSD declares both fields, but the source AI module switch does not recognize the retail ID. The deployed x86 writer rejects a normalized fixture with values 0.4 and 72 as `AI module 1AE125B4 is not implemented.`
  - Reborn: Before implementation, verify the full authored EP1 GameObject path and linked asset readback, including omitted defaults and explicit values. The isolated dispatcher fixture, hashes, and retail evidence are in Reborn commit `642f54d3`, `Reconstruction/AssaultTransportAIUpdate`. No writer code or gameplay behavior was changed.

- [ ] **SpendStolenTiberiumNugget compiles, but retail EP1 has no runtime factory entry.**
  - Reborn: The retail reader and deployed x86 compiler agree on a 0x2c native record and AmountToSpend at +0x28, with default 1. Preserve the schema and writer layout.
  - Reborn: The exact factory census at 007c7df0 finds 34 of the 35 compiler-supported keys. Only 0xff7b0869 is absent. The ordinary weapon constructor at 007c87c0 skips a key that has no factory. This is a Retail 1.1 runtime coverage difference, not a malformed compiler payload.
  - Reborn: Consider an authoring compatibility note that distinguishes compile support from execution. Do not change the wire ID, block source compilation or claim gameplay support based on this finding. Evidence is in RA3 Uprising Reborn commit 4ef0a327, Reconstruction/SpendStolenTiberiumNugget. No game run was used.

## Resolved

The resolved entries record both verified compiler support and unavailable authoring routes. The closing audit checked 24 concrete class names across 21 classified items, 38 direct and inherited XML probes, and 653 linked retail BIN entries. The known StraightLine control returned 30 aligned matches.

- [x] **TiberiumGrowthModBehaviorModuleData — check the Uprising Die base and multiplier offsets.**
  - Reborn: Retail 1.1 dispatch for `0xae3a906c` at `004b2e12` routes to `00462370`, which allocates and zeroes `0x3c` bytes. Reader `0045aee0` initializes both floats to 1.0. Case-sensitive field hashes `0x2b9d526e` and `0x17336a6a` identify `GreenTiberiumMultiplier` at `+0x34` and `BlueTiberiumMultiplier` at `+0x38` respectively. The Create callback at `00769d20` uses the green scalar. Reader tag 1 with type `0x9e4f2b72` delegates to the retail Die loader `00457010`.
  - Reborn: The current GameObject writer uses the generic sequential `TiberiumGrowthModBehaviorModuleData` with a `0x24`-byte Die base, `0x2c`-byte outer record and `+0x24/+0x28` multiplier slots. EA and Mod Builder Uprising XML schemas match, so XML declarations alone do not qualify these offsets.
  - Reborn: Compile a fixture with unequal multiplier values and populated DieMux data. Check BIN/RELO/IMP and the native reader before changing the EP1 model and dispatch. No writer change or live result is claimed. Evidence is in RA3 Uprising Reborn `Reconstruction/TiberiumGrowthModifier`.
  - Reborn: Current x86 reflection disproved the stale 0x24/0x2c layout report. The existing writer already uses the retail 0x34 Die base and 0x3c allocation, but the normal EP1 GameObject route rejected the source family. The route now admits it with full source/native and tagged metadata checks. Explicit 2.5/0.75 and omitted 1.0/1.0 fixtures passed linked stream readback. Verified both original multiplier tags, nested DamageAmountRequired and relocated VETERAN storage, and no imports. No legacy writer change or live gameplay claim.

- [x] **WeaponCategory RADIATION — qualify the retail EP1 enum value.**
  - Reborn: Retail 006fb490 reads WeaponCategory at GameObject module-data +0x168. Combat-chain comparator 00826940 has a distinct case for numeric value 5, which ranks UnitCategory 1 before 2. The deployed Mod Builder x86 enum declares RADIATION=5.
  - Reborn: EA RA3 SDK 1.0.3344.32798 accepted a six-object test authored with the Uprising schema. The serialized row 27d46083/27d46083 emits 1 for explicit RADIATION, the same word as BLAST in that compiler run. The other five tested weapon values agree with the Mod Builder enum.
  - Reborn: Establish the original EP1 source-to-native mapping for RADIATION using a stock record tied to a named source before changing the enum or writer. See the RA3 Uprising Reborn TargetingCategoryRanking report and fixture.
  - Reborn: The official EP1 SovietDesolatorInfantry source explicitly declares RADIATION. Its matching retail GameObject native root contains numeric 5 at +0x168. Normal SDK fixtures emitted RADIATION=5 and BLAST=1 in the linked WeaponCategory token. Preserved the correct EP1 mapping, rather than adopting the original RA3 SDK output of 1 for both inputs.

- [x] **SpecialPower ChangeWeather omission**
  - Reborn: Retail special-power completion reads the ChangeWeather word at module-data +0x3c. It bypasses the weather setter only for 7 at 007ebf81. The named WeatherType values run from NORMAL=0 through INVALID=6.
  - Reborn: The Mod Builder scalar contract encodes omitted ChangeWeather as zero because the official attribute has no schema default. If that word reaches this retail branch, zero requests NORMAL.
  - Reborn: Compare native stock modules with omitted ChangeWeather and verify the activation branch before deciding whether an EP1-specific omission default is required. See Reconstruction/WeatherSelection in RA3 Uprising Reborn.
  - Reborn: Six named modules in retail PlayerSpellBook have an omitted source attribute but do carry the ChangeWeather token 5cdf7bfc with wire type c5006c0f and the native value zero at +0x3c. The authored omitted and explicit NORMAL controls both linked the same token and zero value through the normal SDK. Retained retail omission behavior. Forcing sentinel 7 would change behavior rather than repair serialization.

- [x] **Legacy EP1 layout index — verify formation wait fields.**
  - Reborn: The legacy reconstruction index reports AIData.WaitForOthers at +0xc5 and LocomotorTemplate.WaitForFormation at +0x17d. The deployed x86 compiler measures +0xd1 and +0x181, matching the reads in retail 00840740. Isolated authored WaitForOthers false/true changes only +0xd1. Omission matches false.
  - Reborn: Check that the next reconstruction index refresh uses the measured offsets for both records. The deployed writer already agrees with the verified WaitForOthers byte. See Reconstruction/TeamPathWaitForOthers in RA3 Uprising Reborn.
  - Reborn: The refreshed x86 index selects Ep1AIData under both the XML alias AIData and its CLR name, with WaitForOthers at +0xd1. LocomotorTemplate.WaitForFormation is +0x181. Both agree with the retail formation reader. No compiler writer change was needed.

- [x] **EP1 FXParticleSystemTemplate layout index — reconcile measured root size and Volume pointer.**
  - Reborn: The generated RA3 Uprising Reborn EP1 index reports a 0xa4-byte root and Volume at +0x8c. The deployed x86 inspector's current-layout-index reports a 0xb0-byte root and Volume at +0x94. The retail importer instructions at 006f16ef and the FXShorelineDense01 relocation both use +0x94. The measured Spline layout matches the stock start and end offsets at +0x08 and +0x14.
  - Reborn: Use the measured EP1 FXParticleSystemTemplate record in the next reconstruction-index refresh and compare its field offsets with a stock manifest/BIN/RELO fixture. The verified discrepancy is in generated index metadata. See Reconstruction/ShorelineSplineAsset in RA3 Uprising Reborn.
  - Reborn: The reconstruction index generator now imports the actual x86 FXParticleSystemTemplate layout, with size 0xb0 and Volume +0x94. The linked FXShorelineDense01 retail BIN has a nonzero pointer at +0x94 and RELO lists exactly that slot. The targeted refresh changed only the reviewed FX and formation records, not the compiler or unrelated index entries.

- [x] **EP1 kill-count script operands — compare WorldBuilder XML with the binary map.**
  - Reborn: Retail action 0x13b (SET_PLAYER_KILLS_OF_TYPE_TO_COUNTER, handler 005c3dd0) takes a player selector, an object type or type list, and a counter name. Action 0x13c (SET_PLAYER_KILLS_OF_KINDOF_TO_COUNTER, handler 005c3ef0) takes the same outer operands with a KindOf in the middle. The handlers write a named counter via 005bc250.
  - Reborn: The generated CAMP_J02_Stalingrad_Stewart and CAMP_J03_Odessa_Stewart map.xml exports represent the 0x13b actions as ParameterList with only an empty ObjectTypeList. The EP1 AssetTypeGameScriptList.xsd cannot express the player or counter operands on this asset path. Read-only CkMp comparison confirms all three operands survive in all four actions in each companion binary map. The first v3 action payload is at 0x3d2079 (Stalingrad) and 0x527af4 (Odessa). Both contain Player_1, japanodessaspecialtransportvehicle and c_transports_killed_player_1. The XML representation loses them, but the responsible exporter/compiler path is not yet established.
  - Reborn: With the binary/XML difference confirmed, round-trip a fixture with distinct player, type or KindOf, and counter operands through the actual EP1 script authoring path to locate the loss. See Reconstruction/PlayerKillStatsWrite for the read-only comparison. Do not hand-edit generated map.xml files. See Reconstruction/PlayerKillStats in RA3 Uprising Reborn.
  - Reborn: The mismatch was reproduced on all eight actions. The official GameScriptList XML schema only models ObjectType and ObjectTypeList, so it cannot round-trip selectors, KindOf or named counters on this path. The normal map package preserves the authored .map as a separate payload. Both real .map files were published through the standard Misc writer into an isolated BIG and extracted byte-for-byte unchanged. No generated map.xml was edited. This closes the packaging investigation, not standalone XML support for these operands.

- [x] **EP1 experimental Multisound profile — qualify two retail admission cases.**
  - Reborn: In the stock global catalog, SOV_TeslaTrooper_EMDisruptorsLoopMS has Control=1 (LOOP without PLAY_ONE). JAP_NanoSwarm_ShieldLoopMS resolves both child imports to AudioEventOverridable. Across 528 retail Multisound records, one uses this control and 13 child rows use this concrete type.
  - Reborn: Ra3Ep1MultisoundPlugin.ProcessInstance admits only default or PLAY_ONE and CheckImport admits only AudioEvent or Multisound concrete targets. This is an experimental-profile admission gap, not a child-stride defect or a general authoring failure. The normal authoring test passed 22 checks, including a compiled LOOP fixture, and qualified 528 stock graphs. It did not directly compile a new AudioEventOverridable child.
  - Reborn: Add these two stock witnesses to the experimental profile's admission and linked readback tests before expanding its scope. Do not change the 28-byte EP1 child stride or the legacy layout. Evidence: RA3 Uprising Reborn, Reconstruction/MultisoundProjectionAndDispatch (2f9fc142).
  - Reborn: The experimental profile now accepts the witnessed LOOP-only control and AudioEventOverridable concrete targets, without widening PLAY_ONE plus LOOP or the publication/cache policy. The profile self-test resolved both exact retail declarations and matched ordered concrete identities and all BIN/RELO/IMP bytes for both new witnesses and the three previous goldens.

- [x] **EP1 AudioEvent LimitGroup membership — qualify the populated import list.**
  - Reborn: Retail projection 005e957a reads count and pointer at serialized +0x74/+0x78 and appends four-byte entries to the runtime definition vector at +0xb8/+0xbc. Admission at 00537610 and 005e7060 treats the resolved entries as shared group pointers and compares counters to each group's limit at +0x04.
  - Reborn: The stock global stream has two eight-byte group roots, MachineGuns and MoveStarts, both Limit=3. None of 4,894 single-sound assets in the inspected global, static and audio streams has memberships. The current EP1 AudioEvent native test confirms named LimitGroup children are rejected by design even though standalone group roots are modeled. Empty-list goldens still pass.
  - Reborn: Compile a reference fixture with two differently capped groups and two AudioEvents sharing only one group. Verify native row stride, selectors, relocations, concrete import identities and linked group pointers before enabling authored memberships. Do not treat the direct Limit field as a substitute. Evidence: RA3 Uprising Reborn, Reconstruction/AudioEventAdmissionLimits (48947d97).
  - Reborn: The normal AudioEvent and AudioEventOverridable authoring route now accepts exact typed LimitGroup references. Two group roots with caps 2/4 and two events sharing only the first group passed linked SDK readback, with +0x74/+0x78, four-byte row stride, exact import identities and zeroed omission. The mixed AudioEventOverridable fixture independently resolved a local group and a stock AudioFile, and a wrong-family group target was rejected. Five unchanged retail AudioEvent goldens and the native one-row test passed. The retail linked projector and admission reader prove the layout, but no populated serialized retail original or live concurrency test is claimed. Single-file wrappers continue to reject group membership.

- [x] **EP1 stream-backed audio wrappers — qualify MusicTrack, DialogEvent and AmbientStream.**
  - Reborn: The retail projectors at 005e97e0, 005e9640 and 005e9980 all use the EP1 BaseSingleSound scalar copy then read the linked Filename pointer at +0x80. Stock samples TEMP_RAM_Music360_LoadScreen, VolumeSampleMovie and AmbStream_ArcticWasteland_Quad independently confirm the slot and bind each family descriptor.
  - Reborn: The existing legacy wrappers embed the older BaseSingleSound declaration rather than Ep1BaseSingleSound, and the inspected EP1 AudioEvent authoring plugin handles AudioEvent and AudioEventOverridable, not these three wrapper types. This is a layout and coverage gap, not evidence of incorrect bytes emitted by an active EP1 route.
  - Reborn: Qualify one populated Filename and one absent Filename per family against reference BIN, RELO and IMP data before adding or enabling an EP1 writer. Keep the legacy target unchanged. Evidence: RA3 Uprising Reborn, Reconstruction/AudioStreamFamilyProjection (aeb983fa).
  - Reborn: No writer change was necessary. The normal EP1 route already dispatches all three families to Ep1SingleFileSound (0x84-byte root), not the legacy wrappers. Six named SDK fixtures passed linked readback. Each populated Filename at +0x80 relocates to the AudioFile import at +0x84, matching the three named retail BIN/RELO/IMP witnesses and their distinct descriptor hashes. Omission preserves a 0x84-byte root with zero Filename and no relocations, imports or asset references.

- [x] **StrafeAreaUpdateModuleData — qualify populated SecondaryWeaponName indirection.**
  - Reborn: Uprising 1.1 StrafeAreaUpdate constructor `0075f8b0` loads the outer word at module data `+0x0c` at `0075f9e7`, then dereferences it at `0075f9ee` before constructing Weapon slot 1. Snapshot recovery repeats the same two loads at `0074a737/0074a73a`. WeaponName at data `+0x08` is read directly.
  - Reborn: The current populated Strafe writer uses inline `AssetReference<WeaponTemplate>` and the single-pointer marshaler's direct import. ClusterBombUpdate InitialWeaponName uses `AssetReference<WeaponTemplate>*` and the double-pointer marshaler's allocated reference cell for the equivalent native access. The local official Strafe assets leave SecondaryWeaponName absent, so they do not qualify the populated path.
  - Reborn: Compare a populated Strafe fixture's BIN/RELO/IMP with the reference-cell pattern and verify the engine's linked resolved shape before certifying the optional field. If no loader transformation supplies the extra cell, fix the native model, writer and metadata qualification together. Runtime effect and normal Strafe secondary weapon cleanup have not been demonstrated in a live session. Native evidence is in RA3 Uprising Reborn `Reconstruction/ClusterAndStrafeWeaponPaths`.
  - Reborn: The optional +0x0c slot now relocates to a four-byte WeaponTemplate import cell. The normal SDK compiled both named fixtures and linked the populated cell with the WeaponRef metadata tag. Readback verified that +0x08 stays a direct import and omission leaves +0x0c zero without an import or relocation. The omitted variant was byte-identical to the previous alpha compiler in BIN/RELO/IMP. No live game test was run.

- [x] **EP1 MissileUpdate — verify the native base and ignition tail.**
  - Reborn: Retail MissileUpdate reads FuelLifetime at module-data +0x100 (0072c325), IgnitionDelay at +0x104 (00710a6e), the travel-before-turning value at +0x108 (007a944e), IgnitionFX at +0x110 (0072c2ff), and DetonateOnNoFuel at +0x114 (0077a2c9 and 0077a409). This prefix is consistent with the 256-byte EP1 BezierProjectileBehavior base.
  - Reborn: The checked EP1 polymorphic route for wire ID 0x91840787 selects MissileUpdateModuleData. Its definition embeds the legacy BezierProjectileBehaviorModuleData and includes an ExhaustTemplate slot between IgnitionFX and DetonateOnNoFuel. EA's archived EP1 MissileUpdate.xsd specifies the detonation flag immediately after IgnitionFX.
  - Reborn: Capture a stock EP1 MissileUpdate record and compile a distinctive-value fixture through the current writer. Compare the full base, fuel and ignition offsets, reference metadata and record extent before changing the layout. See Reconstruction/MissileUpdateFlight in RA3 Uprising Reborn.
  - Reborn: The EP1 factory routes wire type 0x91840787 to a 0x118-byte allocation and reader 00490b30. No serialized witness was found in the inspected retail static, global, audio and local streams. The EP1-only writer now uses the 0x100-byte EP1 Bezier base plus the verified tail, with no legacy ExhaustTemplate. A named GameObject fixture exercised distinct time and travel values, the +0x110 local FX import and the +0x114 flag in linked BIN/IMP. The legacy writer is unchanged.

- [x] **EP1 AIBuildDelayRange stride — keep the pipeline-only id off the wire.**
  - Reborn: Retail reader 008ebf90 advances each BuildDelayRange row by 0x14, tests Difficulty at +0x10, and returns the row to 008ee130, which reads MinDelay/MaxDelay/MinTTKRatio/MaxTTKRatio at +0x00/+0x04/+0x08/+0x0c. The official schema marks id pipeline-only.
  - Reborn: Deployed Mod Builder x86 reflection reports Ep1AIBuildDelayRange size 0x1c. Its Relo.String id occupies the first eight bytes, the four values begin at +0x08, and Difficulty is at +0x18. The marshaler writes id and the generic List<T> writer uses sizeof(T). All 303 inspected stock personality records had empty BuildDelayRange lists, so a stock-only round trip cannot exercise the difference.
  - Reborn: Add a custom two-row fixture with distinct delay endpoints, TTK ratios and difficulty masks. Verify the emitted rows at stride 0x14 and the absence of an id relocation in the runtime list before changing the compiler contract. See Reconstruction/AIBuildEnemyMask in RA3 Uprising Reborn (c3dbbfd1).
  - Reborn: The EP1 writer now preserves id for source inheritance only. The normal SDK test emitted two adjacent 0x14-byte rows with different Time, TTK and difficulty values. Both ids and their row relocations were absent from the linked BIN and RELO. Legacy layout is unchanged.

- [x] **EP1 Weather Cloud vector validation**
  - Reborn: The official EP1 XSD makes CloudTextureSize and CloudOffsetPerSecond independently optional. Mod Builder allocates an authored Cloud record, leaves omitted vector pointers zero and accepts those zeroes in the optional-record contract.
  - Reborn: Retail initializer 00506b70 checks the outer Weather +0x0c pointer, then unconditionally reads both inner vectors at 00506bed and 00506bfe. The stock Weather asset supplies both vectors.
  - Reborn: Confirm the official compiler's behavior for omitted vectors before choosing verified defaults or an EP1 authoring diagnostic. See Reconstruction/WeatherRuntime in RA3 Uprising Reborn.
  - Reborn: The EP1 authoring path now rejects a present Cloud that omits either vector and reports the missing names. Omitting Cloud still uses the runtime fallback. weather-ondemand-self-test verified omitted Cloud, three incomplete cases, both vector payloads and their three relocations. The normal SDK route also linked omitted and complete Cloud and rejected a missing CloudOffsetPerSecond with the named diagnostic.

- [x] **OnDemandTexture — qualify non-default TextureType values in the precompiled DDS writer.**
  - Reborn: Retail Uprising asset type `9312b9ac` allocates 8 bytes at `004c405d`. Reader `0041fa90` initializes `+0x04` to zero and writes the authored Type dword at `0041fada` when field `84511a40` and wire type `4af085da` match. The official schema exposes StandardTexture, VolumeTexture, and CubeTexture.
  - `source/BinaryAssetBuilder.ManifestInspector/OnDemandTextureCompiler.cs` emits eight zero bytes and does not read Type in the precompiled DDS path reached from `ConscriptMultiAssetBuild.cs`. The default agrees with the retail decoder. Explicit non-default values cannot reach the emitted instance word through this writer.
  - Compile compatible default, volume, and cube DDS fixtures through the named SDK path. Compare the instance word at `+0x04`, metadata, and CDATA with the EA compiler or a stock witness. Confirm whether the supported route should serialize non-default values or reject them explicitly. See the RA3 Uprising Reborn `Reconstruction/OnDemandImageAsset` report.
  - Reborn: The retail CDATA loader passes the DDS pointer and length to `004f1b80`. That path selects 2D, volume, or cube creation from DDS image info. A successful texture creation therefore does not establish that the authored Type metadata was serialized. See the RA3 Uprising Reborn `Reconstruction/OnDemandCData` report.
  - Reborn: The precompiled DDS writer stores the EP1 TextureType ordinal at +0x04 (StandardTexture 0, VolumeTexture 1, CubeTexture 2) and checks it against the prepared DDS kind. weather-ondemand-self-test verified the three complete native headers, empty auxiliary tables and type-mismatch rejection. The normal SDK route also linked the three asset kinds, including a defaulted StandardTexture, and reproduced metadata values 0/1/2.

- [x] **EP1 campaign layout index — resolve XML names to the EP1 native records.**
  - Reborn: In the RA3 Uprising Reborn reconstruction manifest at `Analysis/Database/generated/mod_builder_layouts_ra3ep1.json`, the literal names `CampaignTemplate` and `MissionTemplate` select legacy structs from `CampaignManager.cs` even when paired with the EP1 XSD. The exact-name index has no `CampaignEnumerator` record under its XML name.
  - `CampaignManagerCompiler.Compile` already maps these XML names to `Ep1CampaignEnumerator`, `Ep1CampaignTemplate`, and `Ep1MissionTemplate`. The stock `CampaignEnumerator:CampaignEnumerator` header has a four-entry count at +0x04 and an array relocation at +0x08. Retail `0051ca80` reads the mission count and array at campaign template +0x1c and +0x20. The retail factories at `004bee90` and `004c9e3f` allocate fixed headers of 0x60 for CampaignTemplate and 0x94 for MissionTemplate. The MissionTemplate MapName descriptor is at +0x2c, with a stock relocation at +0x30.
  - Compare the reconstruction index against the EP1 compiler mappings and stock stream before using its offsets. Qualify the three XML aliases and array layouts in the index independently of the compiler writer.
  - Reborn: The compiler now exports the three actual XML aliases through current-layout-index --ep1-campaign. The reconstruction generator refreshed the XML and CLR names from the measured x86 records. The index now contains 0x0c, 0x60 and 0x94 headers with eight-byte Campaign, Mission and MapName descriptors at +0x04, +0x1c and +0x2c. The SDK linked two local references in an authored three-asset stream and matched 18 original campaign records in developer mode.

- [x] **TemporaryOwnerSpecialPowerModuleData — verify the EP1 `SlaveStatus` writer and layout.**
  - Reborn: Retail `TemporaryOwnerSpecialPower` uses module-data `+0x1dc` as the status mask. Cleanup `00813040` passes that address to `007622e0` to clear the configured flags.
  - The named EP1 XSD declares `SlaveStatus` as `ObjectStatusBitFlags`. The earlier C# module contained only the base struct, and its marshaler delegated to the base writer without reading that attribute.
  - Compile named EP1 modules with the attribute omitted and with a nonzero mask. Compare the emitted mask words, record size, relocations and metadata against a stock or EA-compiled witness. Verify the ordinary GameObject route before changing the shared writer.
  - Reborn: The original asset dispatcher for type `c662deb4` allocates and zeroes `0x1fc` bytes before invoking the reader. The `+0x1dc` argument is the start of the full 32-byte status mask. The runtime callback alone does not establish the allocation size.
  - Reborn: The named EP1 route selects its own 0x1fc-byte type. The complete-object fixture emitted zero on omission and a nonzero SlaveStatus with its original metadata tag and mask offset. The inherited special-power reference was linked and the stream and BIG passed readback.

- [x] **SupplyCenterDockUpdateModuleData — verify the named EP1 XML writer.**
  - Reborn: Retail dock action `00791d20` tests a byte at module-data `+0x20` (instruction `00791f98`). A set byte enables the credit-capacity check before payment. The retail valuation helper reads `ValueMultiplier` at `+0x1c`.
  - The EA EP1 schema declares only `ValueMultiplier` and `DistributedDeposit` after the base. The shared C# module and marshaler used by the ordinary GameObject switch insert `BonusScience` and `BonusScienceMultiplier` between them. The generated layout report estimates `DistributedDeposit` at `+0x28` for that model.
  - Reborn: Reflection against the deployed alpha x86 SageBinaryData assembly measured a 0x1c-byte DockUpdate base and a 0x2c-byte shared SupplyCenter record. ValueMultiplier is at +0x1c, BonusScience at +0x20, BonusScienceMultiplier at +0x24 and DistributedDeposit at +0x28. The named GameObject route selects that struct and the generic allocator reserves sizeof(T). A raw search in the installed static.bin and global.bin found zero occurrences of type word 0xc2f1ec20 in those two streams. An isolated false/true compile through the deployed x86 GameObject behavior dispatcher now proves the shared writer emits a 0x2c-byte module and changes only +0x28 from 0 to 1. The runtime capacity byte +0x20 stays zero in both variants. The relocation list contains only the framing pointer and both import buffers are empty.
  - Reborn: EA RA3 Mod SDK BinaryAssetBuilder 1.0.3344.32798 compiled two complete GameObjects with the named SupplyCenterDockUpdate and identical IDs. Type 0xc2f1ec20 was reached by the relocated behavior pointer. The EA record spans 0x24 bytes and changes only +0x20 from 0 to 1. ValueMultiplier stays at +0x1c, both relocation tables match, and both import tables are empty. This agrees with the retail EP1 reader and differs from the deployed shared writer. Reproducible fixture and validation are in RA3 Uprising Reborn commit f4db8ecc.
  - Reborn: Native EP1 type c2f1ec20 independently allocates 0x24 bytes in the standalone and linked routes. Reader 00475df0 initializes ValueMultiplier at +0x1c to 1.0 and writes the DistributedDeposit boolean at +0x20 (field ab005a10, wire type 77e3f4f7). The 653-stream scan found no stock module witness. The only raw tag hit belongs to a WorldBuilder animation. See RA3 Uprising Reborn commit a59bb964.
  - Verify a corrected EP1 writer with full false/true GameObject builds. Check +0x20, ValueMultiplier at +0x1c, the 0x24-byte record and relocations. Preserve separate legacy-target fixtures where required.
  - Reborn: The named EP1 route now emits the 0x24-byte type with ValueMultiplier at +0x1c and DistributedDeposit at +0x20. The full GameObject fixture independently toggled the deposit byte and retained the multiplier, with verified metadata and stream/BIG readback. The shared legacy layout still includes both science fields.

- [x] **RepairDockUpdate and RailedTransportDockUpdate — qualify named EP1 GameObject writers.**
  - Reborn: Uprising 1.1 accepts RepairDock type 14b9ef65 in a 0x20-byte record. Reader 004771c0 stores FramesForFullHeal at +0x1c as a float with a 0.0 default. RailedTransport type 729319cb uses 0x24 bytes. Reader 00477120 stores the two unsigned duration words at +0x1c and +0x20 with zero defaults. Both delegate the DockUpdate base row to 00475c70.
  - Reborn: The stock RA3 SDK rejects both named elements in GameObject/Behaviors. The standard Mod Builder EP1 GameObject choice also omits them. When the normalized nodes are supplied directly, the deployed x86 marshaler produces an 8-byte BehaviorModuleData fallback with type word 0 and ignores their derived values. The fixtures, Ghidra verifier and compiler receipt are in RA3 Uprising Reborn commit 21a93f68.
  - If these behaviors are exposed for authored EP1 GameObjects, qualify XML admission, concrete writer dispatch, defaults, explicit values and inherited filter relocation together.
  - Reborn: The SDK's effective EP1 schema now exposes the two existing named types. The full GameObject fixture verifies omitted defaults, the authored heal value and independent raw frame values, plus optional inherited filters, relocations and metadata. The stream and BIG passed readback.

- [x] **SupplyCenterProductionExitUpdate — qualify named EP1 GameObject writer.**
  - Reborn: Uprising 1.1 type 05f72d93 uses a 0x10-byte record. Native reader 0042cb80 loads independent optional 12-byte vectors through UnitCreatePoint at +0x08 and NaturalRallyPoint at +0x0c. Both module cleanup paths release the vectors.
  - Reborn: The stock EA SDK rejects the named behavior and the standard Mod Builder EP1 GameObject choice also omits it. The deployed x86 writer emits the same 8-byte BehaviorModuleData with type word 0 for normalized inputs with and without both vectors. The SupplyCenterCreate control matches the EA module record byte for byte. See RA3 Uprising Reborn commit 2d6a2ee5.
  - If exposed for authored EP1 GameObjects, qualify named schema admission, concrete type dispatch and the presence, absence and relocations of both optional vectors.
  - Reborn: The SDK's effective EP1 schema now exposes the declared type. The full GameObject fixture verifies absent and present vectors, separate relocations at +0x08/+0x0c, and all authored coordinates. The stream and BIG passed readback.

- [x] **GateProxyBehaviorModuleData — verify the direct EP1 GameObject writer.**
  - Reborn: Retail descriptor `00d03b04` registers `GateProxyBehavior` as type `0x0d6bb67b`. Factory `006fc680` and constructor `00719fb0` create a derived gate. The added field at instance `+0x50` is a runtime target pointer populated by `00767670`.
  - The EP1 `AssetTypeGameObject.xsd` directly exposes `GateProxyBehavior`, and its data XSD extends the base gate with an empty sequence. A concrete C# marshaler or dispatch entry for the proxy was not found in the reviewed sources. At the time of the initial review, the regular compile path had not been exercised for this type.
  - Compile a named proxy without an authored TypeId, set nondefault inherited gate attributes, and verify that the emitted module retains `0x0d6bb67b` and the inherited fields. Compare the payload, relocations and metadata with a stock or EA-compiled witness before changing the writer.
  - Reborn: The original asset dispatcher for `0d6bb67b` allocates a `0x44`-byte serialized record. This agrees with the fieldless EP1 derivation from the original gate record and separates it from the `0x54`-byte live module object.
  - Reborn: The normal EP1 GameObject route emits its own 0x0d6bb67b class and 0x44-byte gate layout. The authored fixture verifies inherited flags, timing, proxy text and geometry-list relocations. The serialized retail factory confirms the header extent. The authored stream and BIG passed readback.

- [x] **EP1 ProductionUpdate BonusForType — support the named weak GameObject reference.**
  - Reborn: Uprising reader 00482d80 accepts field ad0d7c8b and wire type 148ed75d, then copies the 32-bit weak ID to module +0x2c at 00482f12. The parent record stays 0x54 bytes.
  - Reborn: EA SDK 1.0.3344.32798 emitted zero when omitted and target instance ID ed05e182 when authored. The bonus word was the only payload change, with identical relocations and no imports. The earlier x86 writer rejected the explicit field with InvalidDataException. Fixture and native verification are in RA3 Uprising Reborn commit 0a4812c8.
  - Qualify absent and authored full GameObjects with a resolved weak target ID at +0x2c and no additional IMP or relocation slot. Keep the existing modifier and translation contracts covered.
  - Reborn: The named writer stores the weak GameObject ID at +0x2c with no IMP or RELO slot. The EA fixture targets RebornBonusTarget. The current SDK fixture uses the stock SovietMiner ID. Only the four bytes at the bonus field changed in the edited case. The other four production cases retained identical bytes and all five passed stream/BIG readback.

- [x] **GameplayConditionData — verify the EP1 compiler binding.**
  - Reborn: Uprising CnC3Types.xsd declares GameplayConditionData as a top-level asset. GameplayAchievementTriggerData references it. No corresponding data model or marshaler was found under source/. Verify a minimal GameplayConditionData plus GameplayAchievementTriggerData pair through EP1 source admission and binary emission.
  - Reborn: Retail reader 00489f80 initializes AllowedGameTypeBitFlags at +0x0c to SKIRMISH RANKED_ONLINE and GameDifficultyBitFlags at +0x10 to EASY NORMAL HARD BRUTAL. The difficulty field hash is d6f79a34. The verified mode indices are CAMPAIGN=0, SKIRMISH=1, ONLINE=2, and RANKED_ONLINE=3, giving a default mode mask of 0x0a. The four default difficulty bits give 0x0f. Check both defaults and explicit overrides against the retail reader.
  - Reborn: Retail dispatch for type 89a0bda4 allocates 0x2c bytes. PrimaryObject is inline at +0x14. RequiredObjectCondition and RequiredUpgradeCondition are optional pointers at +0x24 and +0x28 to 0x10- and 0x14-byte records. Verify relocations for these optional pointers, inline object data and the UpgradeRequired list. The shared base reader defaults Count to 1 at +0x00 and Unique to false at +0x08.
  - Reborn: The official trigger declaration is GameplayAchievementTriggerData. Retail type 14c84bb7 allocates 0x0c bytes and reader 004360e0 resolves GameplayConditionDataRef (0324186c) into +0x04. AchievementEventId (a69c798c) is a DWORD at +0x08. Check the trigger-to-condition reference and the event ID in the same fixture.
  - Reborn: EA BinaryAssetBuilder independently emitted type hashes `bd5c0d6e` and `1c88a92d` for the condition and trigger. The default condition used a `0x2c` header with masks `0x0a` and `0x0f`. The authored condition changed the mask words and owned the optional time and two condition pointers. The trigger had one import at `+0x04`.
  - Reborn: The ordinary SDK XML path now builds both roots. The default condition and linked trigger matched the EA asset bytes, including the trigger's +0x04 import. The populated condition matched the retail fields, default/explicit masks, five relocation sites and the EP1 0x78-byte ObjectFilter. The authored stream linked and passed readback.

- [x] **AssistedPlacementBehavior - verify the NONE placement hint mask.**
  - Reborn: Retail Uprising 1.1 reader 004925f0 passes the literal NONE at 00be5fbc to 0047ef50 before reading serialized rows. The token handler 004681d0 clears the placement mask dword at 0046826a. An omitted mask row leaves 0x00000000. An explicit serialized mask row overwrites that value at 0049267d.
  - Reborn: The earlier Marshaler.Ep1AssistedPlacement.cs substituted NONE for an omitted PlacementHint and set enum ordinal zero as bit 0, producing 0x00000001. Compare omitted and explicit NONE in a compiler fixture, inspect native and metadata masks, and retain the stock FACING_TOWARDS ALLOW_SHROUDED mask 0x0000000a as the regression control. See RA3 Uprising Reborn Reconstruction/AssistedPlacementAsset/analysis.md for the read-only verifier.
  - Reborn: The omitted and explicit NONE forms now store zero in the native mask and its metadata target. The original FACING_TOWARDS ALLOW_SHROUDED control retains 0x0a. All three full-object cases passed. The edited flags retained identical bytes and the omitted-hint comparison changed only bit zero.

- [x] **EP1 movie-archive row layout — correct stale assertions.**
  - Reborn: Retail linked static `UIConfigList:DynamicUIConfigList` contains two movie archive components. Both have 1 General, 3 Scenario, and 17 Campaign rows. The source strings and unlock values align at strides 40, 44, and 48 bytes. Rows start with a zero base word. PreviewImage is at +12, Icon at +32, Scenario UnlockRequirement at +40, and Campaign Faction/ProgressLock at +40/+44.
  - Verified all 21 PreviewImage references in each component against the retail IMP slots and the manifest asset identities.
  - The current x86 writer uses the retail layout. Updated both layout and compiler smoke assertions without changing the writer. The focused movie compiler fixture passed with BIN/RELO/IMP sizes 248/64/16.
  - Rebuilt the x86 inspector in isolation and ran the full layout-self-test through the last assertion. It returned Uprising layout self-test: OK. No additional layout failures followed the movie-archive assertions.

- [x] **SquishCollideModuleData — verify the named EP1 XML route selects the retail layout.**
  - Retail factory 006fdb50, constructor 0073ee40 and collision callback 0080fc10 confirm a float CrushAnimTime at +0x08, UseVehicleStyleCrush at +0x0c and AllowAllyCrush at +0x0d. EA EP1 schema exposes the named SquishCollide element.
  - The reviewed TypeId 0xB5EB41ED route explicitly selects the matching 0x10-byte Ep1SquishCollideModuleData. The ordinary GameObject switch still selects the legacy SquishCollideModuleData for the same ID. That legacy model writes CrushKillDelay at +0x0c and UseDirectionCheck at +0x10.
  - Compile a named EP1 SquishCollide without authored TypeId, set the two booleans independently, and compare the emitted record and metadata with a stock asset. If that path reaches the legacy switch, route it to the EP1 model and retain a separate legacy-target test.
  - Reborn: The normal EP1 complete-object path normalizes named XML without an authored TypeId and selects Ep1SquishCollideModuleData. Both independent flag variants passed module graph compilation, stock metadata comparison, stream/package readback and corruption checks. CrushAnimTime is at +0x08 and the flag bytes at +0x0c/+0x0d. The shared legacy switch is outside this EP1 path.

- [x] **FireWeaponWhenDeadBehaviorModuleData — qualify the generic EP1 dispatch.**
  - Retail die callback `007dd7d0` reads FireAtGround at `+0x8f` and UseMyKillerAsWeaponSource at `+0x90`. Registration uses `0x90ceb49c`. The EP1 schema declares both flags.
  - The reviewed EP1 selection route uses the 148-byte Ep1FireWeaponWhenDeadBehaviorModuleData and writes both bytes. The generic GameObject switch still maps the same ID to the 144-byte legacy model, which has neither field.
  - Exercise the generic EP1 authoring path with both flags set and compare its data, imports, metadata and round trip to the reviewed selection route.
  - Reborn: The normal EP1 complete-object path selects the existing EP1 writer. The fire-weapon-death-self-test passed three original native/metadata witnesses and authored nondefault/optional/corruption checks. The legacy shared switch is outside this EP1 path.

- [x] **CreateObjectDieModuleData — qualify the generic EP1 dispatch.**
  - Retail die callback `007a3790` reads CreationList at `+0x34`, required count/pointer at `+0x38/+0x3c` and forbidden count/pointer at `+0x40/+0x44`.
  - The reviewed EP1 route uses the 72-byte Ep1CreateObjectDieModuleData. The generic GameObject route for `0x3b68b768` selects the 80-byte legacy model. Its extra DebrisPortionOfSelf length/pointer pair at `+0x38/+0x3c` shifts both lists eight bytes later.
  - Exercise the generic EP1 authoring route with both upgrade lists populated and compare native offsets, imports, metadata and round trip to the reviewed EP1 route.
  - Reborn: The normal EP1 path selects the 72-byte header. The death-expanded complete-object test passed with both upgrade lists populated, plus 65 native and 70 metadata corruption refusals. The shared legacy switch is outside this path.

- [x] **FormationAssistantTemplate — check equal cell counts across rows before emitting the asset.**
  - The EP1 XSD permits each Row to contain an independent number of Cell elements. A probe against the deployed x86 SDK passed both 1,1 and 1,2 cell counts through the admitted schema and StockAssetRootCompiler.Compile. The emitted instance buffers preserved those exact counts at the 8-byte row stride.
  - Retail create callback `00584ea0` compares each row count with the first at `00584ec3`. A mismatch branches to the null return at `00584f72` before runtime allocation. Replacement callback `00584f80` performs the same check at `00584fa0` and exits before touching the current wrapper.
  - Add an authored diagnostic for unequal widths and qualify it with the rectangular and uneven fixtures. Keep each cell's variable Definition list independent. The retail rule compares the number of cells per row.
  - Reborn: Added equal-row-width validation in the EP1 writer. The 1/1-cell fixture kept identical BIN/RELO/IMP digests and the 1/2-cell fixture failed at the authored input check.

- [x] **UIMouseTacticalLookAt — diagnose ViewBookmark lists longer than eight rows.**
  - The EP1 LookAt schema declares `ViewBookmark` with `maxOccurs="unbounded"`. The x86 source-tree Mod Builder compiler accepts eight and nine rows, preserving counts 8 and 9 at instance `+0x34` in 124-byte and 132-byte buffers.
  - Retail initializer `00a5fdf0` reads the serialized count at `00a60017`, substitutes the constant 8 at `00c8e00c` when it is exceeded, and uses the capped value as the loop bound at `00a600a3`. The ninth row is emitted but receives no runtime binding.
  - Add an EP1 authoring diagnostic for more than eight rows. Re-run the 8-row and 9-row fixtures from Reborn’s `Reconstruction/UIMouseTacticalLookAt/LookAtAssetProbe.cs` against the production authoring path.
  - Reborn: Added a maximum of eight bookmark rows to EP1 authoring. Eight rows kept identical BIN/RELO/IMP digests and nine rows were rejected.

- [x] **EP1 AnimationMode comments — correct LOOP_PINGPONG and PLAY_TO_FRAME descriptions.**
  - `schemas/ra3ep1/xsd/Includes/AnimationMode.xsd` associates the play-to-frame comment with ordinal 5 LOOP_PINGPONG and the reversal comment with ordinal 6 PLAY_TO_FRAME.
  - Retail draw update dispatch at `008d92e7` routes ordinal 5 to `008d9377`, which reverses direction at boundaries. Ordinal 6 skips automatic advancement in that loop. Single-clip render state setter `004ef750` treats ordinal 6 as a target sample and selects direction relative to the current sample.
  - Correct the explanatory comments while preserving enum order and numeric values.
  - Reborn: The two explanations now match the retail dispatch. The enum order and numeric values were preserved.

- [x] **EP1 ProjectileUpdate BalloonProjectile — support the schema-supported movement mode.**
  - Reborn: Scanned all 653 linked BIN entries in the installed Uprising archives, including maps and WorldBuilder. None contained an aligned 1A5B5A69 word. The known StraightLine class returned 30 hits.
  - The independent EA BinaryAssetBuilder 1.0.3344 output and Uprising reader agree on movement ordinal 2, the relocation at ProjectileUpdate +0x18, and a four-byte 1A5B5A69 allocation with no imports. EA metadata selects the same concrete wrapper with one ProjectileMoveBase inheritance row (ABD1B08A). The straight-line control had the expected retail concrete identity and 16-byte payload.
  - Added BalloonMoveToGround to EP1 source admission, native writing, metadata generation and independent proof. Dying-projectile self-tests passed 39 checks in developer and embedded-metadata modes, including a complete named GameObject, stock falling/straight-line controls and corruption rejection.


- [x] **EP1 ProductionUpdate QuantityModifier — support populated lists.**
  - Reborn: All 52 identified retail static ProductionUpdate modules had both lists empty. Independent EA BinaryAssetBuilder 1.0.3344 produced the EP1-compatible 0x54-byte header and count/pointer at +0x3c/+0x40. The two eight-byte rows preserve weak GameObject IDs and signed counts -3/7 in source order. The metadata rows target the exact Name and Count offsets.
  - Enabled the EP1 QuantityModifier writer without enabling ProductionModifier. Complete named GameObject tests verified two distinct weak IDs, signed counts, stock-compatible metadata and package readback.

- [x] **EP1 ProductionUpdate ProductionModifier — support populated lists with native EP1 filters and upgrade imports.**
  - Reborn: The independent EA record establishes the four outer metadata tags. The retail EP1 loader at 00457F80 confirms RequiredUpgrade uses the standard strong resolver at row +0x00 and the shared ObjectFilter reader 0044A200 writes the inline filter at +0x0c. The stock SovietWallPiece filter matches that reader, including the EP1 second KindOf mask at +0x38 rather than the RA3 +0x34. The EP1 list allocator uses 0x84-byte rows.
  - The normal source route now emits zero to two rows, preserves their source order and writes the existing EP1 ObjectFilter ABI. Two distinct stock upgrade identities were written as external EP1 IMP slots at the starts of their rows. The test exercised both multipliers, omitted defaults, inline masks, a status pointer, weak include/exclude lists, and corruption rejection.
  - All five production graph/package cases passed in embedded-metadata mode. The populated case passed developer mode with 104 native and 27 metadata corruption refusals. The x86 layout test remains green.

- [x] **DestructibleEnvironmentUpdateModuleData — support the named EP1 XML route.**
  - Reborn: The independent EA GameObject fixture emits a 0x28-byte 75FE8D90 record. Retail EP1 reader 00432CA0 matches its exact field tags and uses Size at +0x08, inline vectors at +0x0c and +0x18, and Enabled at +0x24. The shared UpdateModuleData metadata comes from the native EP1 SovietRefinery witness.
  - The named EP1 route compiles two independent authored records with both vector offsets and default/nondefault vehicle size and Enabled values. Developer and embedded-metadata checks pass through complete-object stream and package readback. No installed Uprising asset instance is claimed.

- [x] **SwitchLocomotorsSpecialAbilityUpdateModuleData — compile the named EP1 module with LocomotorToSet.**
  - Reborn: EA BinaryAssetBuilder 1.0.3344 emitted class 14E031A2, tag 845D12B2 and selector words 0 for omitted and 2 for FREEFALL. EP1 reader 00490915 writes the selector at +0x108. The 0x110-byte EP1 leaf retains the live SpecialAbilityUpdate parent, native floats at +0xfc/+0x100, the strong power import at +0x104, and byte flags at +0x10c..+0x10e.
  - Reborn: locomotor-ability passed the named two-module complete GameObject, metadata and package round trip in production and developer modes. The test checks omitted defaults, FREEFALL, separate flags, power identity, and rejects native selector and metadata-class corruption.

- [x] **ReplaceSelfUpgradeModuleData — compile the named EP1 module with its option mask and weak template list.**
  - Reborn: EA BinaryAssetBuilder 1.0.3344 emitted class 53FBA9B5, option tag D0708290, default word 8, explicit mask 0x15, and ordered weak GameObject IDs. EP1 readers 00492747 and 00492782 confirm the 0x34-byte Upgrade-based storage with timing +0x24, options +0x28 and count/pointer +0x2c/+0x30.
  - Reborn: replace-self-upgrade passed the named two-module complete GameObject, metadata and package round trip in production and developer modes. The test checks inherited triggers, an explicit mask, two ordered weak IDs, empty defaults, and rejects native option and metadata-class corruption.

- [x] **SubStructureBuildUpgradeModuleData — support the named SubStructureBuild element.**
  - Reborn: The original SDKs use the SubStructureBuild XML name. The authored EA fixture and EP1 readers prove class 3176B098, list headers +0x24/+0x2c, eight-byte weak upgrade/object pairs, and 72-byte offset records with a 60-byte mask followed by the vector.
  - Reborn: substructure-build passed the GameObject and package round trip in production and developer modes with two pairs, two offsets, and empty defaults. The independent verifier rejected vector corruption.

- [x] **BeamSpecialAbilityUpdateModuleData — quarantine the obsolete writer and model.**
  - Reborn: The legacy type and writer now name their legacy role explicitly and the function no longer participates in Marshal overload resolution. The actual GameObject dispatch and metadata mapping still select the independent EP1 model.
  - Reborn: allied-unit-modules-self-test verified the original AlliedFutureTank beam through the source, native and metadata paths after the quarantine.

- [x] **DelayedWeaponFireSpecialAbilityUpdateModuleData — compile the EP1 WeaponFire extension.**
  - Reborn: EA BinaryAssetBuilder 1.0.3344 emitted concrete class 368F2215, WeaponFire parent 1E45A393, and FireDelay tag 998669E8 with explicit 4.25s and default zero. EP1 code at 00722A51 reads +0x11c, after the independently qualified 0x11c-byte WeaponFire parent. The full record is 0x120 bytes.
  - Reborn: delayed-weapon-fire passed the GameObject, metadata and complete package round trip in production and developer modes with an inherited weapon import, explicit delay and defaults. The compiler test rejects native delay corruption. The game scheduler itself was not executed.

- [x] **LeechTargetingAttachUpdateModuleData — compile with the retail EP1 Attach base.**
  - Reborn: EA emitted class CA6038A6 with only parent row E9FD14C9 and the EP1 allocator 004C9653 confirms 0x170 bytes. Retail Scout and MoneyGain attachment data independently prove the optional base records and order. EP1 dispatch now uses the EP1 base without changing legacy dispatch.
  - Reborn: leech-targeting passed complete GameObject, metadata and package tests in production and developer modes. The test checks a nonempty bone string, filter relocation, modifier identity and defaults. It rejects bone corruption.

- [x] **RepairUpdateModuleData — support populated SelfAudio imports.**
  - Reborn: EA BinaryAssetBuilder emitted two distinct AudioEvent references at +0x20/+0x24. Those positions and metadata tag 63D7B468 agree with the EP1 sound selector and the original blank SovietRefinery record. Both source references are now verified against the real catalog and import slots.
  - Reborn: The repair regression tests include two populated imports and absent sounds, both validated in production and developer modes through GameObject package readback. Playback in the game was not tested.

- [x] **TransportAIUpdateModuleData — compile with the EP1 AI parent.**
  - Reborn: EA emitted BE9CD6FE with a single inherited row 08DBC00E. The EP1 reader and the stock AI parent prove the 76-byte record, FadeOnPortals at +0x49 and the optional chooser pointer at +0x44.
  - Reborn: The named transport-ai GameObject package test passed in production and developer modes with a live target chooser, distinct locomotor and spawn radius. Source/native and metadata corruption are rejected.

- [x] **WanderAIUpdateModuleData — compile the EP1 AI parent and its Wander fields.**
  - Reborn: EA emitted D813AF2A with the inherited AI row and the Wander tail. EP1 reads the 60-byte EntryCondition mask at +0x4c, unsigned WanderDistance at +0x88 and the flags at +0x8c/+0x8d in a 0x90-byte header.
  - Reborn: The named wander-ai GameObject package test passed in production and developer modes with a populated mask, chooser, explicit distance and distinct flags. Source/native and metadata corruption are rejected.

- [x] **EMPUpdateModuleData — compile optional EP1 RGB color records.**
  - Reborn: The EA fixture and EP1 reader agree on concrete D3302D7E, 0x28-byte header, optional color pointers +0x20/+0x24 and 028426A3 rows for separate three-float records.
  - Reborn: The named emp-update GameObject package test passed in production and developer modes with two colors, one color and absent colors. It proves the relocation slots and rejects corrupt component values.

- [x] **WeaponSetUpdateModuleData — compile and verify EP1 contained weapon slots.**
  - Reborn: EA emitted a BA2D72E2 list of two 0x1c-byte slots. Each direct item carries parent row CE5853D7 and a zero native TypeId. The reader consumes count and pointer at +0x24/+0x28.
  - Reborn: The generic EP1 dispatch and complete GameObject test cover a mixed hardpoint/contained graph, authored IDs, a nested strong weapon import and native corruption. Package and metadata checks passed in both build modes.

- [x] **WeaponScatterEffectUpdate — qualify signed ScatterAmount boundaries.**
  - Reborn: The named EA fixture and EP1 package test retain signed words FFFFFFFF, 000000FF and 00000100 for -1, 255 and 256. EP1 runtime 0081CFDA reads only the low byte, so those values act as 255, 255 and zero at that consumer.
  - Reborn: Retained the signed schema and stock serializer behavior. Normal and developer runs verified the same words without imposing an unsigned-byte authoring restriction.

- [x] **GiveOrRestoreUpgradeSpecialPowerModuleData — compile the EP1 command and upgrade reference.**
  - Reborn: EA emits class 0453E648 with CommandButton tag 1A2933AA and UpgradeToGive tag 4ABA1F29. EP1 loader 00491490 maps them to +0xfc and +0x104 in the 0x108-byte allocation. The EP1 record ends after those two fields.
  - Reborn: The complete GameObject package regression passed in normal and developer modes with authored command text and a real upgrade import as well as omitted defaults. Corrupt command data was rejected.

- [x] **ActivateModuleSpecialAbilityUpdateModuleData — compile the EP1 local activation list.**
  - Reborn: EA emitted class CD33BCEE and list tag ADA54D29 with two distinct local Poid values. The retail reader uses count and pointer +0xfc/+0x100 and 12-byte items (ModuleId, TriggerType, TriggerAtTargetPosition). The supported class reuses the independently qualified SpecialAbilityUpdate base.
  - Reborn: The normal and developer GameObject package tests pass with forward and backward module links, mixed triggers, an empty list and corruption controls. An explicitly missing local target is rejected before compilation.

- [x] **AttributeModifierNavalModuleData — compile the EP1 naval attribute modifier.**
  - Reborn: EA emitted class A34CED5C with a CreateModuleData parent and reference tag 09DDCFF3. The retail create callback reads the strong modifier at +0x08 in the 12-byte record.
  - Reborn: Normal and developer GameObject package tests both verify the exact named modifier import, an omitted default and corrupt native input.

- [x] **InactiveBodyModuleData — compile the named EP1 Body child.**
  - Reborn: EA emitted class 29234E6E and one inherited BodyModuleData row (F49198C2). EP1 allocator 004BB5D9 verifies the eight-byte record.
  - Reborn: The named Body route passes the normal and developer package tests. They verify the root relocation, class identity and the local ID corruption control.

- [x] **CreateAndEnterObjectSpecialPowerModuleData — compile the EP1 OCL extension.**
  - Reborn: EA emits the named derived class and FXOffset field after OCLSpecialPower. The EP1 variant uses the independently validated 524-byte OCL base and a pointer at +0x20c.
  - Reborn: Production and developer GameObject packages verify authored offsets, ordered upgrade OCL imports, optional vector and native corruption.

- [x] **ObjectStatusSpecialAbilityUpdateModuleData — compile the EP1 status mask pair.**
  - Reborn: The original EA serializer emits class 079B6EAD with separate mask rows. The retail destinations +0xfc/+0x11c anchor two 32-byte inline masks over SpecialAbilityUpdate.
  - Reborn: Normal and developer GameObject package tests verify distinct authored flags, omitted defaults and native mask corruption.

- [x] **ShieldBodyModuleData — compile the EP1 ActiveBody extension and optional shield armor.**
  - Reborn: The EA fixture confirms the four FX fields, shield amount, armor reference, recharge time and active model condition. The EP1 reader and allocator prove a 0x6c-byte header with the tail at +0x4c through +0x68. The optional armor import is reached through a relocation from +0x60.
  - Reborn: Normal and developer GameObject package checks pass for populated shield data (including real FX and armor references plus an inherited DamageRangeModifier) and omitted shield values. Native corruption is rejected.

- [x] **SpecialPowerUpdateModuleData — emit the EP1 mask, pause flag and sound/EVA data.**
  - Reborn: The named EP1 GameObject route emits a 24-byte record. DisabledTypesToIgnore defaults to HELD at +0x0c. The optional InitiateSound pointer and StartsPaused byte are at +0x10 and +0x14.
  - Reborn: Normal and developer package tests check the default and explicit masks, kind and order of the sound/EVA imports, relocations and a corrupt native mask. The resulting BIN and BIG files match byte for byte.

- [x] **DamageFieldUpdateModuleData — compile the verified EP1 firing base and object filter.**
  - Reborn: The named GameObject route uses the 32-byte EP1 FireWeaponUpdate base. Radius, RequiredUpgrade and optional ObjectFilter follow at +0x20, +0x24 and +0x28.
  - Reborn: Normal and developer package tests exercise a real weapon nugget with offset and OneShot, status masks, populated filter, exact upgrade import, empty values and corruption rejection. BIN and BIG outputs match byte for byte.

- [x] **HordeAIUpdateModuleData — route the concrete class through the EP1 AI header.**
  - Reborn: The official named AI class keeps wire 55D77703 and a fieldless 0x4c-byte extent over the verified EP1 parent. The EA fixture independently confirms the inherited type, state-machine coordinate and FadeOnPortals byte.
  - Reborn: Normal and developer package tests exercise a populated inherited chooser with its real TargetingCompareList import, FREEFALL locomotor selector and state-machine ordinal 0x0d. The native corruption test is rejected and the BIN and BIG outputs match.
  - Reborn: The 653-entry linked retail BIN sweep had no aligned concrete class word. The named EA output supplies the concrete witness and the shared parent is independently verified against stock assets.

- [x] **SupplyTruckAIUpdateModuleData — use the EP1 AI base and verified truck tail.**
  - Reborn: The named AI route retains the 0x4c-byte EP1 base and emits the complete 0x74-byte truck. MaxBoxes is at +0x4c and the docking and harvesting flags are at +0x6f/+0x70.
  - Reborn: Normal and developer package tests verify distinct times and flag values, default announcement distance, chooser relocation and exact inherited import. A changed docking flag is rejected and the BIN and BIG outputs match.
  - Reborn: The 653-entry linked retail BIN sweep had no aligned concrete class word. The named EA output supplies the concrete witness and the shared parent is independently verified against stock assets.

- [x] **EP1 AI StateMachine selector — reject the generic OreRefinery selector with no runtime implementation.**
  - Reborn: Stock 1.1 generic AI dispatch resolves ordinal 0x0b to a zero return. The caller immediately dereferences the returned pointer. The generic GameObject AI route now reports the unsupported selector before allocating the module.
  - Reborn: The real inline GameObject dispatch test verifies the exact diagnostic for the unsupported selector. The valid TransportHelicopterAIStateMachine still compiles to ordinal 0x0d. Isolated native-layout tests continue to cover the enum values independently.

- [x] **EP1 ProjectileUpdate BezierSplineProjectile — compile the verified EP1 Bezier movement and path list.**
  - Reborn: EA 1.0.3344 emits B38F4984 and two ordered path imports even when given the EP1 leaf schema, but still omits the new adjustment and writes the RA3 0x18-byte form.
  - Reborn: EP1 reader 0045d160 binds the additional metadata row 90F269E4/645864F3 to +0x10. It passes +0x14 to list reader 0043fb10, which resolves a four-byte reference per item through the 2CCBA11C list tag. The source writer emits the 0x1c-byte EP1 form with count/items at +0x14/+0x18.
  - Reborn: Both package modes pass default gravity/adjustment, TRACK_TARGET, repeated occurrence slots and corrupted-class tests.
  - Reborn: The normal and developer BIN and BIG outputs match byte for byte.
  - Reborn: A separate mixed-stream build with two distinct local paths kept RebornRightPath before RebornLeftPath in the manifest and wrote both imports at the exact native row offsets. Its normal and developer BIN/BIG outputs also match.

- [x] **SphereModuleUpdateModuleData — compile the direct named EP1 sphere update.**
  - Reborn: Retail polymorphic reader 004b2a6c matches the direct 9D74F07A class and dispatches through the same sphere table as the inherited retail shield records. The compiler selects the existing x86 0xb0-byte sphere model through the named GameObject choice.
  - Reborn: Both package modes verify populated bone and vector relocations, both filters, duration and booleans with native fault rejection.
  - Reborn: The normal and developer BIN and BIG outputs match byte for byte.

- [x] **StealUnitUpdateModuleData — use the retail EP1 attachment ABI.**
  - Reborn: The named EA concrete class supplies 21068FF6 and its E9FD14C9 inheritance row. Retail EP1 dispatch 004b49a2 invokes 00493bc0, which delegates the complete inherited record to the EP1 attachment reader.
  - Reborn: Both modes verify a populated EP1 bone, filter and modifier import. The 0x170-byte model now reuses Ep1AttachUpdateModuleData, including its +0x15c Bone string.
  - Reborn: The normal and developer BIN and BIG outputs match byte for byte.

- [x] **BoobyTrapUpdateModuleData — write the EP1 attachment base and complete Booby Trap tail.**
  - Reborn: The EA header and retail type reader 00493c20 agree on the concrete E502295E wrapper and five owned rows. The retail EP1 reader validates both masks, weapon import, second filter and ally flag at +0x170/+0x190/+0x1b0/+0x1b4/+0x1b8.
  - Reborn: Both package modes verify inheritance and both filters, bone relocation, modifier and weapon imports, plus native corruption refusal.
  - Reborn: The normal and developer BIN and BIG outputs match byte for byte.

- [x] **EncloseBehaviorModuleData layout index — regenerate from x86 compiler field sizes.**
  - Reborn: The current-layout-index command emits x86-measured member and record sizes and offsets as JSON. It uses actual storage for two-word relocated strings, inline ObjectFilter fields, fixed-size flags and the rest of the Win32 model.
  - Reborn: The layout self-test verifies the serialized EncloseBehavior, SpecialPowerTemplate and its fixed flag buffer, WeaponTemplate, Shape and ProjectedBuildabilityInfo against the reviewed x86 coordinates. The old externally generated layout index is superseded for these types by the measured exporter.

- [x] **FXParticleSysBoneNugget layout index — export the measured two-word Bone and inline Offset.**
  - Reborn: X86 export and layout self-test verify the 0x54-byte FXParticleSysBoneNugget and 0x38-byte FXListAtBonePosFXNugget. A populated mixed stream verified Bone relocation, particle/FX imports, a nonzero vector and the update flag.
  - Reborn: Retail loader 004c7daa allocates 0x54 bytes and calls 0046d480. In the Offset branch, 0046d50a recognizes vector tag 29368077 and 0046d518/51e/524 copy XYZ into +0x44/+0x48/+0x4c. This qualifies the asset layout independently of whether a later FX consumer uses the vector.

- [x] **HordeMemberCollideModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The attempted inherited xsi:type route is rejected during source admission. Each of the five aligned retail matches belongs to a texture, as shown by the asset-range review. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The official RA3 and EP1 derived XSDs match. EA BinaryAssetBuilder 1.0.3344 rejected the otherwise schema-derived Collide xsi:type route before emission, reporting that the xsi:type attribute lacks a schema type. The original serializer supplied no independent record for this route.
  - Reborn: The complete retail scan found five AA02AAFB matches. Mapping the offsets through static and WorldBuilder manifests identified all five as Texture payload words rather than GameObject module records. The effective source route remains open.

- [x] **ReflectDamageModuleData, EvacuateDamageModuleData, HordeTransportContainDamageModuleData and CallHelpOnDamageModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for these four concrete types. The attempted inherited xsi:type route is rejected during source admission. The only aligned retail match belongs to a texture, as shown by the asset-range review. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: RA3 and EP1 module XSDs match. An EA authored probe through Damage xsi:type was rejected by the original compiler before emission, with the same xsi:type schema-type diagnostic as Collide. A supported route and actual module witness remain open.
  - Reborn: The single ReflectDamage class-word match belongs to WorldBuilder Texture:YP_Tree01. The other three names produced no aligned class-word match across the 653 linked BIN entries. No serialized module witness was identified.
  - EvacuateDamage factory 006fda70, constructor 00759e50 and callback 0078e500 establish a second runtime class. Runtime reads place the weak weapon reference, damage type, panic threshold and frame window at +0x08/+0x0c/+0x10/+0x14.

- [x] **DozerAIUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The official schema sources match. The original EA compiler refused the named base AIUpdate xsi:type route before it could emit the populated Dozer tail. No EP1 source/native comparison was possible for that route.
  - Reborn: The full retail BIG sweep produced no aligned 8D093323 word in a linked BIN. An independently authored native witness remains necessary.
  - Retail constructor `007fb5d0` delegates to the AI constructor `007ec990`; serializer `007d2ec0` delegates to `007c1ab0`. These confirm runtime inheritance. Ghidra verification now places RepairHealthPercentPerSecond, BoredTime and BoredRange at runtime module-data +0x4c/+0x50/+0x54 (readers 0070e900/0070e910/00725c00). The measured SageBinaryData.dll x86 Release build (SHA-256 e49b87dbada8a79cef688d73bd1f7af80da0a500af73fadd3a6c3f6851847a7b) puts them at +0x5c/+0x60/+0x64 under its legacy AI base. Its separately qualified EP1 AI base is 0x4c bytes. The retail global AIDozerBoredRadiusModifier at AIData +0x54 agrees with the EP1 AIData build. Reopen the concrete Dozer authoring route when a serialized asset and binding are found. Retail nested allocator 004b2080 and the standalone dispatch both allocate 0x58 bytes. Reader 004b1840 delegates the inherited 08dbc00e type to 004b0c60 and writes the three float rows at the same offsets as the getters. Registry descriptor 00d03704 connects type 8d093323 to the runtime Dozer factory 006fccf0. A usable authored route and an independently emitted native record, including relocation and import metadata, remain open.

- [x] **RadiateFearUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The RA3 and EP1 leaf XSDs match. Neither GameObject schema declares a direct RadiateFearUpdate element. The original compiler probes for other xsi:type-based derived leaves failed before emission, so schema type presence alone cannot establish a usable route here.
  - Reborn: No aligned B145A627 class word was found across the retail linked BIN sweep.
  - Retail factory `006fcc10`, constructor `00748fb0`, update `00794820` and serializer `0072da60` establish a concrete runtime class. Runtime reads confirm radius, interval and victim filter at `+0x24/+0x28/+0x2c` and four boolean bytes at `+0x30..+0x33`.

- [x] **ToggleMountedSpecialAbilityUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The official RA3 and EP1 concrete leaf schemas match. Neither GameObject choice declares a direct ToggleMountedSpecialAbilityUpdate element. The EA xsi:type pipeline probes failed before emitting concrete derived base choices.
  - Retail `ra3ep1_1.1.game` evidence: factory `006fc790`, constructor `007a5db0`, custom xfer `007d2750`, main transition `007fa9b0`, opacity update `007a5e60`, custom update `007be520`, and cleanup `007be4c0`.
  - Retail derived layout after the `0xfc`-byte `SpecialAbilityUpdateModuleData` base:
  - Runtime size is `0xc4`, with a six-slot mounted interface at `+0xbc` and saved transition byte at `+0xc0`.

- [x] **ToggleHiddenSpecialAbilityUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The official RA3 and EP1 concrete leaf schemas match, but neither GameObject choice declares a direct ToggleHiddenSpecialAbilityUpdate element.
  - Retail `ra3ep1_1.1.game` evidence: factory `006fc7b0`, constructor `007a5d10`, custom xfer `007d2710`, toggle execution `007fa970`, timed update `007be3d0`, and extended visibility slots beginning at `00774850/007748c0`.
  - Retail derived layout after the `0xfc`-byte `SpecialAbilityUpdateModuleData` base:
  - Runtime class size is `0xc0`, with saved visibility state at `+0xbc`; the primary vtable extends to 54 slots.

- [x] **ToggleDeploySpecialAbilityUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The official RA3 and EP1 concrete leaf schemas match, but neither GameObject choice declares a direct ToggleDeploySpecialAbilityUpdate element.
  - Retail `ra3ep1_1.1.game` evidence: factory `006fc7d0`, constructor `007a5c80`, toggle execution `007fa930`, deploy/undeploy primary slots 45/46 at `0095b990` and `0075b4a0`, and update status `00744730`.
  - Retail derived layout after the `0xfc`-byte `SpecialAbilityUpdateModuleData` base:

- [x] **FlingPassengerSpecialAbilityUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The complete sweep of 653 linked Uprising BIN entries found zero aligned B5B4595D words with 30 hits for the StraightLine control. Full RA3 and EP1 GameObject type searches found no alternate XML name for this type. Public source authoring and an independent native serialization witness remain open.
  - Reborn: The leaf XSDs match between official RA3 and EP1. Neither stock GameObject schema exposes this type through a direct named element.
  - Retail evidence: factory `006fc8d0`, constructor `007a4d60`, serializer `007d20c0`, and passenger-release action `007f7830`; runtime size is the base-only `0xbc`.

- [x] **NotifyTargetsOfImminentProbableCrushingUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The complete sweep of 653 linked Uprising BIN entries found zero aligned C7EDB319 words with 30 hits for the StraightLine control. Full RA3 and EP1 GameObject type searches found no alternate XML name for this type. Public source authoring and an independent native serialization witness remain open.
  - Reborn: The leaf XSDs match between official RA3 and EP1. Neither stock GameObject schema exposes this type through a direct named element.
  - Retail evidence: factory `006fc930`, constructor `0072c590`, update `007d6750`, scan helper `007d62f0`, and runtime size `0x24`.

- [x] **HordeNotifyTargetsOfImminentProbableCrushingUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: The complete sweep of 653 linked Uprising BIN entries found zero aligned 98B3BC44 words with 30 hits for the StraightLine control. Full RA3 and EP1 GameObject type searches found no alternate XML name for this type. Public source authoring and an independent native serialization witness remain open.
  - Reborn: The leaf XSDs match between official RA3 and EP1. Neither stock GameObject schema exposes this type through a direct named element.
  - Retail factory `006fc950` allocates `0x24` bytes. Constructor `0072acb0` installs an update table whose slot 0 returns the sleep sentinel at `007e2ed0`.

- [x] **ProneUpdate — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: No aligned D0FEA437 word was found in 653 linked original Uprising BIN entries. Official RA3 and EP1 GameObject schemas have no alternate name using this concrete type. Runtime class evidence and a usable compiler authoring route remain separate. A serialized module witness is still required.
  - Retail factory `006fcd90` constructs a `0x28`-byte runtime object at `0072d870`. Update `00794800` and transfer `0072d8f0` use the countdown at object `+0x24`.

- [x] **HijackerUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: No aligned AA02FF52 word was found in 653 linked original Uprising BIN entries. Official RA3 and EP1 GameObject schemas have no alternate name using this concrete type. Runtime class evidence and a usable compiler authoring route remain separate. A serialized module witness is still required.
  - Retail factory `006fcdd0` allocates `0x38` bytes. The ejection path at `00793990` passes module-data `+0x10` into the parachute template lookup.

- [x] **TemporarilyDefectUpdate — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Both official GameObject schemas lack a named element for this type. A sweep of 653 linked retail BIN entries found no aligned 4D76910C word. The generic branch identifies a runtime data type, while the public XML route and reference record remain open.
  - Retail factory `006fd5d0` constructs the module. Start helper `007f13a0` adds module-data `+0x08` to the current frame when the caller supplies no deadline, matching `DefectionFrameCount` in EA's Uprising schema.

- [x] **EvacuateGarrisonSpecialPowerModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Neither official GameObject schema names this concrete type and the sweep found no aligned DB0BAC4C word in 653 linked retail BIN entries. An independent source/serialization witness is still needed.
  - Retail factory `006fd6d0` constructs a `0xbc`-byte runtime object. Transfer `007d20c0` delegates to the base, and callback `007e1590` resolves inherited target ID `+0x4c` before submitting order kind `0x3d`.

- [x] **PillageModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Both official GameObject schemas lack a named route and no aligned 6CE208F7 word occurred in 653 linked retail BIN entries. The engine reader alone does not establish an independently serialized XML route.
  - Retail factory `006fd730` creates a `0x1c`-byte runtime object. The damage callback `0071ab80` reads the amount at module-data `+0x08`, threshold at `+0x0c` and filter at `+0x10`. It uses transaction category `0x1c` (PILLAGE).

- [x] **PreorderCreateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Both official GameObject schemas lack a named element for this create type. The 653 linked retail BIN entries had no aligned 2A36DC1F word (StraightLine control 30). An authored or serialized witness remains open.
  - Retail factory `006fd8d0` allocates the `0x18`-byte runtime object. The create callback updates the PREORDER model condition. Transfer delegates to the inherited creation-state path.

- [x] **SpecialPowerCreateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Neither official GameObject schema exposes a named route. The same sweep found zero aligned 6A8C7338 words. Runtime registration alone supplies no authoring contract.
  - Retail factory `006fd950` allocates the module. Build-complete callback `0070cf30` notifies each attached special-power interface, consistent with EA's Zero Hour implementation.

- [x] **WeaponModeSpecialPowerUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Neither official GameObject schema exposes the named element. A sweep of 653 linked retail BIN entries found zero aligned 3041E295 words, with 30 StraightLine control hits.
  - EA's Uprising type schema declares Duration, AttributeModifier and LockWeaponSlot. Retail registers type `0x3041e295`. The inspected GameObject schema has no matching element and the compiler has no concrete model or dispatch.
  - Retail activation `0075fab0` reads Duration at `+0x18` and AttributeModifier at `+0x1c`. Expiry removes the modifier. The LockWeaponSlot access remains unverified.

- [x] **DeflectSpecialPowerModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The schema-valid inherited xsi:type now fails at the authored attribute with an explicit concrete-writer diagnostic. The former path could admit the declaration and write its base class. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Neither official GameObject schema exposes a named element. The 653-entry retail sweep found zero aligned 7FA7DEFC words.
  - EA's Uprising type schema declares a fieldless SpecialPowerUpdateModuleData extension. Retail registers type `0x7fa7defc` and allocates its runtime object through `006fdf70`. The GameObject schema and compiler have no matching route.

- [x] **DamageFilteredCreateObjectDieModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: Neither official GameObject schema exposes a named element. The 653-entry retail sweep found zero aligned 76AB5E78 words.

- [x] **TransportHelicopterAIUpdateModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: The official RA3 and Uprising GameObject choices expose no direct XML element for this concrete type. The attempted inherited xsi:type route is rejected during source admission. The 653-stream retail sweep found no aligned occurrence of the concrete class. Coverage is classified as unavailable for Uprising XML authoring. Reopen if an independently serialized concrete record and a usable XML binding are identified.
  - Reborn: This is the unresolved standalone type previously tracked under Supply Truck and the state-machine selector. The schema has no named GameObject route and the inspected 1.1 executable has no matching standalone class identity. The separate TransportHelicopterAIStateMachine selector is valid on a generic AIUpdate.


- [x] **SupplyWarehouseCripplingBehaviorModuleData — classify the unavailable EP1 authoring route.**
  - Reborn: Retail registers `0x235e54ff` and reads a `0x14`-byte record. Native reader `00431da0` initializes three zero defaults and reads `SelfHealSupression` at `+0x08`, `SelfHealDelay` at `+0x0c`, and `SelfHealAmount` at `+0x10`. Linked allocator `00446f00` calls that reader.
  - Reborn: The deployed EP1 frontend accepts the baseline fixture and rejects the named element and the sibling `xsi:type` probe. None of the 292 effective behavior declarations has a compatible base type. A direct guard check also rejects a forced node before the generic writer can emit a base-only record. No new schema binding or writer was enabled.
  - Reborn: The 653-entry linked retail BIN sweep found no aligned `235e54ff` occurrence, with 30 `StraightLine` control hits. Reopen only if an independently serialized concrete record and a usable source binding are found. Receipts and scripts are in RA3 Uprising Reborn `Reconstruction/WarehouseCrippleAuthoringAudit`.

- [ ] **HordeContainModuleData.ForcedLocomotorSet — audit the EP1 enum writer.**
  - Reborn: Both EA and Mod Builder RA3EP1 schemas expose the named HordeContain element and admit ATTACKING, MOVING_TO_TRANSPORT, EXITING_PRODUCTION_STRUCTURE, and SPECIALABILITY_ACTIVE in ForcedLocomotorSet. The EP1 root enum assigns 12, 13, 17, and 18. The generic LocomotorSetType instead carries COMBO2 and COMBO3 at 12 and 13 and has none of the four EP1 names.
  - Reborn: Marshaler.Modules.HordeContain.cs passes ForcedLocomotorSet to the generic enum writer using the legacy field type. That writer silently leaves the destination unchanged when Enum.TryParse fails. This is a confirmed source-path mismatch, not yet a published-package result. Qualify an inherited or minimally named HordeContain in the real RA3EP1 pipeline, verify all four packed dwords, and keep a common-value control such as WALL_SCALING (14). If a separate native route supersedes this writer, verify that route before changing shared game types.

- [x] **WeaponTemplate.RadiusDamageAffects — verified the omitted-attribute default in the EP1 compiler.**
  - Reborn: Retail WeaponTemplate initialization passes the literal `ENEMIES` at `00bedd20` to the native flag reader at call site `0049bad3`. Read-only replay produces `0x00000004`, matching both EA and Mod Builder EP1 XSD defaults. All ten WeaponAffectsType ordinals also match the Mod Builder C# enum.
  - Reborn: `source/BinaryAssetBuilder.XmlCompiler/Marshaler.WeaponTemplate.cs` supplies `ALLIES ENEMIES NEUTRALS` as the fallback to `source/BinaryAssetBuilder.Utility/Node.cs` `GetAttributeValue`. That fallback maps to `0x0000000e` if the navigator has no attribute; the production pipeline may materialize the XSD default first. Release x86 replay of the actual WeaponTemplateCompiler.Compile entry returned 0x00000004 for omission and explicit ENEMIES, with byte-identical native instance buffers. Explicit ALLIES ENEMIES NEUTRALS and the unqualified raw writer with omission returned 0x0000000e. The production EP1 writer materializes the schema default before the raw writer; no writer change is needed for the tested path. No full manifest package or live-game test was performed. Evidence is in RA3 Uprising Reborn Reconstruction/WeaponTargetFlagReaders.

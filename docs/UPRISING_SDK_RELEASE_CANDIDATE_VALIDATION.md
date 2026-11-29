# Uprising Mod Builder — Release Candidate and Audio Comparison

November 29, 2026 · Follow-up to [Licensing and Technical Validation](UPRISING_SDK_LICENSING_AND_TECHNICAL_VALIDATION.md)

## Distribution boundary

`scripts/New-Ra3Ep1CompilerOnlyCandidate.ps1` produces a private, compiler-only ZIP from an explicit file list. It verifies the copied files and independently reads the ZIP back against per-file SHA-256 hashes. This candidate excludes `audio.dll`, EA Studio and the reference compiler, official XML and schemas, retail catalogs and game assets, installed-game content, and `sndconvert.exe`. It includes the project license, the supplied .NET notices, the DirectXTex license, and the optional conversion script. The full local SDK is not changed. Both public redistribution review and exact .NET apphost notice coverage remain unapproved.

The ZIP is narrower than the source repository. Git still tracks legacy copies of `audio.dll`, EA reference SDK tools, EA materials, and mod assets. Those files require a separate rights review before distributing the full source checkout or a package derived from it. Their omission from this ZIP does not change their status in Git history.

The tested ZIP contained 18 files. Its archive SHA-256 was `0d9eee241b8cf15e18a3e8945ced6ece58a3cb68b79c73a29b41f13bf372492b`.

## Optional external encoder

`scripts/Convert-Ra3Ep1ExternalAudio.ps1` takes a separately supplied `sndconvert.exe` and produces the EP1 compiler's existing `.easnd` input. It checks the EALayer3 v2 PCM header and RAM/stream selection. Streaming output puts the eight-byte SNR header before the unchanged SNS bytes. The ordinary compiler independently validates the framing when it receives the result. No third-party source or binary is imported into the compiler or bundled by this path.

```powershell
# Reborn: convert an owned PCM WAV to external audio input for the EP1 compiler.
& ./scripts/Convert-Ra3Ep1ExternalAudio.ps1 -EncoderPath 'D:/Tools/sndconvert.exe' -InputWav 'D:/Audio/Example.wav' -OutputEaSnd 'D:/MyMod/Audio/Example.easnd' -PlayLocation stream -Quality 75
```

Use the resulting file through the normal `AUDIO:` lookup in an `AudioFile` declaration. Direct WAV authoring still requires the native library in a local toolchain. A negative test confirmed that the private candidate fails a direct WAV build when that library is absent and does not emit a BIG. The candidate successfully compiles ready-made `.easnd` files without the DLL.

## Offline comparison results

The comparison used the local native encoder and [sagetools commit 49373be](https://github.com/jonwil/sagetools/tree/49373be5e922e8d7ae0b2caa2c74fa6c64d6cf4c), built from source as Win32 Release. The checked source uses `-ealayer3pcm_int`. Tests used synthetic 8-second PCM16 WAVs at 44,100 Hz, with quality set to 75.

| Input | SNR bytes | SNS bytes | SNR/SNS byte match | Decoded PCM match |
| --- | ---: | ---: | --- | --- |
| Mono, RAM | 25,047 | — | Exact | Exact |
| Mono, streaming | 8 | 26,176 | Exact | Exact |
| Stereo, RAM | 50,334 | — | Exact | Exact |
| Stereo, streaming | 8 | 51,968 | Exact | Exact |

Both sets of encoded files decoded to 352,800 frames with the same `sndconvert` decoder. The wrapper produced the same `.easnd` bytes as manual assembly. The current native and external audio inputs compiled to byte-identical, 21-entry BIGs. Readback independently verified each unchanged RAM payload and SNS payload under all three mod stream variants. Package SHA-256 was `ab3c04596cc6986aec2b6d9fd7e1e53eca601e44529ea6d50c95d4a84881bba3`.

These are exact results for the tested inputs. They do not imply equivalence for every sample rate, quality setting, or source format, and they do not establish the license or internal provenance of the legacy DLL.

## In-game playback checklist

The isolated `RbnAudioTest_1.00` mod uses only synthesized test audio and overrides a small set of audio declarations. The ordinary Reborn mod, game installation, and existing profiles were not edited.

1. Select the test mod and start a Soviet skirmish.
2. Select an idle Conscript to hear the RAM variant. Let the eight-second clip finish.
3. Give the Conscript a move order to hear the streaming variant. Let the clip finish.
4. Move the camera near a completed Soviet Reactor for at least 20 seconds. Listen for repeated playback, extra pauses, and crackle.

**Status:** Startup passed with the short SKUDef name on November 29, 2026. The user did not hear the reference test pulse in 1.00. Playback is not validated. Unmodded Steam Uprising 1.1 reached the main menu with Engine Fixes disabled. The original `RebornCodecAudioTest_1.00` failed during startup with `0xC000000D` in `MSVCR80.dll`, as did the production repackage, the AudioFile-only control, and the stock-sound control.

The [EP1 config identity limit](RA3EP11_CONFIG_IDENTITY_LIMIT.md) documents a 16-byte destination including the NUL terminator. The engine takes the SKUDef basename before its first underscore. The original identity was 20 ASCII bytes. The replacement is 12. The existing name-policy check rejected the original basename and accepted the replacement. Only the test package name and its config reference changed. The 21-entry BIG retained its original SHA-256, and the user confirmed that the renamed package reached the main menu with Engine Fixes disabled. This controlled result isolates the launch failure from the audio bytes and does not yet establish successful cue playback.

Apply that existing name-policy check when preparing future audio launch trials.

## 1.01 routing control

The isolated 1.01 package keeps both encoded audio payloads byte-for-byte. It binds two new player-voice events directly to the user-produced Conscript on select and move rather than relying on replacement of existing AudioEvent or Multisound identities. The Conscript costs 15 credits and takes one second to build in this test only. Its cost lets the tester distinguish failure to load the updated GameObject from failure to play the custom sounds. The Reactor loop is not in this control.

All three native manifest variants were independently checked for the Conscript-to-event-to-AudioFile chains and matching CDATA payload hashes. **Runtime result (November 29, 2026): passed for both tested cues.** In a fresh Soviet skirmish, the user saw a 15-credit Conscript, heard the test pulse when selecting it (RAM), and heard it again after a move order (streaming). The Steam process log corroborates that Uprising 1.1 received `RbnAudioTest_1.01.skudef`. The installed Streams BIG SHA-256 was `90cb256ea869fc9a763f9b49fcd162acdee2115aef350c997f6a59a8c26eeea8`.

These observations validate audible playback of the tested mono EALayer3 payloads through the direct voice bindings. The two encoders produced the same tested payload bytes, so the runtime test did not distinguish their encoders. It also did not establish stereo playback, default stock-event override precedence, or the Reactor ambient loop.

## BuildStudio external encoder

The active alpha now exposes **Audio Encoder...** in the footer. Browse once for a local `sndconvert.exe`. The choice is stored in the SDK folder and is not copied into exported mods or a release ZIP. The Build driver processes WAVs automatically and accepts ready-made `.easnd` independently of the encoder choice. For details and provenance see [AudioFile authoring](AUDIOFILE_AUTHORING.md).

The isolated `Test-Ra3Ep1ExternalAudio.ps1` run used the real BuildStudio driver without `audio.dll`. It verified final packaging for seven externally encoded stereo WAV declarations (PCM, XAS, EALayer3, RAM and streaming, plus resampling) mixed with ready-made audio, a pre-encoded-only build with no configured encoder, and readable failures for absent and stale WAV encoder configurations. The two failure controls preserved the previous successful BIG. The existing native AudioFile authoring suite also passed all 98 checks with no external encoder. These new checks certify the automated build flow, not new in-game stereo or ambient loop observations.

## Distribution with bundled sndconvert

The new compiler-only ZIP supersedes the earlier 18-file archive above. It contains the standalone Win32 encoder built from the supplied pinned source archive, all upstream encoder license texts, DirectXTex MIT notice, Microsoft runtime prerequisite links, and the license and third-party notice from the exact Microsoft.NETCore.App.Host.win-x86/8.0.23 apphost package. The package validates the apphost native code against that package and rejects unclassified managed dependencies.

In a relocated SDK without audio.dll or a saved encoder path, the sibling tools/audio/sndconvert.exe was found automatically. Explicit selection and bundled default produced byte-identical mod Streams BIGs. Ready-made EA SND audio built with no encoder, and missing or stale configurations preserved the previous output. The active alpha was updated with the same compiler and bundled encoder bytes. The compiler-only ZIP does not include the legacy native library, stock assets or any EA SDK executable, and was not uploaded.
Archive SHA-256: 8E307F275A9C6959F82C43358FD8250D2282F78A951C418080CDCC16C01F1BBF

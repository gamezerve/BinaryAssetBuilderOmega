# Uprising Mod Builder — Licensing and Technical Validation

November 29, 2026 · Status summary

**Bottom line:** The audio, texture, and animation pipelines have been validated within defined limits. That does not make the full alpha SDK ready for public distribution. The main unresolved issue is whether we have permission to redistribute `audio.dll`, the native library used to encode WAV input.

## Licensing and distribution

| Component | Verified status | Distribution implications |
| --- | --- | --- |
| BinaryAssetBuilder core | The Qibbi/Jana Mohn source is MIT-licensed. The project retains the original copyright and license text. | Keep the MIT notice. It does not automatically cover third-party files or EA assets in the repository. |
| DirectXTex / `texconv.exe` | Microsoft's texture tool is MIT-licensed. Its license text is shipped with the tool. | Keep the complete copyright and license notice in distributions. |
| Native `audio.dll` | The alpha's copy is byte-for-byte identical to the DLL added upstream on May 24, 2021. It is also tracked in Git. No separate license, source code, or permission to redistribute this DLL was identified. | Upstream inclusion does not establish redistribution rights. Leave the DLL out of public packages until its rights are verified, and review the Git-tracked copies separately. |
| Legacy EA SDK tools | Studio and the reference compiler binaries are governed by their own SDK license. The local EULA does not grant general redistribution permission for the tools. | Keep EA tool and game binaries out of the public package unless their terms permit inclusion. Use authorized local copies where required. |
| EA-published XML, XSD, and other modding resources | The contents of `CnC_Modding_Support` are released under GPLv3 with additional terms. This release does not cover the legacy SDK binaries. | Record the provenance and applicable terms of any schemas, resources, or derived files included in a release. |
| `sagetools` | Jonathan Wilson's toolset is GPL-3.0-licensed. The compiler distribution bundles it as a separate executable, with its matching source and notices. | Preserve the upstream terms and corresponding sources with the encoder. The legacy audio.dll and EA game data remain out of the compiler-only ZIP. |

The full local alpha, the limited overlay, and the Reborn mod package are distinct distribution targets. The existing overlay candidate asks users to provide the EA Studio files and official schemas instead of including them in its ZIP. Its public redistribution review is still marked incomplete. That overlay's file inventory does not describe the full alpha folder or a Git clone. The Reborn mod package also needs its own content review. EA's modding policy explicitly excludes music files from C&C games from mod packages.

Sources · [BinaryAssetBuilder MIT license](https://github.com/Qibbi/BinaryAssetBuilder/blob/master/LICENSE) · [Microsoft DirectXTex](https://github.com/microsoft/DirectXTex) · [EA modding resources license](https://github.com/electronicarts/CnC_Modding_Support/blob/main/LICENSE.md) · [EA modding policy](https://www.ea.com/games/command-and-conquer/news/modding-faq) · [sagetools license](https://github.com/jonwil/sagetools/blob/main/LICENSE)

Project records · `alpha/THIRD_PARTY_NOTICES.md` · `docs/RA3EP1_ALPHA_NOTICES.md` · `docs/RA3EP1_AUDIO_ENCODER_POC.md` · `Working RA3 Compiler for Reference/EULA for RA3 MOD SDK.rtf`

## Technical validation

| Area | Verified | Not yet established |
| --- | --- | --- |
| WAV-to-game audio | The normal build path encodes PCM (`NONE`), XAS, and EALayer3. The tested `EALAYER3` output uses codec tag 6, which identifies EALayer3 v2 PCM. Tests cover sample count, sample rate, channel count, SNR/SNS structure, CDATA, and asset references for RAM and streaming audio. The documented suite includes 98 checks. The 135-WAV SampleMod audio set also passed encoding and package readback. | Byte equality with EA's encoder, comparative sound quality against `sagetools`, and in-game loop and transition behavior. |
| Pre-encoded audio and textures | Supported `.easnd` and DDS payloads are validated and packaged without re-encoding. This path introduces no additional compression loss. | Newly encoded audio or textures are not claimed to match EA's tools byte for byte. |
| W3D animation | Timecoded and adaptive-delta channels are covered by independent readback tests and retail samples. | In-game visual verification for every animation and byte-for-byte reconstruction of all retail animations. |
| General asset compilation | Selected asset families are checked against retail BIN/RELO/IMP records and their references. Some samples match byte for byte. | This does not establish byte-for-byte equality of the full static stream or all external payloads with vanilla. |

Project records · `docs/AUDIOFILE_AUTHORING.md` · `docs/RA3EP1_DDS_TEXTURE.md` · `docs/W3D_AUTHORING_SUPPORT.md` · `docs/UPRISING_DECOMPILATION_REVIEW_CHECKLIST.md`

## Recommended next steps

1. **Separate local development from public distribution.** Inventory the exact files in the release candidate. Keep `audio.dll`, EA binaries, and game assets out of the package unless their redistribution rights are verified. Review Git-tracked copies as well.
2. **Evaluate an optional encoding backend.** Test `sagetools` independently if an alternative encoder is needed. Keep support for pre-encoded `.easnd` inputs. A license to use an encoder does not grant rights to distribute its input audio or music.
3. **Test audio in Uprising.** Encode the same PCM WAV with both backends at the same sample rate and channel layout. Compare RAM and streaming playback, leading and trailing delay or padding, loop boundaries, and audible differences. Record format compatibility, byte equality, and sound quality as separate results.

This document summarizes the available project and test evidence. It is not a grant of redistribution rights or a legal clearance opinion.

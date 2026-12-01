# Current release

- Status — Local package verified.
- Package — ScoutsMap 0.6.1
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — ScoutsMap-0.6.1.zip
- ZIP SHA-256 — 790685b106ec29f13ef59cf68fcb4f2c05bd891aac7c37b2a91f296c9f7d6438
- DLL SHA-256 — ea5e2b894e82d6daf1c066e75e78f23d8c463f087894cc94d2260d8b489dbbd5
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../ScoutsMap.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision c01b05ec136fe174c728b459b59880a2c7053721. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.

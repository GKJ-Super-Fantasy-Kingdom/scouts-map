# Current release

- Status — Public release verified in Super Fantasy Kingdom → Mods. [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ScoutsMap/)
- Package — `ScoutsMap 0.6.0`
- Game — Super Fantasy Kingdom `0.8.070`
- ZIP filename — `ScoutsMap-0.6.0.zip`
- ZIP SHA-256 — `2c42718c2c1423e8790ae919e0474e9b4c532c2618218989072f48cbc79ea508`
- DLL SHA-256 — `64e14a4aecb32983507d413ec67172ea0d399be43826c69d1f4c24ad03e1442b`
- Verified on — `2026-11-29`

## Build and package inputs

- C# project and checks. [ScoutsMap.csproj](../../ScoutsMap.csproj) · [tests](../../tests)
- Package manifest, icon, and recipe. [thunderstore/manifest.json](../../thunderstore/manifest.json) · [thunderstore/icon.png](../../thunderstore/icon.png) · [package.py](../../package.py)
- Packaged README source. [thunderstore/README.md](../../thunderstore/README.md)
- Approved screenshots. [docs/screenshots](../../docs/screenshots)
- Working source license. [LICENSE](../../LICENSE)

## Verification

- The [public 0.6.0 download](https://thunderstore.io/package/download/GKJ/ScoutsMap/0.6.0/) matches the verified release ZIP byte for byte. The public icon also matches its packaged bytes.
- The public Details uses the packaged player guide. The display settings table, both screenshots, and the Visitor Calendar and Production Bottlenecks links were checked on the live listing.
- [Source tag v0.6.0](https://github.com/GKJ-Super-Fantasy-Kingdom/scouts-map/tree/v0.6.0) identifies release commit `b98816f0fc92753a93402762762dd86fc91c3b95`.
- The release ZIP replaces only the packaged player guide in approved candidate `4a0217593ca0031e85b1f06bbcb8350d1b529d3de8eab565832a0240de4a915e`. The packaged DLL matches the DLL in the approved Test - Mods profile. The verifier checked the manifest, icon, guide, license, changelog, and DLL.
- The tested code and fixtures were built from the scoped changes in this release on top of `d09ec73d1ae33f192087b48e02fcd967d566a291`. The Release build, configuration round-trip, 1× and 1.5× layout fixtures, and native field checks passed offline before user sign-off.
- The included [Human hover](../screenshots/current/human-marker-1x.png) and [Undead locked marker](../screenshots/current/undead-marker-1p5x.png) captures show version 0.4.2 on game build 0.8.069. There are no exact-build 0.6.0 captures in this release.

## Previous public release

- Verified public version `0.4.2` in Super Fantasy Kingdom → Mods. [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ScoutsMap/)
- Source tag `v0.4.2` at `23b057c7fcc6e7719fd6b238c7c25530bc9a858c`. [GitHub tag](https://github.com/GKJ-Super-Fantasy-Kingdom/scouts-map/tree/v0.4.2)
- Exact public ZIP SHA-256 `77a96399aff416792a2069155266b3e08e4c771181970e2dc3f53ecfea9b73aa`.
- Packaged DLL SHA-256 `ce6d1c501a89022211939226c3315e979aefa54bcd8393720b19b237cd4adcb6`.
- An isolated source rebuild matched the public DLL after normalizing build metadata. The ZIP hash identifies the distributed archive.

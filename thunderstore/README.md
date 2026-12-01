# Scout’s Map

Find discovered destinations and events without losing your place on the map. Hover a marker to see the destination and any requirement. Click an available marker to center the camera.

## Features

- **Find routes and services.** See markers for roads, city expansion, water access, shops, the Black Market, the Trading Post, and other discovered services.
- **Follow objectives.** Find open quests, turn-ins, restorable sites, encounters, rewards, recruits, and monsters to provoke.
- **Find entity quests.** Follow a discovered unit achievement quest to read its hint or claim the result. A completed quest or fully upgraded unit building clears its badge.
- **Spot star rewards.** A star replaces the building icon for an eligible first-victory camp or a guaranteed direct star reward.
- **Read availability at a glance.** Dimmed markers show a lock. Hover for a known cost, setup timer, or other requirement. Available markers get a white edge when you hover or press.
- **See where to go.** A marker sits above its visible target when there’s room. Directional arrows point to destinations beyond the visible map or behind the HUD.

## How to Use

1. Hover a marker to read its name and any cost or requirement.
2. Left-click an available marker to center the camera, then use the game’s normal interaction at the destination.
3. Set each category under `[Markers]` in `BepInEx/config/gkj.scoutsmap.cfg` to `true`, `false`, or `While Details Held`. For example, `Restoration = While Details Held` shows restoration badges only while you hold Alt or your configured Details control. Apply the change in a BepInEx configuration UI or restart the game after editing the file by hand.

Gamepad players can see the markers while using the game’s usual controls. Marker selection uses the mouse.

New configurations enable `UnitCages` for entity achievement quests. `UnitBuildingUpgrades` uses the same three visibility modes for unit buildings after the first hire. Set `[MarkerAppearance] StarRewardIcons = false` to keep the regular art for star rewards. `RareFinds` is off by default.

### Marker Display

| Setting in `[MarkerDisplay]` | Default | What it does |
| --- | --- | --- |
| `OnScreenBadges` | `Always` | Show badges above visible destinations. Also accepts `While Details Held` and `Off`. |
| `EdgeArrows` | `Always` | Show arrows for destinations off-screen or behind the HUD. Also accepts `While Details Held` and `Off`. |
| `HideUnavailable` | `false` | Keep dimmed badges and their requirements visible. Set to `true` to hide them. |
| `EdgeArrowLimit` | `0` | Use all available space, or cap arrows at 4, 8, 12, or 16. A cap favors available destinations, then closer ones. |
| `BadgeSizePercent` | `100` | Resize markers and their click areas from 80% to 125% in 5% steps. |

The category and display settings both apply. The game can still show its own arrows where a replacement is hidden.

Find each entity’s category and configuration key in the [Human marker CSV](https://github.com/GKJ-Super-Fantasy-Kingdom/scouts-map/blob/main/docs/markers/human.csv) and [Undead marker CSV](https://github.com/GKJ-Super-Fantasy-Kingdom/scouts-map/blob/main/docs/markers/undead.csv).

## Screenshots

These captures show version 0.4.2 on game build 0.8.069.

**Human · 1× UI scale**

![Human map at 1× showing the white hover outline on an available marker.](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/scouts-map/22d276d347363d36d43849e21d833f6518a9eec9/docs/screenshots/current/human-marker-1x.png)

**Undead · 1.5× UI scale**

![Undead map at 1.5× showing a locked site marker and its requirement.](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/scouts-map/22d276d347363d36d43849e21d833f6518a9eec9/docs/screenshots/current/undead-marker-1p5x.png)

## Compatibility

Runs on Super Fantasy Kingdom **0.8.071**.

Scout’s Map targets Super Fantasy Kingdom 0.8.070 and includes Human and Undead marker catalogs. It uses the game’s discovery and availability rules and stores no save data.

Use [Visitor Calendar](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/VisitorCalendar/) for arrival dates and [Production Bottlenecks](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ProductionBottlenecks/) for blocked building production.

## Installation

Open Thunderstore Mod Manager or r2modman, select **Super Fantasy Kingdom**, and install **ScoutsMap** by **GKJ**. Install both required dependencies when prompted, [BepInExPack](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/BepInExPack/) and [HideManagerGameObject Config](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/HideManagerGameObject_Config/). Launch the selected profile in modded mode.

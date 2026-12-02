# Scout’s Map

Scout’s Map is a BepInEx navigation mod for Super Fantasy Kingdom. See the [player guide](thunderstore/README.md) for controls, marker settings, and installation.

**Version 0.6.3** keeps map badges and hover labels clear of the game’s signs and the optional Visitor Calendar shortcut. See the [release verification](docs/verification/current-release.md) for package status.

## Installation

Get the released mod from [Thunderstore](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ScoutsMap/).

Install **ScoutsMap** by **GKJ** in your Super Fantasy Kingdom profile and choose **Start modded**.

## Features

- Find discovered routes, shops, objectives, rewards, and recruits through contextual markers on the kingdom map.
- Follow availability indicators and use a marker to center the camera on its destination.

### Discovery and Availability

| Destination | Native signal |
| --- | --- |
| Road, city, and water expansion | Existing road arrow and remaining road parts. Uses the game’s day, glory, kingdom level, stars, and affordability checks. |
| Shops and Black Market | Registered building on an uncovered tile with a visible sprite. Uses the shop’s visible setup countdown and interactability. |
| Trading Post | The building’s native trade overlay and real trade buttons. The badge is locked when the player has fewer than five units of every resource accepted at that post. |
| Chests, hermits, world rewards, spells, traps, offers, drops, and recruits | The stock world marker announces the encounter. The target must remain active. Prices, spell slots, and roster restrictions follow the game’s current rules. |
| Monsters to provoke | A native provocation encounter on an uncovered tile. The badge checks the native work hours, pending provocation, boss and glory rush gates. |
| Hero encounters | The game’s marker or the revealed hero’s active position. Remaining kills distinguish a quest in progress from an unlock ready to claim. |
| Quest sites and boards | An uncovered, interactable site or a native marker. Open and turn-in badges follow the native objective and can be toggled independently. The last claimed stage clears a one-time site. The quest board can offer another objective after a claim. |
| Unit achievement quests | An uncovered, interactable unit with a native question mark or ready-to-claim indicator. The marker gives access to the native hint and clears when the achievement quest is confirmed. |
| Unit buildings | The badge clears when a living recruit reaches its final native upgrade. Temporary blocks such as an absent recruit can still show a lock. |
| Restoration | Native damage, remaining repairs, or an unrestored spot. Fixed-cost actions read the native price. Multi-option plots point to the building chooser. |
| Pirates and Wonders | Uses the native expedition, purchase, or reward state and checks any fixed price. |
| Witch bonfires, hospitals, and trades | A revealed, interactable site. Star, eligible unit, and resource checks determine whether to lock the badge. |
| Optional rare finds and coastal salvage | Stock pickup markers for rare finds and selected salvage. |

The mod uses stock arrows to discover transient encounters and tracks each encounter while the target remains eligible. On-screen markers sit centered above targets when there is space inside the HUD-safe frame. Off-screen destinations and targets behind the HUD use directional badges. When markers would overlap, the marker with placement priority is shown.

Routine resources, decorative objects, undiscovered content, and native villain portraits keep their stock UI.

- **Keep native signs readable.** Scout’s Map leaves room for the game’s question and exclamation marks and the optional Visitor Calendar shortcut.

## How to Use

1. Hover a marker to read its name and see any known cost or requirement.
2. Click an available marker to center the camera. Use the game’s normal controls to interact with the destination.

### Marker Catalogs

Download the [Human marker CSV](docs/markers/human.csv) or [Undead marker CSV](docs/markers/undead.csv). Each lists the scene object, native component, Scout’s Map category, configuration keys, and the condition that clears the badge. The catalogs use the installed 0.8.070 Human and Undead scenes and include common runtime encounters. Scene entries still depend on the game’s discovery, scenario and progression rules.

- **Unit buildings.** Griffin, Spearman and other recruit buildings disappear when their native upgrade path is exhausted. Set `[Markers] UnitBuildingUpgrades = false` to hide their badges after first recruitment. `Services` controls the family.
- **Quests.** Snake Lair and the keep’s Shield Quest clear after the last stage is claimed. The `OpenQuests` and `QuestTurnIns` keys control the corresponding states. Set `[Markers] UnitCages = true` to show entity achievement quests. New configurations enable it by default.
- **Star rewards.** `[MarkerAppearance] StarRewardIcons` defaults to on. It replaces the building or encounter icon with a star for a first-victory camp or a guaranteed direct star reward at the current quest stage. The badge still follows its original category switch.

The CSVs also identify native-only interactions, including scripted NPC dialogue steps and ordinary city construction plots.

### Marker Visibility

Each category under `[Markers]` accepts `true` for normal visibility, `false` to hide it, or `While Details Held` to show it only while you hold the game’s Details action. Use Alt with the default keyboard binding or your configured Details control on gamepad. You can also use these modes for `UnitBuildingUpgrades`.

```ini
[Markers]
Shops = true
Restoration = While Details Held
RareFinds = false
```

The mode controls Scout’s Map badges. Normal discovery, availability, and completion rules still apply.

Use `[MarkerDisplay]` in the same config file to control how the selected categories appear.

| Setting | Default | Choices |
| --- | --- | --- |
| `OnScreenBadges` | `Always` | `Always`, `While Details Held`, or `Off` for badges above visible targets |
| `EdgeArrows` | `Always` | The same modes for off-screen or HUD-obscured targets |
| `HideUnavailable` | `false` | Set to `true` to hide unavailable Scout’s Map markers |
| `EdgeArrowLimit` | `0` | No extra limit at `0`, or cap edge arrows at `4`, `8`, `12`, or `16` |
| `BadgeSizePercent` | `100` | Scale the badge and its click area to 80–125% in steps of 5% |

Visibility requires both the category and placement to be enabled. A cap prioritizes available targets, then proximity to the center of the view within each availability group. The game can still show its own arrows when a Scout’s Map setting hides a replacement.

## Compatibility

Scout’s Map works in Human and Undead on Super Fantasy Kingdom **0.8.071**. Marker availability follows the game’s discovery and progression, and the mod stores no save data. Badge selection uses the mouse. [Visitor Calendar](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/VisitorCalendar/) remains optional.

## Screenshots

These views show native question and exclamation marks beside Scout’s Map badges. Captured with Scout’s Map 0.6.2 on game build 0.8.071 at 1× UI scale.

![Human Kingdom map with Scout’s Map badges beside a native question mark.](docs/screenshots/0.6.2/human-question-mark-1x.png)

![Undead Kingdom map with a Scout’s Map badge above a native exclamation mark.](docs/screenshots/0.6.2/undead-exclamation-mark-1x.png)

## Development

Set the build inputs in the [contributor guide](CONTRIBUTING.md#build-and-test) before running the build or package commands.

### World Building Audit

The installed game’s Human and Undead scene data contains the following marker families.

| World buildings | Scout’s Map coverage |
| --- | --- |
| Black Market, old and current guilds, Cartographer, Blacksmith, Food and Siege Markets, the shops for spells, tailoring, targeting and kingdom items, and the World Portal | Shop markers with native availability or a visible setup countdown. |
| Trading Post, Coin Maker, Super Metal exchange, and Undead Alchemist | Trade markers with the native trade cost or accepted resources. |
| Quest sites, quest board, school and dungeons | Open objective or ready-to-turn-in marker. |
| Damaged church, repairable veins, resource and world building sites, starting resources, occupied camps, and ruined guest buildings or closed gates | Restoration markers until the repair or first improvement is completed. World unlocks follow the native prerequisite and cost. |
| Guest callers and Caravan gate, Witch, Hospital, Training Grounds, Wizard Tower, Trapper, Monster Hunter, Monster Bell, recruitment sites and Super Portal | Service or shop markers based on native interaction and known limits. |
| Experience shrine, Seer, random-item site, Pirates, Wonder, and the Doctor’s Hut cloud-color control | Marked while the relevant native action is available or has a known temporary block. |
| Ordinary city construction buttons, evolution plots, General’s item-placement grid, tutorial objects, and inactive legacy scripts | Native controls. These objects have different interaction paths or no active building action. |

### Build and Import Locally

Select the game build and BepInEx 5 profile using the [contributor guide](CONTRIBUTING.md#build-and-test).

```powershell
dotnet build ScoutsMap.csproj -c Release
dotnet run --project tests/LayoutChecks.csproj -c Release
./tests/CheckNativeFields.ps1
python package.py
```

Import `dist/ScoutsMap-0.6.3.zip` as a local mod in Thunderstore Mod Manager. The archive contains the plugin and package metadata. The build references game and loader DLLs from the installed dependencies.

## Contributing

See the [contributing guide](CONTRIBUTING.md) for workflow and issue reports.

## License and Credits

See the [repository license](LICENSE) for the mod code. Game assets retain their respective ownership.

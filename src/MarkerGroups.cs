using System;
using BepInEx.Configuration;

namespace ScoutsMap
{
    internal enum MarkerGroup
    {
        Expansions, Shops, Trades, OpenQuests, QuestTurnIns, Restoration, Services, Treasure,
        Encounters, Monsters, Recruiting, Magic, Rewards, RareFinds, UnitCages
    }

    internal sealed class MarkerGroups
    {
        private const string Show = "true";
        private const string Hide = "false";
        private const string ShowWhileDetailsHeld = "While Details Held";
        private const string VisibilityModes =
            " true = show normally; false = hide; While Details Held = show while the game's Details action is held.";
        private readonly ConfigEntry<string>[] entries = new ConfigEntry<string>[Enum.GetValues(typeof(MarkerGroup)).Length];
        private readonly ConfigEntry<string> unitBuildingUpgrades;
        private readonly ConfigEntry<bool> starRewardIcons;

        internal MarkerGroups(ConfigFile config)
        {
            Bind(MarkerGroup.Expansions, "Road, city and water expansions.");
            Bind(MarkerGroup.Shops, "Markets, guild shops and merchant buildings.");
            Bind(MarkerGroup.Trades, "Trading Posts and resource exchanges.");
            Bind(MarkerGroup.OpenQuests, "Discovered unfinished quests and quest boards with open objectives.");
            Bind(MarkerGroup.QuestTurnIns, "Quest sites and quest boards with an objective ready to turn in.");
            Bind(MarkerGroup.Restoration, "Restorable plots, starting-resource sites and camps.");
            Bind(MarkerGroup.Services, "Guest callers, Witch bonfires, hospitals and other world services.");
            Bind(MarkerGroup.Treasure, "Treasure chests and item offers.");
            Bind(MarkerGroup.Encounters, "Hermits and capturable monsters.");
            Bind(MarkerGroup.Monsters, "Monsters available to provoke or temporarily blocked.");
            Bind(MarkerGroup.Recruiting, "Recruit, unit reward and hero encounters.");
            Bind(MarkerGroup.Magic, "Spells and relics.");
            Bind(MarkerGroup.Rewards, "World rewards, pirate expeditions and Wonders.");
            Bind(MarkerGroup.RareFinds, "XP apples, shards, Super Metal and high-value salvage.", Hide);
            Bind(MarkerGroup.UnitCages, "Discovered unit achievement quests and ready claims.");
            unitBuildingUpgrades = BindVisibility("UnitBuildingUpgrades",
                "Visibility of unit building markers after the first hire, within the Services setting.");
            starRewardIcons = config.Bind("MarkerAppearance", "StarRewardIcons", true,
                "Use a star icon when the native encounter has a verified star reward.");

            void Bind(MarkerGroup group, string description, string visibility = Show) =>
                entries[(int)group] = BindVisibility(group.ToString(), description, visibility);

            ConfigEntry<string> BindVisibility(string key, string description, string visibility = Show) =>
                config.Bind("Markers", key, visibility,
                    new ConfigDescription(description + VisibilityModes, new VisibilityChoices(visibility)));
        }

        internal bool Enabled(MarkerTarget target, bool detailsHeld) =>
            IsVisible(entries[(int)target.Group].Value, detailsHeld) &&
            (IsVisible(unitBuildingUpgrades.Value, detailsHeld) || !WorldSites.IsUnitBuildingUpgrade(target.Clickable));

        private static bool IsVisible(string visibility, bool detailsHeld) =>
            visibility == Show || (visibility == ShowWhileDetailsHeld && detailsHeld);

        private sealed class VisibilityChoices : AcceptableValueList<string>
        {
            internal VisibilityChoices(string defaultValue)
                : base(defaultValue, defaultValue == Show ? Hide : Show, ShowWhileDetailsHeld) { }

            public override object Clamp(object value)
            {
                if (value is string text)
                {
                    if (string.Equals(text, Show, StringComparison.OrdinalIgnoreCase))
                        return Show;
                    if (string.Equals(text, Hide, StringComparison.OrdinalIgnoreCase))
                        return Hide;
                    if (string.Equals(text, ShowWhileDetailsHeld, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(text, "WhileDetailsHeld", StringComparison.OrdinalIgnoreCase))
                        return ShowWhileDetailsHeld;
                }
                return base.Clamp(value);
            }
        }

        internal bool UseStarIcon(MarkerTarget target) => starRewardIcons.Value &&
            EncounterTargets.HasStarReward(target.Clickable);

        internal static MarkerGroup Get(MarkerIcon icon, bool questTurnIn)
        {
            switch (icon)
            {
                case MarkerIcon.Road: return MarkerGroup.Expansions;
                case MarkerIcon.Shop: return MarkerGroup.Shops;
                case MarkerIcon.Trade:
                case MarkerIcon.TradingPost: return MarkerGroup.Trades;
                case MarkerIcon.Quest: return questTurnIn ? MarkerGroup.QuestTurnIns : MarkerGroup.OpenQuests;
                case MarkerIcon.Restore: return MarkerGroup.Restoration;
                case MarkerIcon.Treasure:
                case MarkerIcon.Item: return MarkerGroup.Treasure;
                case MarkerIcon.Hermit:
                case MarkerIcon.Capture: return MarkerGroup.Encounters;
                case MarkerIcon.Provoke: return MarkerGroup.Monsters;
                case MarkerIcon.Recruit:
                case MarkerIcon.Hero: return MarkerGroup.Recruiting;
                case MarkerIcon.Spell:
                case MarkerIcon.Relic: return MarkerGroup.Magic;
                case MarkerIcon.Reward:
                case MarkerIcon.Pirate:
                case MarkerIcon.Wonder: return MarkerGroup.Rewards;
                case MarkerIcon.Apple:
                case MarkerIcon.Rare:
                case MarkerIcon.Salvage: return MarkerGroup.RareFinds;
                case MarkerIcon.Cage: return MarkerGroup.UnitCages;
                default: return MarkerGroup.Services;
            }
        }
    }
}

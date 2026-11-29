using BepInEx.Configuration;

namespace ScoutsMap
{
    internal sealed class MarkerDisplay
    {
        private const string Always = "Always";
        private const string WhileDetailsHeld = "While Details Held";
        private const string Off = "Off";

        private readonly ConfigEntry<string> onScreenBadges;
        private readonly ConfigEntry<string> edgeArrows;
        private readonly ConfigEntry<bool> hideUnavailable;
        private readonly ConfigEntry<int> edgeArrowLimit;
        private readonly ConfigEntry<int> badgeSizePercent;

        internal MarkerDisplay(ConfigFile config)
        {
            onScreenBadges = BindPlacement("OnScreenBadges", "Show Scout's Map badges above visible destinations.");
            edgeArrows = BindPlacement("EdgeArrows", "Show Scout's Map arrows for off-screen or HUD-obscured destinations.");
            hideUnavailable = config.Bind("MarkerDisplay", "HideUnavailable", false,
                "Hide Scout's Map badges for known destinations that are currently unavailable.");
            edgeArrowLimit = config.Bind("MarkerDisplay", "EdgeArrowLimit", 0,
                new ConfigDescription("Maximum number of Scout's Map edge arrows. 0 uses all available space.",
                    new AcceptableValueList<int>(0, 4, 8, 12, 16)));
            badgeSizePercent = config.Bind("MarkerDisplay", "BadgeSizePercent", 100,
                new ConfigDescription("Badge and click target size as a percentage of the normal game-scaled size.",
                    new AcceptableValueList<int>(100, 80, 85, 90, 95, 105, 110, 115, 120, 125)));

            ConfigEntry<string> BindPlacement(string key, string description) =>
                config.Bind("MarkerDisplay", key, Always,
                    new ConfigDescription(description, new AcceptableValueList<string>(Always, WhileDetailsHeld, Off)));
        }

        internal int EdgeArrowLimit => edgeArrowLimit.Value;
        internal float BadgeScale => badgeSizePercent.Value / 100f;

        internal bool ShowsPlacement(bool isEdge, bool detailsHeld)
        {
            string mode = (isEdge ? edgeArrows : onScreenBadges).Value;
            return mode == Always || (mode == WhileDetailsHeld && detailsHeld);
        }

        internal bool ShowsState(MarkerState state) =>
            state != MarkerState.Hidden && (!hideUnavailable.Value || state == MarkerState.Available);
    }
}

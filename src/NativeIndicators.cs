using System;
using System.Collections.Generic;
using HarmonyLib;
using SuperFantasyKingdom.Buildings;
using SuperFantasyKingdom.Clickable;
using UnityEngine;

namespace ScoutsMap
{
    internal sealed class NativeIndicators
    {
        private static readonly AccessTools.FieldRef<BuildingBoard, GameObject> BoardAlert =
            AccessTools.FieldRefAccess<BuildingBoard, GameObject>("exclamationMark");
        private static readonly AccessTools.FieldRef<UnitQuest, GameObject> UnitQuestion =
            AccessTools.FieldRefAccess<UnitQuest, GameObject>("questionMark");
        private static readonly AccessTools.FieldRef<UnitQuest, GameObject> UnitAlert =
            AccessTools.FieldRefAccess<UnitQuest, GameObject>("exclamationMark");
        private static readonly AccessTools.FieldRef<BuildingWorldPirates, GameObject> PirateQuestion =
            AccessTools.FieldRefAccess<BuildingWorldPirates, GameObject>("questionMark");
        private static readonly AccessTools.FieldRef<BuildingWorldPirates, GameObject> PirateAlert =
            AccessTools.FieldRefAccess<BuildingWorldPirates, GameObject>("exclamationMark");
        private static readonly AccessTools.FieldRef<BuildingWorldWonder, GameObject> WonderQuestion =
            AccessTools.FieldRefAccess<BuildingWorldWonder, GameObject>("question");
        private static readonly AccessTools.FieldRef<BuildingWorldTrapper, GameObject> TrapperAlert =
            AccessTools.FieldRefAccess<BuildingWorldTrapper, GameObject>("exclamationMark");
        private static readonly AccessTools.FieldRef<BuildingTavern, GameObject> TavernAlert =
            AccessTools.FieldRefAccess<BuildingTavern, GameObject>("exclamationMark");
        private static readonly AccessTools.FieldRef<BuildingOutpostTimer, SpriteRenderer> OutpostNotice =
            AccessTools.FieldRefAccess<BuildingOutpostTimer, SpriteRenderer>("daysUntilWork");

        private readonly HashSet<GameObject> objects = new HashSet<GameObject>();
        private readonly HashSet<SpriteRenderer> sprites = new HashSet<SpriteRenderer>();
        private readonly List<MarkerBounds> bounds = new List<MarkerBounds>();
        private readonly List<SpriteRenderer> children = new List<SpriteRenderer>();
        private int projectedFrame = -1;

        internal IReadOnlyList<MarkerBounds> ScreenBounds => bounds;

        internal void Clear()
        {
            objects.Clear();
            sprites.Clear();
            bounds.Clear();
            projectedFrame = -1;
        }

        internal void TrackSite(ClickableSprite site)
        {
            switch (site)
            {
                case BuildingQuest quest:
                    Track(quest.transform.Find("QuestionMark")?.gameObject);
                    Track(quest.transform.Find("Exclamation")?.gameObject);
                    break;
                case BuildingBoard board:
                    Track(BoardAlert(board));
                    break;
                case UnitQuest unit:
                    Track(UnitQuestion(unit));
                    Track(UnitAlert(unit));
                    break;
                case BuildingWorldPirates pirates:
                    Track(PirateQuestion(pirates));
                    Track(PirateAlert(pirates));
                    break;
                case BuildingWorldWonder wonder:
                    Track(WonderQuestion(wonder));
                    break;
                case BuildingWorldTrapper trapper:
                    Track(TrapperAlert(trapper));
                    break;
                case UnlockKingdomHero hero:
                    Track(hero.transform.Find("Exclamation")?.gameObject);
                    break;
            }
        }

        internal void TrackOtherSceneIndicators()
        {
            // Some native signs belong to sites with no Scout's Map badge.
            foreach (var sprite in UnityEngine.Object.FindObjectsOfType<SpriteRenderer>(true))
            {
                string name = sprite.gameObject.name;
                if (string.Equals(name, "QuestionMark", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, "Question", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, "Exclamation", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, "ExclamationMark", StringComparison.OrdinalIgnoreCase))
                    sprites.Add(sprite);
            }
            foreach (var tavern in UnityEngine.Object.FindObjectsOfType<BuildingTavern>(true))
                Track(TavernAlert(tavern));
            foreach (var outpost in UnityEngine.Object.FindObjectsOfType<BuildingOutpostTimer>(true))
            {
                var notice = OutpostNotice(outpost);
                if (notice != null)
                    sprites.Add(notice);
            }
        }

        private void Track(GameObject indicator)
        {
            if (indicator == null || !objects.Add(indicator))
                return;
            projectedFrame = -1;
            indicator.GetComponentsInChildren(true, children);
            foreach (var child in children)
                sprites.Add(child);
            children.Clear();
        }

        internal void Project(Camera camera)
        {
            projectedFrame = Time.frameCount;
            bounds.Clear();
            if (camera == null)
                return;
            Rect viewport = camera.pixelRect;
            foreach (var sprite in sprites)
            {
                if (sprite == null || !sprite.enabled || sprite.forceRenderingOff || sprite.sprite == null ||
                    !sprite.gameObject.activeInHierarchy || sprite.color.a <= 0f ||
                    (camera.cullingMask & (1 << sprite.gameObject.layer)) == 0)
                    continue;
                Bounds world = sprite.bounds;
                var projected = camera.WorldToScreenPoint(world.center);
                if (projected.z <= 0f)
                    continue;

                // Project the current world bounds so both motion and orthographic zoom are reflected.
                Vector3 min = world.min;
                Vector3 max = world.max;
                float left = projected.x, right = projected.x, bottom = projected.y, top = projected.y;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 point = camera.WorldToScreenPoint(new Vector3(
                        (corner & 1) == 0 ? min.x : max.x,
                        (corner & 2) == 0 ? min.y : max.y,
                        (corner & 4) == 0 ? min.z : max.z));
                    left = Mathf.Min(left, point.x);
                    right = Mathf.Max(right, point.x);
                    bottom = Mathf.Min(bottom, point.y);
                    top = Mathf.Max(top, point.y);
                }
                if (right > left && top > bottom && right > viewport.xMin && left < viewport.xMax &&
                    top > viewport.yMin && bottom < viewport.yMax)
                    bounds.Add(new MarkerBounds(left, bottom, right, top));
            }
        }

        internal bool Contains(Camera camera, Vector2 screen)
        {
            if (projectedFrame != Time.frameCount)
                Project(camera);
            var point = new MarkerPoint(screen.x, screen.y);
            foreach (var indicator in bounds)
                if (indicator.Contains(point))
                    return true;
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using UnityEngine;

namespace ScoutsMap
{
    internal sealed class CalendarShortcutBounds
    {
        private Type shortcutType;
        private UnityEngine.Object[] shortcuts = Array.Empty<UnityEngine.Object>();
        private readonly Vector3[] corners = new Vector3[4];

        internal void Refresh()
        {
            if (shortcutType == null && Chainloader.PluginInfos.TryGetValue("sfk.visitorcalendar", out var plugin) &&
                plugin.Instance != null)
            {
                var type = plugin.Instance.GetType().Assembly.GetType("VisitorCalendar.DayBadge");
                if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
                    shortcutType = type;
            }
            if (shortcutType != null)
                shortcuts = UnityEngine.Object.FindObjectsOfType(shortcutType);
        }

        internal void AddTo(List<MarkerBounds> reserved)
        {
            foreach (var shortcut in shortcuts)
                if (TryGetBounds(shortcut as MonoBehaviour, out var bounds))
                    reserved.Add(bounds);
        }

        internal bool Contains(Vector2 screen)
        {
            var point = new MarkerPoint(screen.x, screen.y);
            foreach (var shortcut in shortcuts)
                if (TryGetBounds(shortcut as MonoBehaviour, out var bounds) && bounds.Contains(point))
                    return true;
            return false;
        }

        private bool TryGetBounds(MonoBehaviour shortcut, out MarkerBounds bounds)
        {
            bounds = default;
            if (shortcut == null || !shortcut.isActiveAndEnabled || !(shortcut.transform is RectTransform rect))
                return false;
            var canvas = rect.GetComponentInParent<Canvas>();
            if (canvas == null || !canvas.isActiveAndEnabled)
                return false;

            var rootCanvas = canvas.rootCanvas;
            Camera camera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
            rect.GetWorldCorners(corners);
            Vector2 point = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            float left = point.x, right = point.x, bottom = point.y, top = point.y;
            for (int index = 1; index < corners.Length; index++)
            {
                point = RectTransformUtility.WorldToScreenPoint(camera, corners[index]);
                left = Mathf.Min(left, point.x);
                right = Mathf.Max(right, point.x);
                bottom = Mathf.Min(bottom, point.y);
                top = Mathf.Max(top, point.y);
            }
            bounds = new MarkerBounds(left, bottom, right, top);
            return right > left && top > bottom;
        }
    }
}

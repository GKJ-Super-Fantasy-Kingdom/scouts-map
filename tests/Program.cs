using System;
using System.Collections.Generic;
using ScoutsMap;

var occupied = new List<MarkerPoint>();
foreach (var (scale, safe) in new[]
{
    (1f, new MarkerBounds(200, 110, 1080, 580)),
    (1.5f, new MarkerBounds(300, 165, 980, 510))
})
{
    var corner = new MarkerPoint(safe.Left + 16 * scale, safe.Top - 16 * scale);
    occupied.Clear();
    occupied.Add(corner);
    if (!MarkerLayout.TryPlaceTooltip(safe, corner, 200 * scale, 54 * scale, scale, occupied, out var tip) ||
        tip.X - 100 * scale < corner.X + 16 * scale ||
        tip.X + 100 * scale > safe.Right || tip.Y + 27 * scale > safe.Top ||
        tip.Y - 27 * scale < safe.Bottom)
        throw new Exception($"A wrapped hover reason should remain inside the HUD reserve at {scale}x.");
    if (MarkerLayout.TryPlaceTooltip(new MarkerBounds(0, 0, 48, 48),
        new MarkerPoint(24, 24), 75, 60, scale, occupied, out _))
        throw new Exception("An oversized tooltip should not cover the HUD or its own marker.");
    occupied.Clear();
    var hovered = new MarkerPoint(645, 345);
    occupied.Add(hovered);
    occupied.Add(new MarkerPoint(hovered.X - 100 * scale, hovered.Y));
    if (!MarkerLayout.TryPlaceTooltip(safe, hovered, 200 * scale, 54 * scale, scale, occupied, out tip) ||
        tip.X - 100 * scale <= hovered.X)
        throw new Exception($"A nearby badge should move the tooltip to the opposite side at {scale}x.");
    occupied.Add(new MarkerPoint(hovered.X + 100 * scale, hovered.Y));
    if (!MarkerLayout.TryPlaceTooltip(safe, hovered, 200 * scale, 54 * scale, scale, occupied, out tip) ||
        Math.Abs(tip.Y - hovered.Y) <= 27 * scale)
        throw new Exception($"Badges on both sides should move the tooltip vertically at {scale}x.");
    occupied.Add(new MarkerPoint(hovered.X, hovered.Y - 60 * scale));
    occupied.Add(new MarkerPoint(hovered.X, hovered.Y + 60 * scale));
    if (MarkerLayout.TryPlaceTooltip(safe, hovered, 200 * scale, 54 * scale, scale, occupied, out _))
        throw new Exception($"When all nearby positions are blocked, keep the badges clear at {scale}x.");
    occupied.Clear();
    if (!MarkerLayout.TryPlaceAbove(safe, new MarkerPoint(640, 360), scale, out var centered) ||
        centered.X != 640 || centered.Y - 16 * scale != 360 + 4 * scale ||
        !MarkerLayout.TryReserve(centered, scale, occupied))
        throw new Exception($"A visible target should have a centered badge above its sprite at {scale}x.");
    if (MarkerLayout.TryReserve(centered, scale, occupied))
        throw new Exception("Two targets must not get overlapping hit boxes.");
    if (MarkerLayout.TryPlaceAbove(safe, new MarkerPoint(640, safe.Top), scale, out _))
        throw new Exception("A target under the HUD cannot have an anchored badge there.");
    if (!MarkerLayout.TryPlaceEdge(safe, 2000, 1450, 640, 360, scale, occupied, out var first))
        throw new Exception("An off-screen encounter should fit inside the native marker frame.");
    if (!MarkerLayout.TryPlaceEdge(safe, 2000, 1450, 640, 360, scale, occupied, out var second))
        throw new Exception("Two encounters sharing a bearing should both be reachable.");
    foreach (var point in occupied)
    {
        if (point.X - 16 * scale < safe.Left || point.X + 16 * scale > safe.Right ||
            point.Y - 16 * scale < safe.Bottom || point.Y + 16 * scale > safe.Top)
            throw new Exception($"Badge overlaps the HUD reserve at {scale}x.");
    }
    if (Math.Abs(first.X - second.X) < 32 * scale && Math.Abs(first.Y - second.Y) < 32 * scale)
        throw new Exception($"Two click targets overlap at {scale}x.");
    if (MarkerLayout.TryPlaceEdge(new MarkerBounds(0, 0, 18, 18), 2000, 1450, 640, 360, scale, occupied, out _))
        throw new Exception("A viewport smaller than a badge must leave the HUD clear.");

    foreach (float multiplier in new[] { 0.8f, 1f, 1.25f })
    {
        float badgeScale = scale * multiplier;
        float halfBadge = MarkerLayout.BadgeSize * badgeScale / 2f;
        occupied.Clear();
        if (!MarkerLayout.TryPlaceAbove(safe, new MarkerPoint(640, 340), badgeScale, out var anchor) ||
            !MarkerLayout.TryReserve(anchor, badgeScale, occupied) ||
            Math.Abs(anchor.Y - halfBadge - 340f - 4f * badgeScale) > 0.01f ||
            MarkerLayout.TryReserve(new MarkerPoint(anchor.X + halfBadge, anchor.Y), badgeScale, occupied))
            throw new Exception($"Scaled badges must retain anchored alignment and separate click areas at {scale}x.");
        if (!MarkerLayout.TryPlaceEdge(safe, 2000, 1450, 640, 360, badgeScale, occupied, out var arrow) ||
            arrow.X + halfBadge > safe.Right || arrow.Y + halfBadge > safe.Top)
            throw new Exception($"Scaled edge arrows must stay clear of the HUD at {scale}x.");
        if (!MarkerLayout.TryPlaceTooltip(safe, anchor, 200 * scale, 54 * scale, badgeScale, occupied, out var tooltip) ||
            Math.Abs(tooltip.X - anchor.X) < 100 * scale + halfBadge &&
                Math.Abs(tooltip.Y - anchor.Y) < 27 * scale + halfBadge)
            throw new Exception($"A tooltip must clear the scaled badge at {scale}x.");
    }
}

if (MarkerLayout.CompareEdgePriority(true, 400, false, 100) >= 0 ||
    MarkerLayout.CompareEdgePriority(false, 100, true, 400) <= 0 ||
    MarkerLayout.CompareEdgePriority(true, 100, true, 400) >= 0 ||
    MarkerLayout.CompareEdgePriority(false, 400, false, 100) <= 0 ||
    MarkerLayout.CompareEdgePriority(true, 100, true, 100) != 0)
    throw new Exception("Capped arrows should prefer available destinations, then the nearest in each group.");

var indicatorFrame = new MarkerBounds(200, 110, 1080, 580);
foreach (float uiScale in new[] { 1f, 1.5f })
{
    foreach (float zoom in new[] { 0.65f, 1f, 1.8f })
    {
        foreach (float size in new[] { 0.8f, 1f, 1.25f })
        {
            float badgeScale = uiScale * size;
            float half = MarkerLayout.BadgeSize * badgeScale / 2f;
            var top = new MarkerPoint(640, 345);
            var icon = new MarkerBounds(640 - 7 * zoom, 345 + 5 * zoom, 640 + 7 * zoom, 345 + 22 * zoom);
            if (!MarkerLayout.TryPlaceAbove(indicatorFrame, top, badgeScale, out var preferred))
                throw new Exception("The normal entity anchor should fit this frame.");
            if (!icon.Overlaps(preferred, half, half))
                throw new Exception("The pre-fix anchor must reproduce native indicator overlap.");
            if (!MarkerLayout.TryKeepClear(indicatorFrame, preferred, badgeScale, new[] { icon }, out var safe) ||
                icon.Overlaps(safe, half + 2 * badgeScale, half + 2 * badgeScale) ||
                Math.Abs(safe.X - preferred.X) + Math.Abs(safe.Y - preferred.Y) > 1.5f * MarkerLayout.BadgeSize * badgeScale ||
                safe.Y < preferred.Y)
                throw new Exception($"Keep the marker near its entity and clear of the native sign at {uiScale}x UI, zoom {zoom}, badge size {size}.");
        }
    }

    float halfBadge = MarkerLayout.BadgeSize * uiScale / 2f;
    var besideHud = new MarkerPoint(640, indicatorFrame.Top - halfBadge - 4);
    var blockedAbove = new MarkerBounds(628, besideHud.Y - 4, 652, indicatorFrame.Top);
    if (!MarkerLayout.TryKeepClear(indicatorFrame, besideHud, uiScale, new[] { blockedAbove }, out var sideways) ||
        sideways.X == besideHud.X || sideways.Y != besideHud.Y ||
        blockedAbove.Overlaps(sideways, halfBadge, halfBadge))
        throw new Exception("A native indicator against the HUD requires a nearby sideways fallback.");
    if (!MarkerLayout.TryKeepClear(indicatorFrame, besideHud, uiScale, Array.Empty<MarkerBounds>(), out var normal) ||
        normal.X != besideHud.X || normal.Y != besideHud.Y ||
        MarkerLayout.TryKeepClear(indicatorFrame, besideHud, uiScale, new[] { indicatorFrame }, out _))
        throw new Exception("Keep the original anchor when clear, and suppress the badge when no safe anchor fits.");

    occupied.Clear();
    if (!MarkerLayout.TryPlaceEdge(indicatorFrame, 1800, 360, 640, 360, uiScale, occupied, out var edge))
        throw new Exception("The default edge arrow should be visible.");
    var edgeIcon = new MarkerBounds(edge.X - 5, edge.Y - 7, edge.X + 5, edge.Y + 7);
    occupied.Clear();
    if (!MarkerLayout.TryPlaceEdge(indicatorFrame, 1800, 360, 640, 360, uiScale, occupied, out var clearEdge, new[] { edgeIcon }) ||
        edgeIcon.Overlaps(clearEdge, halfBadge, halfBadge))
        throw new Exception("Edge arrows must skip slots occupied by native indicators.");

    occupied.Clear();
    var hovered = new MarkerPoint(640, 345);
    occupied.Add(hovered);
    if (!MarkerLayout.TryPlaceTooltip(indicatorFrame, hovered, 160 * uiScale, 44 * uiScale, uiScale, occupied, out var tip))
        throw new Exception("The default tooltip should fit.");
    var tooltipIcon = new MarkerBounds(tip.X - 7, tip.Y - 8, tip.X + 7, tip.Y + 8);
    if (!MarkerLayout.TryPlaceTooltip(indicatorFrame, hovered, 160 * uiScale, 44 * uiScale, uiScale, occupied,
            out var clearTip, new[] { tooltipIcon }) ||
        tooltipIcon.Overlaps(clearTip, 80 * uiScale, 22 * uiScale))
        throw new Exception("The hover panel must also leave native indicators visible.");
}
foreach (float uiScale in new[] { 1f, 1.5f })
{
    var frame = new MarkerBounds(200 * uiScale, 110 * uiScale, 1920 - 200 * uiScale, 1080 - 140 * uiScale);
    foreach (int visits in new[] { 0, 3 })
    {
        // The right-hand shortcut is 126 units wide collapsed, 158 with visits, and grows for each row.
        float right = frame.Right - 4 * uiScale;
        var calendar = new MarkerBounds(right - (visits == 0 ? 126 : 158) * uiScale,
            frame.Top - (22 + visits * 31) * uiScale, right, frame.Top);
        occupied.Clear();
        float half = MarkerLayout.BadgeSize * uiScale / 2f;
        if (!MarkerLayout.TryPlaceEdge(frame, 2200, 1400, 960, 540, uiScale, occupied, out var original) ||
            !calendar.Overlaps(original, half, half))
            throw new Exception("The original edge slot must reproduce the Calendar overlap.");
        occupied.Clear();
        if (!MarkerLayout.TryPlaceEdge(frame, 2200, 1400, 960, 540, uiScale, occupied,
                out var clear, new[] { calendar }) ||
            calendar.Overlaps(clear, half + uiScale, half + uiScale) ||
            clear.X != original.X || clear.Y >= original.Y)
            throw new Exception($"The right edge must find room below Calendar at {uiScale}x UI with {visits} visitors.");
    }
}

Console.WriteLine("PASS legacy layout, native indicators, and collapsed/expanded Calendar clearance at 1x and 1.5x.");

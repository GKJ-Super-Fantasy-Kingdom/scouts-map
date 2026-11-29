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

Console.WriteLine("PASS badge size, tooltip separation, anchored alignment, HUD clearance at 1x and 1.5x, and edge priority.");

using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using SuperFantasyKingdom;
using SuperFantasyKingdom.Clickable;
using SuperFantasyKingdom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ScoutsMap
{
    [BepInPlugin(Id, "Scout's Map", "0.6.3")]
    [DefaultExecutionOrder(100)] // Project the shortcut after Visitor Calendar adjusts it in LateUpdate.
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "gkj.scoutsmap";
        private const string DetailsAction = "Game/WorkerMenu";

        private static readonly AccessTools.FieldRef<UIManager, CanvasGroup> MarkerContainer =
            AccessTools.FieldRefAccess<UIManager, CanvasGroup>("markerContainer");
        private static readonly AccessTools.FieldRef<TooltipManager, TextMeshProUGUI> TooltipText =
            AccessTools.FieldRefAccess<TooltipManager, TextMeshProUGUI>("text");

        private static Plugin instance;
        private Harmony harmony;
        private MarkerArt art;
        private RectTransform root;
        private CanvasGroup host;
        private Camera uiCamera;
        private float rescanAt;
        private readonly List<MarkerTarget> markers = new List<MarkerTarget>();
        private readonly Dictionary<int, MarkerTarget> discovered = new Dictionary<int, MarkerTarget>();
        private MarkerGroups groups;
        private MarkerDisplay display;
        private NativeIndicators nativeIndicators;
        private readonly CalendarShortcutBounds calendarShortcut = new CalendarShortcutBounds();
        private readonly List<MarkerBounds> reservedAreas = new List<MarkerBounds>();
        private bool scanSceneSites;
        private readonly List<MarkerPoint> occupied = new List<MarkerPoint>();
        private readonly Dictionary<Sprite, Bounds> spriteMeshBounds = new Dictionary<Sprite, Bounds>();
        private readonly List<(MarkerTarget Marker, MarkerState State, Vector3 Target)> edgeMarkers =
            new List<(MarkerTarget, MarkerState, Vector3)>();
        private readonly Vector3[] corners = new Vector3[4];
        private readonly List<RaycastResult> hits = new List<RaycastResult>();

        private MarkerBadge hovered;
        private MarkerState tooltipState;
        private float tooltipWidth;
        private float tooltipRefreshAt;
        private RectTransform tooltip;
        private TextMeshProUGUI tooltipLabel;

        private void Awake()
        {
            const string testedGameVersion = "0.8.071";
            var runningGameVersion = UnityEngine.Application.version;
            if (!System.Version.TryParse(runningGameVersion, out var gameVersion) ||
                gameVersion > new System.Version(testedGameVersion))
            {
                Logger.LogWarning($"Super Fantasy Kingdom {runningGameVersion} is untested for this mod. " +
                    $"Last tested on {testedGameVersion}. If you encounter an issue while playing with this mod, report it at https://github.com/GKJ-Super-Fantasy-Kingdom/scouts-map/issues");
            }

            harmony = new Harmony(Id);
            try
            {
                groups = new MarkerGroups(Config);
                display = new MarkerDisplay(Config);
                System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(EncounterTargets).TypeHandle);
                System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(WorldSites).TypeHandle);
                System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(NativeIndicators).TypeHandle);
                nativeIndicators = new NativeIndicators();
                art = new MarkerArt();
                harmony.PatchAll(typeof(Plugin).Assembly);
                instance = this;
                Logger.LogInfo("Scout's Map ready.");
            }
            catch (Exception error)
            {
                harmony.UnpatchSelf();
                art?.Dispose();
                art = null;
                enabled = false;
                Logger.LogError($"Scout's Map could not start: {error}");
            }
        }

        private void OnDestroy()
        {
            instance = null;
            harmony?.UnpatchSelf();
            foreach (var marker in markers)
                marker.ReplaceNativeImage(false);
            if (root != null)
                Destroy(root.gameObject);
            art?.Dispose();
        }

        private static bool CanShow()
        {
            var game = GameManager.Instance;
            var ui = UIManager.Instance;
            var camera = GameCamera.Instance;
            return game != null && game.IsGameRunning() && !game.IsGameOver() &&
                ui != null && !ui.IsHiddenByUser() && ui.IsWorldInteractable() &&
                (!game.IsForcedPause() || ui.IsInRoadMode()) &&
                !ui.DisplayAnyControlsEnabled() &&
                camera != null && !camera.IsCutscene() && !camera.IsMoving() && !DialogueManager.Instance.IsInDialogue();
        }

        private static bool IsDetailsHeld()
        {
            var gamepad = GamepadManager.Instance;
            return gamepad != null && gamepad.GetPlayerInput()?.actions?.FindAction(DetailsAction)?.IsPressed() == true;
        }

        private void LateUpdate()
        {
            if (!CanShow() || !BindFrame())
            {
                if (root != null && root.gameObject.activeSelf)
                    root.gameObject.SetActive(false);
                return;
            }
            if (Time.unscaledTime >= rescanAt)
            {
                RefreshTargets();
                calendarShortcut.Refresh();
                rescanAt = Time.unscaledTime + 0.25f;
            }

            if (!root.gameObject.activeSelf)
                root.gameObject.SetActive(true);
            var camera = GameCamera.Instance.GetCamera();
            if (camera == null)
                return;

            var frame = GetFrame();
            Vector2 origin = RectTransformUtility.WorldToScreenPoint(uiCamera, root.position);
            Vector2 unit = RectTransformUtility.WorldToScreenPoint(uiCamera, root.TransformPoint(Vector3.right));
            float scale = (unit - origin).magnitude;
            if (scale <= 0f)
                return;
            float sizeMultiplier = display.BadgeScale;
            float badgeScale = scale * sizeMultiplier;

            nativeIndicators.Project(camera);
            reservedAreas.Clear();
            reservedAreas.AddRange(nativeIndicators.ScreenBounds);
            calendarShortcut.AddTo(reservedAreas);
            occupied.Clear();
            edgeMarkers.Clear();
            bool detailsHeld = IsDetailsHeld();
            for (int index = 0; index < markers.Count;)
            {
                var marker = markers[index];
                if (marker.Expired)
                {
                    if (marker.Badge != null)
                        Destroy(marker.Badge.gameObject);
                    discovered.Remove(marker.InstanceId);
                    markers.RemoveAt(index);
                    continue;
                }
                DrawMarker(marker, frame, camera, badgeScale, sizeMultiplier, detailsHeld);
                index++;
            }
            DrawEdgeMarkers(frame, badgeScale, sizeMultiplier);
            DrawTooltip(frame, scale, badgeScale);
        }

        private bool BindFrame()
        {
            CanvasGroup nextHost = MarkerContainer(UIManager.Instance);
            if (nextHost == null || !nextHost.gameObject.activeInHierarchy)
                return false;
            if (root != null && host == nextHost)
                return true;
            var canvas = nextHost.GetComponentInParent<Canvas>();
            if (canvas == null || canvas.GetComponent<GraphicRaycaster>() == null)
                return false;
            if (root != null)
                Destroy(root.gameObject);

            host = nextHost;
            uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            root = new GameObject("Scout's Map", typeof(RectTransform)).GetComponent<RectTransform>();
            // Leave the native CanvasGroup's alpha and raycast settings alone.
            root.SetParent(host.transform.parent, false);
            root.SetSiblingIndex(host.transform.GetSiblingIndex() + 1);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            rescanAt = 0f;
            scanSceneSites = true;
            spriteMeshBounds.Clear();
            nativeIndicators.Clear();
            return true;
        }

        private MarkerBounds GetFrame()
        {
            ((RectTransform)host.transform).GetWorldCorners(corners);
            Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
            Vector2 topRight = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
            Rect screen = Screen.safeArea;
            return new MarkerBounds(Mathf.Max(screen.xMin, bottomLeft.x), Mathf.Max(screen.yMin, bottomLeft.y),
                Mathf.Min(screen.xMax, topRight.x), Mathf.Min(screen.yMax, topRight.y));
        }

        private void RefreshTargets()
        {
            if (RoadBuilder.Instance != null)
            {
                foreach (Transform child in UIManager.Instance.GetRoadButtons())
                {
                    if (child.TryGetComponent(out UIArrowRoad arrow) &&
                        !discovered.ContainsKey(arrow.GetInstanceID()))
                        Track(MarkerTarget.ForRoad(arrow, RoadBuilder.Instance));
                }
            }
            if (WorldManager.Instance != null)
            {
                foreach (var building in WorldManager.Instance.GetBuildingsWorld())
                    TrackSite(building);
                TrackSite(WorldManager.Instance.GetWorldHero());
            }
            if (DepositManager.Instance != null)
                foreach (var repair in DepositManager.Instance.GetRepairableBuildings())
                    TrackSite(repair);
            if (scanSceneSites)
            {
                scanSceneSites = false;
                nativeIndicators.TrackOtherSceneIndicators();
                foreach (var board in FindObjectsOfType<BuildingBoard>(true))
                    TrackSite(board);
                foreach (var cage in FindObjectsOfType<UnitQuest>(true))
                    TrackSite(cage);
                foreach (var plot in FindObjectsOfType<BuildingSpotWorld>(true))
                    TrackSite(plot);
                foreach (var repair in FindObjectsOfType<RepairableBuilding>(true))
                    TrackSite(repair);
                foreach (var clouds in FindObjectsOfType<BuildingCloudColor>(true))
                    TrackSite(clouds);
            }
        }

        private void TrackSite(ClickableSprite target)
        {
            if (target == null)
                return;
            nativeIndicators.TrackSite(target);
            if (!discovered.ContainsKey(target.GetInstanceID()))
                Track(MarkerTarget.ForSite(target));
        }

        private void Track(MarkerTarget target)
        {
            if (target == null)
                return;
            discovered.Add(target.InstanceId, target);
            markers.Add(target);
        }

        private void DrawMarker(MarkerTarget marker, MarkerBounds frame, Camera camera, float badgeScale,
            float sizeMultiplier, bool detailsHeld)
        {
            if (!groups.Enabled(marker, detailsHeld))
            {
                HideMarker(marker, replaceNative: false);
                return;
            }
            MarkerState state = marker.NeedsNativeMarker && host.alpha <= 0.01f
                ? MarkerState.Hidden : marker.Read();
            if (!display.ShowsState(state))
            {
                HideMarker(marker, replaceNative: state == MarkerState.Hidden && marker.NeedsNativeMarker);
                return;
            }

            Vector3 target = camera.WorldToScreenPoint(marker.Position);
            if (target.z <= 0f)
            {
                HideMarker(marker, replaceNative: true);
                return;
            }

            Vector3 top = camera.WorldToScreenPoint(marker.GetVisualTop(spriteMeshBounds));
            MarkerPoint position = default;
            bool anchored = (camera.pixelRect.Contains(target) || camera.pixelRect.Contains(top)) &&
                MarkerLayout.TryPlaceAbove(frame, new MarkerPoint(top.x, top.y), badgeScale, out position);
            if (!display.ShowsPlacement(isEdge: !anchored, detailsHeld))
            {
                HideMarker(marker, replaceNative: false);
                return;
            }

            if (!anchored)
                edgeMarkers.Add((marker, state, target));
            else if (!MarkerLayout.TryKeepClear(frame, position, badgeScale, reservedAreas, out var clear))
                HideMarker(marker, replaceNative: false);
            else if (MarkerLayout.TryReserve(clear, badgeScale, occupied))
                ShowMarker(marker, state, clear, new Vector2(top.x - clear.X, top.y - clear.Y), isEdge: false, sizeMultiplier);
            else
                HideMarker(marker, replaceNative: true);
        }

        private void DrawEdgeMarkers(MarkerBounds frame, float badgeScale, float sizeMultiplier)
        {
            int limit = display.EdgeArrowLimit;
            var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            if (limit > 0 && edgeMarkers.Count > limit)
            {
                edgeMarkers.Sort((left, right) =>
                {
                    int priority = MarkerLayout.CompareEdgePriority(
                        left.State == MarkerState.Available, ((Vector2)left.Target - center).sqrMagnitude,
                        right.State == MarkerState.Available, ((Vector2)right.Target - center).sqrMagnitude);
                    return priority != 0 ? priority : left.Marker.InstanceId.CompareTo(right.Marker.InstanceId);
                });
            }

            int shown = 0;
            foreach (var (marker, state, target) in edgeMarkers)
            {
                if (limit > 0 && shown >= limit)
                {
                    HideMarker(marker, replaceNative: false);
                    continue;
                }
                if (MarkerLayout.TryPlaceEdge(frame, target.x, target.y, center.x, center.y, badgeScale, occupied,
                    out var position, reservedAreas))
                {
                    ShowMarker(marker, state, position, (Vector2)target - new Vector2(position.X, position.Y),
                        isEdge: true, sizeMultiplier);
                    shown++;
                }
                else
                    HideMarker(marker, replaceNative: true);
            }
        }

        private void ShowMarker(MarkerTarget marker, MarkerState state, MarkerPoint point, Vector2 bearing,
            bool isEdge, float sizeMultiplier)
        {
            marker.ReplaceNativeImage(true);
            var screen = new Vector2(point.X, point.Y);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, uiCamera, out var local);
            if (marker.Badge == null)
                marker.Badge = MarkerBadge.Create(this, root, marker, art);
            marker.Badge.Show(state, local, bearing, groups.UseStarIcon(marker), isEdge, sizeMultiplier);
        }

        private static void HideMarker(MarkerTarget marker, bool replaceNative)
        {
            marker.ReplaceNativeImage(replaceNative);
            if (marker.Badge != null && marker.Badge.gameObject.activeSelf)
                marker.Badge.gameObject.SetActive(false);
        }

        internal void Focus(MarkerBadge badge)
        {
            bool detailsHeld = IsDetailsHeld();
            MarkerTarget marker = badge.Target;
            if (CanShow() && badge.isActiveAndEnabled && display.ShowsPlacement(badge.IsEdge, detailsHeld) &&
                groups.Enabled(marker, detailsHeld) && marker.Read() == MarkerState.Available)
                GameCamera.Instance.SetPosition(marker.Position);
        }

        internal void Hover(MarkerBadge badge)
        {
            if (hovered != null && hovered != badge)
                hovered.SetHover(false);
            hovered = badge;
            hovered.SetHover(true);
            tooltipState = MarkerState.Hidden;
        }

        internal void EndHover(MarkerBadge badge)
        {
            if (hovered != badge)
                return;
            badge.SetHover(false);
            hovered = null;
            if (tooltip != null)
                tooltip.gameObject.SetActive(false);
        }

        private void DrawTooltip(MarkerBounds frame, float scale, float badgeScale)
        {
            if (hovered == null)
                return;
            if (GamepadManager.Instance != null && GamepadManager.Instance.IsGamepadInUse())
            {
                EndHover(hovered);
                return;
            }
            if (tooltip == null)
            {
                if (TooltipManager.Instance == null)
                    return;
                var native = TooltipText(TooltipManager.Instance);
                if (native == null || native.font == null)
                    return;
                var background = new GameObject("Scout's Map tooltip", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                background.transform.SetParent(root, false);
                background.sprite = art.Panel;
                background.type = Image.Type.Sliced;
                background.pixelsPerUnitMultiplier = 2f;
                background.color = new Color32(232, 216, 191, 255);
                background.raycastTarget = false;
                tooltip = background.rectTransform;
                tooltipLabel = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                tooltipLabel.transform.SetParent(tooltip, false);
                tooltipLabel.font = native.font;
                tooltipLabel.spriteAsset = native.spriteAsset;
                tooltipLabel.fontSize = 17f;
                tooltipLabel.color = new Color32(255, 243, 213, 255);
                tooltipLabel.alignment = TextAlignmentOptions.MidlineLeft;
                tooltipLabel.raycastTarget = false;
                tooltipLabel.rectTransform.anchorMin = Vector2.zero;
                tooltipLabel.rectTransform.anchorMax = Vector2.one;
                tooltipLabel.rectTransform.offsetMin = new Vector2(10f, 6f);
                tooltipLabel.rectTransform.offsetMax = new Vector2(-10f, -6f);
                tooltipState = MarkerState.Hidden;
            }
            float maxWidth = Mathf.Min(264f, (frame.Right - frame.Left) / scale - 68f);
            if (maxWidth < 70f)
            {
                tooltip.gameObject.SetActive(false);
                return;
            }
            if (hovered.State != tooltipState || !Mathf.Approximately(tooltipWidth, maxWidth) ||
                Time.unscaledTime >= tooltipRefreshAt)
            {
                tooltipState = hovered.State;
                tooltipWidth = maxWidth;
                tooltipRefreshAt = Time.unscaledTime + 0.25f;
                var (title, reason) = hovered.Target.GetTooltip(tooltipState);
                tooltipLabel.text = reason == null ? title : title + "\n<size=15><color=#FFD994>" + reason + "</color></size>";
                float width = Mathf.Clamp(tooltipLabel.GetPreferredValues().x + 1f, 70f, maxWidth);
                float height = tooltipLabel.GetPreferredValues(tooltipLabel.text, width, 0f).y;
                tooltip.sizeDelta = new Vector2(width + 20f, height + 12f);
            }

            Vector2 badge = RectTransformUtility.WorldToScreenPoint(uiCamera, hovered.Rect.position);
            if (!MarkerLayout.TryPlaceTooltip(frame, new MarkerPoint(badge.x, badge.y), tooltip.sizeDelta.x * scale,
                tooltip.sizeDelta.y * scale, badgeScale, occupied, out var position, reservedAreas))
            {
                tooltip.gameObject.SetActive(false);
                return;
            }
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, new Vector2(position.X, position.Y),
                uiCamera, out var local);
            tooltip.anchoredPosition = local;
            tooltip.SetAsLastSibling();
            if (!tooltip.gameObject.activeSelf)
                tooltip.gameObject.SetActive(true);
        }

        internal bool ReservedAreaAt(Vector2 screen)
        {
            var camera = GameCamera.Instance;
            return calendarShortcut.Contains(screen) ||
                nativeIndicators.Contains(camera != null ? camera.GetCamera() : null, screen);
        }

        private bool BadgeAt(Vector2 screen)
        {
            var eventSystem = EventSystem.current;
            if (root == null || !root.gameObject.activeInHierarchy || eventSystem == null || !CanShow())
                return false;
            var data = new PointerEventData(eventSystem) { position = screen };
            hits.Clear();
            eventSystem.RaycastAll(data, hits);
            return hits.Count > 0 && hits[0].gameObject.TryGetComponent<MarkerBadge>(out _);
        }

        [HarmonyPatch(typeof(UIMarker), nameof(UIMarker.Init), typeof(GameObject), typeof(Sprite))]
        private static class NativeEventMarker
        {
            private static void Postfix(UIMarker __instance, GameObject o, Sprite icon, Image ___image)
            {
                if (instance == null || o == null || icon != null || ___image == null)
                    return;
                var marker = MarkerTarget.ForEvent(o);
                if (marker == null)
                    return;
                instance.nativeIndicators.TrackSite(marker.Clickable);
                if (instance.discovered.TryGetValue(marker.InstanceId, out var tracked))
                {
                    tracked.AttachNativeMarker(__instance, ___image);
                    return;
                }
                marker.AttachNativeMarker(__instance, ___image);
                instance.discovered.Add(marker.InstanceId, marker);
                if (marker.Kind == MarkerIcon.Apple || marker.Kind == MarkerIcon.Rare || marker.Kind == MarkerIcon.Salvage)
                    instance.markers.Add(marker);
                else
                    instance.markers.Insert(0, marker);
            }
        }

        [HarmonyPatch(typeof(GameInputManager), nameof(GameInputManager.GameClick), typeof(InputAction.CallbackContext))]
        private static class MouseSpellClick
        {
            private static bool Prefix(InputAction.CallbackContext context) =>
                instance == null || !context.performed || !(context.control?.device is Mouse mouse) ||
                (VirtualInputManager.Instance != null && VirtualInputManager.Instance.IsVirtualInput(context)) || !instance.BadgeAt(mouse.position.ReadValue());
        }

        [HarmonyPatch(typeof(GameCamera), "Update")]
        private static class CameraDrag
        {
            private static bool Prefix(GameCamera __instance, ref Vector3 ___m_DragOrigin)
            {
                if (instance == null || __instance.IsMoving() || !Input.GetMouseButtonDown(0) ||
                    !instance.BadgeAt(Input.mousePosition))
                    return true;
                ___m_DragOrigin = Vector3.zero;
                return false;
            }
        }
    }
}

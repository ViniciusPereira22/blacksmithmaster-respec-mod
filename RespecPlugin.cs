using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class RespecPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "vinic.blacksmithmaster.respec";
    public const string PluginName = "Blacksmith Master - Respec Mod";
    public const string PluginVersion = "2.1.0";

    internal static RespecPlugin Instance;

    private Harmony _harmony;
    private ConfigEntry<bool> _enableReset;
    private ConfigEntry<int> _resetCost;

    private void Awake()
    {
        Instance = this;

        _enableReset = Config.Bind(
            "Respec",
            "EnableResetButton",
            true,
            "Adds a button in staff popup to reset all applied skill points.");

        _resetCost = Config.Bind(
            "Respec",
            "ResetCost",
            5000,
            "Coins paid when using Reset Skills.");

        _harmony = new Harmony(PluginGuid);
        _harmony.Patch(
            AccessTools.Method(typeof(StaffInfoPopup), "Setup"),
            postfix: new HarmonyMethod(typeof(RespecPatches), nameof(RespecPatches.PostStaffInfoPopupSetup)));
        _harmony.Patch(
            AccessTools.Method(typeof(StaffInfoPopup), "Refresh"),
            postfix: new HarmonyMethod(typeof(RespecPatches), nameof(RespecPatches.PostStaffInfoPopupRefresh)));

        Logger.LogInfo($"{PluginName} loaded. EnableResetButton={_enableReset.Value} ResetCost={GetResetCost()}");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;

        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    internal bool IsResetEnabled()
    {
        return _enableReset.Value;
    }

    internal int GetResetCost()
    {
        return _resetCost.Value < 0 ? 0 : _resetCost.Value;
    }

    internal bool TryPayResetCost()
    {
        int cost = GetResetCost();
        if (cost <= 0)
        {
            return true;
        }

        TavernModel model = TavernModel.I;
        if (model == null)
        {
            return false;
        }

        if (model.GetMoney() < cost)
        {
            PopupUtility.OpenNotEnoughMoneyPopup();
            return false;
        }

        model.ChangeMoney(-cost, TavernData.SummaryItem.Upgrades);
        return true;
    }
}

internal static class RespecPatches
{
    public static void PostStaffInfoPopupSetup(StaffInfoPopup __instance)
    {
        ResetSkillsButtonController.Ensure(__instance);
    }

    public static void PostStaffInfoPopupRefresh(StaffInfoPopup __instance)
    {
        ResetSkillsButtonController.Ensure(__instance);
    }
}

internal sealed class ResetSkillsButtonController : MonoBehaviour
{
    private const string RuntimeButtonName = "Respec_ResetAll_Button";
    private const float VerticalOffsetBelowCustomize = 52f;

    private StaffInfoPopup _popup;
    private Button _button;
    private bool _initialized;

    internal static void Ensure(StaffInfoPopup popup)
    {
        if (popup == null)
        {
            return;
        }

        RespecPlugin plugin = RespecPlugin.Instance;
        if (plugin == null || !plugin.IsResetEnabled())
        {
            return;
        }

        ResetSkillsButtonController controller = popup.gameObject.GetComponent<ResetSkillsButtonController>();
        if (controller == null)
        {
            controller = popup.gameObject.AddComponent<ResetSkillsButtonController>();
        }

        controller.Bind(popup);
        controller.RefreshState();
    }

    private void Bind(StaffInfoPopup popup)
    {
        _popup = popup;
    }

    private void EnsureButton()
    {
        if (_initialized && _button != null)
        {
            return;
        }

        if (_popup == null)
        {
            return;
        }

        RemoveLegacyButtonFromLowerLeftHolder();

        Transform existing = _popup.transform.Find(RuntimeButtonName);
        if (existing != null)
        {
            _button = existing.GetComponent<Button>();
            _initialized = _button != null;
            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(OnResetSkillsClick);
            }

            return;
        }

        Button customizeButton = FindCustomizeButton();
        if (customizeButton == null)
        {
            return;
        }

        Transform parent = customizeButton.transform.parent;
        if (parent == null)
        {
            return;
        }

        GameObject buttonObject = new GameObject(RuntimeButtonName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        buttonObject.SetActive(true);
        buttonObject.transform.SetSiblingIndex(customizeButton.transform.GetSiblingIndex() + 1);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        RectTransform customRect = customizeButton.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchorMin = customRect != null ? customRect.anchorMin : new Vector2(0.5f, 0.5f);
            rect.anchorMax = customRect != null ? customRect.anchorMax : new Vector2(0.5f, 0.5f);
            rect.pivot = customRect != null ? customRect.pivot : new Vector2(0.5f, 0.5f);
            rect.sizeDelta = customRect != null ? customRect.sizeDelta : new Vector2(42f, 42f);
            Vector2 basePos = customRect != null ? customRect.anchoredPosition : Vector2.zero;
            rect.anchoredPosition = new Vector2(basePos.x, basePos.y - VerticalOffsetBelowCustomize);
        }

        Image image = buttonObject.GetComponent<Image>();
        Image customizeImage = customizeButton.GetComponent<Image>();
        if (image != null)
        {
            if (customizeImage != null)
            {
                image.sprite = customizeImage.sprite;
                image.type = customizeImage.type;
                image.color = customizeImage.color;
                image.material = customizeImage.material;
                image.pixelsPerUnitMultiplier = customizeImage.pixelsPerUnitMultiplier;
            }
            else
            {
                image.color = Color.white;
            }
        }

        _button = buttonObject.GetComponent<Button>();
        if (_button == null)
        {
            Destroy(buttonObject);
            return;
        }

        Navigation nav = _button.navigation;
        nav.mode = Navigation.Mode.Automatic;
        _button.navigation = nav;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(OnResetSkillsClick);

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        if (textRect != null)
        {
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }

        Text text = textObject.GetComponent<Text>();
        if (text != null)
        {
            text.text = "R";
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = 28;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        _initialized = true;
    }

    private void RefreshState()
    {
        EnsureButton();

        if (_button == null || _popup == null)
        {
            return;
        }

        TavernData.StaffInfo staff = Traverse.Create(_popup).Field<TavernData.StaffInfo>("staffInfo").Value;
        bool canReset = staff != null && GetAppliedPoints(staff) > 0;

        _button.gameObject.SetActive(true);
        _button.interactable = canReset;
    }

    private void OnResetSkillsClick()
    {
        if (_popup == null)
        {
            return;
        }

        RespecPlugin plugin = RespecPlugin.Instance;
        if (plugin == null || !plugin.IsResetEnabled())
        {
            return;
        }

        TavernData.StaffInfo staff = Traverse.Create(_popup).Field<TavernData.StaffInfo>("staffInfo").Value;
        if (staff == null || staff.Stats == null)
        {
            return;
        }

        int pointsToReset = GetAppliedPoints(staff);
        if (pointsToReset <= 0)
        {
            RefreshState();
            return;
        }

        if (!plugin.TryPayResetCost())
        {
            return;
        }

        int movedPoints = 0;
        for (int i = 0; i < staff.Stats.Count; i++)
        {
            TavernData.Stat stat = staff.Stats[i];
            if (stat == null || stat.Points <= 0)
            {
                continue;
            }

            movedPoints += stat.Points;
            stat.Points = 0;
        }

        if (movedPoints > 0)
        {
            staff.FreePoints += movedPoints;
            staff.OnUpdated?.Invoke(false);
        }

        MethodInfo refreshMethod = AccessTools.Method(typeof(StaffInfoPopup), "Refresh");
        refreshMethod?.Invoke(_popup, null);
        RefreshState();
    }

    private static int GetAppliedPoints(TavernData.StaffInfo staff)
    {
        if (staff == null || staff.Stats == null)
        {
            return 0;
        }

        int sum = 0;
        for (int i = 0; i < staff.Stats.Count; i++)
        {
            TavernData.Stat stat = staff.Stats[i];
            if (stat != null && stat.Points > 0)
            {
                sum += stat.Points;
            }
        }

        return sum;
    }

    private void RemoveLegacyButtonFromLowerLeftHolder()
    {
        GameObject holder = Traverse.Create(_popup).Field<GameObject>("lowerLeftButtonsHolder").Value;
        if (holder == null)
        {
            return;
        }

        Transform oldButton = holder.transform.Find(RuntimeButtonName);
        if (oldButton != null)
        {
            Destroy(oldButton.gameObject);
        }
    }

    private Button FindCustomizeButton()
    {
        if (_popup == null)
        {
            return null;
        }

        Button[] buttons = _popup.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            if (button == null)
            {
                continue;
            }

            Button.ButtonClickedEvent onClick = button.onClick;
            if (onClick == null)
            {
                continue;
            }

            int count = onClick.GetPersistentEventCount();
            for (int j = 0; j < count; j++)
            {
                string method = onClick.GetPersistentMethodName(j);
                UnityEngine.Object target = onClick.GetPersistentTarget(j);
                if (method == "OnCustomizeButtonClick" && ReferenceEquals(target, _popup))
                {
                    return button;
                }
            }
        }

        return null;
    }
}

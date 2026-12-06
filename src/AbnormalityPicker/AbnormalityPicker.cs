using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Harmony_Patch
{
    private static AbnormalityPickerWatcher watcher;

    public Harmony_Patch()
    {
        if (watcher == null)
        {
            GameObject host = new GameObject("AbnormalityPickerWatcher");
            UnityEngine.Object.DontDestroyOnLoad(host);
            watcher = host.AddComponent<AbnormalityPickerWatcher>();
        }
    }
}

public sealed class AbnormalityPickerWatcher : MonoBehaviour
{
    private static readonly int OpenState = Animator.StringToHash("Base Layer.UIOpen");
    private static readonly FieldInfo Changing = typeof(CreatureSelect.CreatureSelectUnit).GetField(
        "isChanging", BindingFlags.Instance | BindingFlags.NonPublic);
    private CreatureSelectUI owner;
    private GameObject overlay;

    private void LateUpdate()
    {
        CreatureSelectUI ui = CreatureSelectUI.instance;
        bool visible = GetOpenSlot(ui) != null;
        if (overlay != null && (!visible || owner != ui))
        {
            overlay.SetActive(false);
            Destroy(overlay);
            overlay = null;
        }
        if (visible && overlay == null && owner != ui)
        {
            owner = ui;
            overlay = AbnormalityPickerOverlay.Mount();
        }
        if (!visible)
        {
            owner = null;
        }
    }

    internal static CreatureSelect.CreatureSelectUnit GetOpenSlot(CreatureSelectUI ui)
    {
        if (ui == null || !ui.isActiveAndEnabled || ui.RootObject == null || !ui.IsEnabled ||
            !ui.IsInteractable() || ui.Units == null)
        {
            return null;
        }
        GlobalGameManager game = GlobalGameManager.instance;
        if (game != null && game.loadingScreen != null && game.loadingScreen.isLoading)
        {
            return null;
        }

        // The selection root is active during the preceding transition as well.
        Animator animator = ui.GlobalControlAnim;
        if (animator == null || !animator.isActiveAndEnabled || animator.IsInTransition(0))
        {
            return null;
        }
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.fullPathHash != OpenState || state.normalizedTime < 1f)
        {
            return null;
        }
        foreach (CreatureSelect.CreatureSelectUnit unit in ui.Units)
        {
            if (unit != null && unit.isActiveAndEnabled &&
                unit.CreatureID != CreatureSelect.CreatureSelectUnit.EmptyId &&
                (Changing == null || !(bool)Changing.GetValue(unit)))
            {
                return unit;
            }
        }
        return null;
    }
}

public sealed partial class AbnormalityPickerOverlay : MonoBehaviour
{
    private const int Columns = 4;
    private const int RowsPerPage = 3;
    private const int PageSize = Columns * RowsPerPage;
    private static readonly Color Gold = new Color32(242, 200, 100, 255);
    private static readonly Color Muted = new Color32(173, 179, 181, 255);

    private readonly List<GameObject> rows = new List<GameObject>();
    private readonly List<AbnormalityEntry> entries = new List<AbnormalityEntry>();
    private readonly List<AbnormalityEntry> visibleEntries = new List<AbnormalityEntry>();

    private Font font;
    private GameObject panel;
    private RectTransform listRoot;
    private Image detailPortrait;
    private Text detailCode;
    private Text detailName;
    private Text detailIntro;
    private ScrollRect detailScroll;
    private Text stockCaption;
    private RectTransform[] stockDoors;
    private static readonly FieldInfo SlotType = typeof(CreatureSelect.CreatureSelectUnit)
        .GetField("metaInfo", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
    private CreatureSelect.CreatureSelectUnit hoveredSlot;
    private float hoverStart;
    private InputField searchField;
    private Text statusText;
    private Button previousButton;
    private Button nextButton;
    private Button nativeTab;
    private Button modTab;
    private AbnormalityCardButton selectedCard;
    private int page;
    private int nativeCount;
    private int modCount;
    private bool showMods;
    private string search = string.Empty;

    internal static GameObject Mount()
    {
        EnsureEventSystem();

        GameObject root = new GameObject(
            "AbnormalityPickerOverlay",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        try
        {
            root.AddComponent<AbnormalityPickerOverlay>().Build();
            return root;
        }
        catch
        {
            root.SetActive(false);
            Destroy(root);
            throw;
        }
    }

    private static void EnsureEventSystem()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject(
            "AbnormalityPickerEventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.EventSystems.StandaloneInputModule));
        UnityEngine.Object.DontDestroyOnLoad(eventSystem);
    }

    private void Build()
    {
        font = CreateFont();
        BuildStockCaption();

        Button toggle = CreateButton(
            "AbnormalityPickerToggle",
            transform,
            "异想体库",
            TogglePanel);
        RectTransform toggleRect = toggle.GetComponent<RectTransform>();
        toggleRect.anchorMin = new Vector2(1.0f, 1.0f);
        toggleRect.anchorMax = new Vector2(1.0f, 1.0f);
        toggleRect.pivot = new Vector2(1.0f, 1.0f);
        toggleRect.anchoredPosition = new Vector2(-24.0f, -24.0f);
        toggleRect.sizeDelta = new Vector2(180.0f, 46.0f);

        panel = CreatePanel("AbnormalityPickerPanel", transform);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        Stretch(panelRect, 0, 0, 0, 0);
        panel.GetComponent<Image>().color = new Color32(17, 19, 21, 255);

        Text title = CreateText("Title", panel.transform, "异想体图鉴", 40, FontStyle.Bold);
        title.color = Gold;
        title.alignment = TextAnchor.MiddleLeft;
        SetTopRect(title.rectTransform, 46, -15, 270, 66);

        nativeTab = CreateButton(
            "NativeTab",
            panel.transform,
            "原生异想体",
            delegate { SelectCategory(false); });
        SetTopRect(nativeTab.GetComponent<RectTransform>(), 340, -26, 256, 46);

        modTab = CreateButton(
            "ModTab",
            panel.transform,
            "Mod 异想体",
            delegate { SelectCategory(true); });
        SetTopRect(modTab.GetComponent<RectTransform>(), 606, -26, 256, 46);

        Button close = CreateButton("Close", panel.transform, "关闭", TogglePanel);
        RectTransform closeRect = close.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1.0f, 1.0f);
        closeRect.anchorMax = new Vector2(1.0f, 1.0f);
        closeRect.pivot = new Vector2(1.0f, 1.0f);
        closeRect.anchoredPosition = new Vector2(-46, -26);
        closeRect.sizeDelta = new Vector2(100, 46);

        searchField = CreateInputField(panel.transform, "搜索名称、编号、风险或来源");
        RectTransform searchRect = searchField.GetComponent<RectTransform>();
        searchRect.anchorMin = searchRect.anchorMax = searchRect.pivot = Vector2.one;
        searchRect.anchoredPosition = new Vector2(-164, -26);
        searchRect.sizeDelta = new Vector2(420, 46);
        searchField.onValueChanged.AddListener(OnSearchChanged);

        Image rule = CreatePanel("Divider", panel.transform).GetComponent<Image>();
        rule.color = Gold;
        rule.raycastTarget = false;
        rule.rectTransform.anchorMin = new Vector2(0, 1);
        rule.rectTransform.anchorMax = Vector2.one;
        rule.rectTransform.offsetMin = new Vector2(46, -94);
        rule.rectTransform.offsetMax = new Vector2(-46, -92);

        RectTransform body = CreateRect("Body", panel.transform);
        Stretch(body, 38, 38, 108, 18);
        RectTransform detail = CreatePanel("Detail", body).GetComponent<RectTransform>();
        Stretch(detail, 0, 6, 0, 0);
        detail.anchorMax = new Vector2(0.3f, 1);
        detail.GetComponent<Image>().color = new Color32(30, 33, 35, 255);
        BuildDetail(detail);
        RectTransform directory = CreateRect("Directory", body);
        Stretch(directory, 6, 0, 0, 0);
        directory.anchorMin = new Vector2(0.3f, 0);
        listRoot = CreateRect("List", directory);
        Stretch(listRoot, 0, 0, 0, 64);

        previousButton = CreateButton("Previous", directory, "上一页", PreviousPage);
        RectTransform previousRect = previousButton.GetComponent<RectTransform>();
        SetBottomRect(previousRect, 8, 0, 120, 44, false);

        nextButton = CreateButton("Next", directory, "下一页", NextPage);
        RectTransform nextRect = nextButton.GetComponent<RectTransform>();
        SetBottomRect(nextRect, 8, 0, 120, 44, true);

        statusText = CreateText("Status", directory, string.Empty, 18, FontStyle.Normal);
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = new Color(0.78f, 0.82f, 0.86f, 1.0f);
        RectTransform statusRect = statusText.rectTransform;
        statusRect.anchorMin = new Vector2(0.0f, 0.0f);
        statusRect.anchorMax = new Vector2(1.0f, 0.0f);
        statusRect.pivot = new Vector2(0.5f, 0.0f);
        statusRect.offsetMin = new Vector2(136, 0);
        statusRect.offsetMax = new Vector2(-136, 44);

        panel.SetActive(false);
    }

    private void BuildDetail(RectTransform detail)
    {
        detailPortrait = CreatePanel("DetailPortrait", detail).GetComponent<Image>();
        detailPortrait.raycastTarget = false;
        detailPortrait.preserveAspect = true;
        Stretch(detailPortrait.rectTransform, 24, 24, 24, 12);
        detailPortrait.rectTransform.anchorMin = new Vector2(0, 0.54f);

        RectTransform textArea = CreateRect("DetailsText", detail);
        Stretch(textArea, 26, 26, 0, 82);
        textArea.anchorMax = new Vector2(1, 0.54f);
        detailCode = CreateText("DetailCode", textArea, "", 21, FontStyle.Normal);
        detailCode.color = Gold;
        detailName = CreateText("DetailName", textArea, "", 34, FontStyle.Bold);
        detailName.supportRichText = false;
        detailName.resizeTextForBestFit = true;
        detailName.resizeTextMinSize = 18;
        detailName.resizeTextMaxSize = 34;
        foreach (Text line in new[] { detailCode, detailName })
        {
            line.rectTransform.anchorMin = Vector2.up;
            line.rectTransform.anchorMax = Vector2.one;
            line.alignment = TextAnchor.MiddleLeft;
        }
        detailCode.rectTransform.offsetMin = new Vector2(0, -36);
        detailCode.rectTransform.offsetMax = Vector2.zero;
        detailName.rectTransform.offsetMin = new Vector2(0, -100);
        detailName.rectTransform.offsetMax = new Vector2(0, -36);

        Image viewport = CreatePanel("IntroViewport", textArea).GetComponent<Image>();
        Stretch(viewport.rectTransform, 0, 0, 112, 0);
        viewport.color = Color.clear;
        viewport.gameObject.AddComponent<RectMask2D>();
        detailScroll = viewport.gameObject.AddComponent<ScrollRect>();
        detailScroll.viewport = viewport.rectTransform;
        detailScroll.horizontal = false;
        detailScroll.movementType = ScrollRect.MovementType.Clamped;
        detailScroll.scrollSensitivity = 34;
        detailIntro = CreateText("DetailIntro", viewport.transform, "", 25, FontStyle.Normal);
        detailIntro.alignment = TextAnchor.UpperLeft;
        detailIntro.horizontalOverflow = HorizontalWrapMode.Wrap;
        detailIntro.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform content = detailIntro.rectTransform;
        content.anchorMin = Vector2.up;
        content.anchorMax = Vector2.one;
        content.pivot = Vector2.up;
        content.offsetMin = content.offsetMax = Vector2.zero;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        detailScroll.content = content;
        BuildReplacementButton(detail);
    }

    private void BuildStockCaption()
    {
        Image background = CreatePanel("StockIntroFallback", transform).GetComponent<Image>();
        background.raycastTarget = false;
        background.color = new Color32(18, 10, 10, 246);
        RectTransform rect = background.rectTransform;
        rect.anchorMin = new Vector2(0.24f, 0.025f);
        rect.anchorMax = new Vector2(0.76f, 0.15f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        stockCaption = CreateText("Caption", rect, "", 29, FontStyle.Normal);
        stockCaption.color = new Color32(248, 106, 93, 255);
        stockCaption.alignment = TextAnchor.MiddleCenter;
        stockCaption.resizeTextForBestFit = true;
        stockCaption.resizeTextMinSize = 16;
        stockCaption.resizeTextMaxSize = 29;
        Stretch(stockCaption.rectTransform, 14, 14, 5, 5);
        background.gameObject.SetActive(false);
        var slots = CreatureSelectUI.instance.Units;
        stockDoors = new RectTransform[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            if (slot == null) continue;
            // Use the game's clickable door, including when another graphic intercepts pointer enter.
            var trigger = slot.GetComponentInChildren<EventTrigger>(true);
            stockDoors[i] = trigger != null ? trigger.transform as RectTransform : slot.transform as RectTransform;
        }
    }

    private void LateUpdate()
    {
        UpdateStockHover(Input.mousePosition);
    }

    private void ClearStockHover()
    {
        hoveredSlot = null;
        stockCaption.transform.parent.gameObject.SetActive(false);
    }

    private void UpdateStockHover(Vector2 pointer)
    {
        CreatureSelectUI ui = CreatureSelectUI.instance;
        if (panel.activeSelf || ui == null || !ui.IsInteractable()) return;
        CreatureSelect.CreatureSelectUnit slot = null;
        for (int i = 0; i < stockDoors.Length && i < ui.Units.Length; i++)
        {
            var door = stockDoors[i];
            var candidate = ui.Units[i];
            if (door == null || !door.gameObject.activeInHierarchy || candidate == null ||
                !candidate.isActiveAndEnabled || candidate.CreatureID == CreatureSelect.CreatureSelectUnit.EmptyId) continue;
            var canvas = door.GetComponentInParent<Canvas>();
            if (canvas != null && RectTransformUtility.RectangleContainsScreenPoint(door, pointer,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera))
            {
                slot = candidate;
                break;
            }
        }
        if (slot != hoveredSlot)
        {
            ClearStockHover();
            hoveredSlot = slot;
            hoverStart = Time.unscaledTime;
        }
        // Let the game's own caption finish fading in.
        if (slot == null || Time.unscaledTime - hoverStart < 0.35f) return;
        // GetText can be patched by other mods. Read the bound definition, including its package identity.
        CreatureTypeInfo info = SlotType == null ? CreatureTypeList.instance.GetData(slot.CreatureID) :
            (CreatureTypeInfo)SlotType.GetValue(slot);
        string intro = info == null ? null : info.openText;
        if (string.IsNullOrEmpty(intro) || intro.Trim().Length == 0) intro = "暂无简介";
        Text stock = ui.TextBoxText;
        bool visible = stock != null && stock.isActiveAndEnabled && stock.text == intro &&
            stock.font != null && stock.cachedTextGenerator.vertexCount > 4 && stock.color.a > 0.01f &&
            stock.canvas != null && stock.canvas.isActiveAndEnabled &&
            !stock.canvasRenderer.cull && stock.canvasRenderer.GetAlpha() > 0.01f;
        if (visible)
        {
            for (Transform node = stock.transform; node != null; node = node.parent)
            {
                CanvasGroup group = node.GetComponent<CanvasGroup>();
                if (group == null) continue;
                if (group.alpha < 0.02f) visible = false;
                if (!visible || group.ignoreParentGroups) break;
            }
        }
        GameObject fallback = stockCaption.transform.parent.gameObject;
        if (!visible && stockCaption.text != intro) stockCaption.text = intro;
        if (fallback.activeSelf == visible) fallback.SetActive(!visible);
    }

    private void Preview(AbnormalityEntry entry, Sprite portrait)
    {
        detailPortrait.sprite = portrait;
        detailPortrait.enabled = portrait != null;
        detailCode.text = entry == null ? "" : (string.IsNullOrEmpty(entry.Code) ? "#" + entry.NumericId : entry.Code);
        detailName.text = entry == null ? "" : entry.DisplayName;
        string intro = entry == null ? null : entry.TypeInfo.openText;
        detailIntro.text = entry == null ? "" : (string.IsNullOrEmpty(intro) || intro.Trim().Length == 0 ? "暂无简介" : intro.Trim());
        detailScroll.StopMovement();
        detailScroll.content.anchoredPosition = Vector2.zero;
    }

    private void SelectCategory(bool mods)
    {
        if (showMods == mods)
        {
            return;
        }

        showMods = mods;
        page = 0;
        UpdateCategoryTabs();
        RefreshRows();
    }

    private void UpdateCategoryTabs()
    {
        UpdateCategoryTab(nativeTab, !showMods, "原生异想体");
        UpdateCategoryTab(modTab, showMods, "Mod 异想体");
    }

    private static void UpdateCategoryTab(Button tab, bool selected, string label)
    {
        if (tab == null)
        {
            return;
        }

        ColorBlock colors = tab.colors;
        colors.normalColor = selected
            ? new Color32(91, 72, 40, 255)
            : new Color32(40, 43, 46, 255);
        colors.highlightedColor = selected
            ? new Color32(112, 88, 48, 255)
            : new Color32(70, 73, 76, 255);
        colors.pressedColor = new Color32(125, 98, 52, 255);
        tab.colors = colors;

        Text text = tab.transform.Find("Label").GetComponent<Text>();
        text.fontSize = 26;
        text.fontStyle = FontStyle.Bold;
        text.text = selected ? label + " · 当前" : label;
        text.color = selected ? Gold : (Color)new Color32(205, 209, 212, 255);
    }

    private void TogglePanel()
    {
        if (panel == null)
        {
            return;
        }

        bool open = !panel.activeSelf;
        CloseReplacementDialog();
        ClearStockHover();
        panel.SetActive(open);
        if (open)
        {
            page = 0;
            ReloadCatalog();
        }
        else ClearRows();
    }

    private void ReloadCatalog()
    {
        try
        {
            entries.Clear();
            entries.AddRange(AbnormalityCatalog.Load());
            entries.Sort(CompareEntries);
            nativeCount = 0;
            modCount = 0;
            for (int index = 0; index < entries.Count; index++)
            {
                if (entries[index].IsMod)
                {
                    modCount++;
                }
                else
                {
                    nativeCount++;
                }
            }
            UpdateCategoryTabs();
            RefreshRows();
        }
        catch (Exception exception)
        {
            entries.Clear();
            visibleEntries.Clear();
            nativeCount = 0;
            modCount = 0;
            ClearRows();
            UpdateCategoryTabs();
            SetStatus("读取异想体库失败，详见输出日志");
            Debug.LogError("[AbnormalityPicker] Catalog load failed: " + exception);
        }
    }

    private static int CompareEntries(AbnormalityEntry left, AbnormalityEntry right)
    {
        int source = string.Compare(
            left.Source,
            right.Source,
            StringComparison.OrdinalIgnoreCase);
        if (source != 0)
        {
            return source;
        }

        return string.Compare(
            left.DisplayName,
            right.DisplayName,
            StringComparison.OrdinalIgnoreCase);
    }

    private void OnSearchChanged(string value)
    {
        search = value == null ? string.Empty : value.Trim();
        page = 0;
        RefreshRows();
    }

    private void PreviousPage()
    {
        if (page > 0)
        {
            page--;
            RefreshRows();
        }
    }

    private void NextPage()
    {
        int pageCount = GetPageCount();
        if (page + 1 < pageCount)
        {
            page++;
            RefreshRows();
        }
    }

    private int GetPageCount()
    {
        int count = GetFilteredEntries().Count;
        return Math.Max(1, (count + PageSize - 1) / PageSize);
    }

    private List<AbnormalityEntry> GetFilteredEntries()
    {
        visibleEntries.Clear();
        for (int index = 0; index < entries.Count; index++)
        {
            AbnormalityEntry entry = entries[index];
            if (entry.IsMod == showMods && (search.Length == 0 || entry.Matches(search)))
            {
                visibleEntries.Add(entry);
            }
        }

        return visibleEntries;
    }

    private void RefreshRows()
    {
        var selectedType = selectedCard == null ? null : selectedCard.Entry.TypeInfo;
        ClearRows();

        List<AbnormalityEntry> filtered = GetFilteredEntries();
        int pageCount = Math.Max(1, (filtered.Count + PageSize - 1) / PageSize);
        if (page >= pageCount)
        {
            page = pageCount - 1;
        }

        int start = page * PageSize;
        int end = Math.Min(start + PageSize, filtered.Count);
        for (int index = start; index < end; index++)
        {
            AbnormalityEntry entry = filtered[index];
            rows.Add(CreateCard(entry, index, index - start, entry.TypeInfo == selectedType));
        }

        if (filtered.Count == 0)
        {
            Text empty = CreateText(
                "Empty",
                listRoot,
                "当前分类没有匹配的异想体",
                20,
                FontStyle.Normal);
            empty.alignment = TextAnchor.MiddleCenter;
            Stretch(empty.rectTransform, 0, 0, 0, 0);
            rows.Add(empty.gameObject);
        }

        previousButton.interactable = page > 0;
        nextButton.interactable = page + 1 < pageCount;
        SetStatus(
            "单击选中 · 双击抽取　|　" + (showMods ? "Mod 异想体" : "原生异想体") +
            "  ·  第 " + (page + 1) + " / " + pageCount + " 页  ·  匹配 " +
            filtered.Count + " / " + (showMods ? modCount : nativeCount) + " 个异想体");
    }

    private GameObject CreateCard(AbnormalityEntry entry, int index, int slot, bool restoreSelection)
    {
        var card = (AbnormalityCardButton)CreateButton("Entry_" + index, listRoot,
            string.IsNullOrEmpty(entry.DisplayName) ? "#" + entry.NumericId : entry.DisplayName,
            null, typeof(AbnormalityCardButton));
        RectTransform rect = card.GetComponent<RectTransform>();
        int column = slot % Columns;
        int row = slot / Columns;
        rect.anchorMin = new Vector2((float)column / Columns, 1f - (row + 1f) / RowsPerPage);
        rect.anchorMax = new Vector2((column + 1f) / Columns, 1f - (float)row / RowsPerPage);
        rect.offsetMin = new Vector2(8, 8);
        rect.offsetMax = new Vector2(-8, -8);

        card.image.color = Color.white;
        ColorBlock colors = card.colors;
        colors.normalColor = new Color32(40, 43, 46, 255);
        colors.highlightedColor = new Color32(83, 74, 52, 255);
        colors.pressedColor = new Color32(107, 85, 44, 255);
        card.colors = colors;

        Text label = card.transform.Find("Label").GetComponent<Text>();
        label.supportRichText = false;
        label.fontStyle = FontStyle.Bold;
        label.fontSize = 24;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 16;
        label.resizeTextMaxSize = 24;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.right;
        label.rectTransform.offsetMin = new Vector2(8, 27);
        label.rectTransform.offsetMax = new Vector2(-8, 64);

        Text metadata = CreateText("Metadata", rect, entry.Risk + "   " + entry.Code, 16, FontStyle.Normal);
        metadata.color = Muted;
        metadata.alignment = TextAnchor.MiddleCenter;
        metadata.rectTransform.anchorMin = Vector2.zero;
        metadata.rectTransform.anchorMax = Vector2.right;
        metadata.rectTransform.offsetMin = new Vector2(6, 4);
        metadata.rectTransform.offsetMax = new Vector2(-6, 28);

        Image mount = CreatePanel("PhotoMount", rect).GetComponent<Image>();
        mount.color = new Color32(25, 27, 29, 255);
        mount.raycastTarget = false;
        Stretch(mount.rectTransform, 5, 5, 5, 66);
        Image portrait = CreatePanel("Portrait", rect).GetComponent<Image>();
        portrait.raycastTarget = false;
        portrait.preserveAspect = true;
        portrait.sprite = AbnormalityPortraits.Get(entry);
        portrait.enabled = portrait.sprite != null;
        card.Entry = entry;
        card.Portrait = portrait.sprite;
        card.ShowPreview = delegate { if (selectedCard == null) Preview(entry, card.Portrait); };
        card.onClick.AddListener(delegate { PinCard(card); });
        card.Confirm = delegate { if (selectedCard == card) SelectEntry(entry); };
        Stretch(portrait.rectTransform, 9, 9, 9, 70);
        if (!portrait.enabled)
        {
            Text placeholder = CreateText("NoPortrait", mount.transform, "暂无肖像", 19, FontStyle.Normal);
            placeholder.alignment = TextAnchor.MiddleCenter;
            placeholder.color = Muted;
            Stretch(placeholder.rectTransform, 0, 0, 0, 0);
        }
        if (entry.InFacility)
        {
            Image badge = CreatePanel("InFacilityBadge", rect).GetComponent<Image>();
            badge.color = new Color32(26, 62, 53, 255);
            badge.raycastTarget = false;
            SetTopRect(badge.rectTransform, 8, -8, 130, 34);
            Text caption = CreateText("InFacilityText", badge.transform, "场上已存在", 21, FontStyle.Bold);
            caption.alignment = TextAnchor.MiddleCenter;
            caption.color = new Color32(215, 251, 228, 255);
            Stretch(caption.rectTransform, 4, 4, 0, 0);
        }
        var marker = CreatePanel("SelectedMarker", rect).GetComponent<Image>();
        marker.raycastTarget = false;
        marker.color = Gold;
        var markerRect = marker.rectTransform;
        markerRect.anchorMin = markerRect.anchorMax = markerRect.pivot = Vector2.one;
        markerRect.anchoredPosition = new Vector2(-8, -8);
        markerRect.sizeDelta = new Vector2(90, 34);
        Text selectedLabel = CreateText("SelectedText", markerRect, "已选中", 21, FontStyle.Bold);
        selectedLabel.alignment = TextAnchor.MiddleCenter;
        selectedLabel.color = new Color32(38, 31, 17, 255);
        Stretch(selectedLabel.rectTransform, 2, 2, 0, 0);
        card.Marker = marker.gameObject;
        card.Marker.SetActive(false);
        if (restoreSelection) PinCard(card);
        else if (slot == 0) Preview(entry, card.Portrait);
        return card.gameObject;
    }

    private void PinCard(AbnormalityCardButton card)
    {
        if (selectedCard != null && selectedCard != card) selectedCard.Marker.SetActive(false);
        selectedCard = card;
        card.Marker.SetActive(true);
        replacementButton.interactable = true;
        Preview(card.Entry, card.Portrait);
    }

    private void ClearRows()
    {
        selectedCard = null;
        replacementButton.interactable = false;
        Preview(null, null);
        for (int index = rows.Count - 1; index >= 0; index--)
        {
            if (rows[index] != null)
            {
                rows[index].SetActive(false);
                UnityEngine.Object.Destroy(rows[index]);
            }
        }

        rows.Clear();
    }

    private void SelectEntry(AbnormalityEntry entry)
    {
        try
        {
            CreatureSelectUI ui = CreatureSelectUI.instance;
            CreatureSelect.CreatureSelectUnit unit = AbnormalityPickerWatcher.GetOpenSlot(ui);
            if (unit == null)
            {
                return;
            }
            if (!AbnormalityCatalog.IsExtractable(entry))
            {
                ReloadCatalog();
                SetStatus("该条目已不在可抽取列表中，请重新选择");
                return;
            }

            if (entry.PackageId == null)
            {
                unit.Init(entry.NumericId);
            }
            else
            {
                AbnormalityCatalog.InitWithPackageId.Invoke(unit, new object[] { entry.PackageId });
            }
            unit.OnPointerClick();
            if (ui.IsInteractable())
            {
                SetStatus("游戏尚未接受这次选择，请等待抽取动画结束");
                return;
            }
            Debug.Log(
                "[AbnormalityPicker] Selected " + entry.DisplayName +
                " (" + entry.Source + ", id=" + entry.NumericId +
                ", day=" + (PlayerModel.instance.GetDay() + 1) + ")");

            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
        catch (Exception exception)
        {
            SetStatus("选择失败：" + exception.Message);
            Debug.LogError("[AbnormalityPicker] Selection failed: " + exception);
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }

    private static Font catalogFont;

    private static Font CreateFont()
    {
        if (catalogFont != null)
        {
            return catalogFont;
        }

        // Scene fonts can be subsetted to the characters used in the base game.
        string[] families = { "Microsoft YaHei", "Microsoft JhengHei", "SimHei", "Noto Sans CJK SC", "PingFang SC", "Arial" };
        Font systemFont = Font.CreateDynamicFontFromOSFont(families, 20);
        if (systemFont != null && systemFont.HasCharacter('想'))
        {
            catalogFont = systemFont;
            return catalogFont;
        }

        Text[] sceneTexts = Resources.FindObjectsOfTypeAll<Text>();
        for (int index = 0; index < sceneTexts.Length; index++)
        {
            Text sceneText = sceneTexts[index];
            if (sceneText != null && sceneText.font != null && sceneText.isActiveAndEnabled)
            {
                return sceneText.font;
            }
        }

        Font[] loadedFonts = Resources.FindObjectsOfTypeAll<Font>();
        for (int index = 0; index < loadedFonts.Length; index++)
        {
            if (loadedFonts[index] != null)
            {
                return loadedFonts[index];
            }
        }

        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private GameObject CreatePanel(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }

    private Button CreateButton(
        string name,
        Transform parent,
        string label,
        UnityEngine.Events.UnityAction onClick,
        Type buttonType = null)
    {
        GameObject gameObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image),
            buttonType ?? typeof(Button));
        gameObject.transform.SetParent(parent, false);

        Image image = gameObject.GetComponent<Image>();
        image.color = new Color(0.18f, 0.21f, 0.26f, 1.0f);

        Button button = gameObject.GetComponent<Button>();
        button.targetGraphic = image;
        if (onClick != null) button.onClick.AddListener(onClick);

        Text text = CreateText("Label", gameObject.transform, label, 19, FontStyle.Normal);
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.95f, 0.96f, 0.98f, 1.0f);
        Stretch(text.rectTransform, 10.0f, 10.0f, 3.0f, 3.0f);

        return button;
    }

    private InputField CreateInputField(Transform parent, string placeholderText)
    {
        GameObject gameObject = new GameObject(
            "Search",
            typeof(RectTransform),
            typeof(Image),
            typeof(InputField));
        gameObject.transform.SetParent(parent, false);

        Image image = gameObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.14f, 0.17f, 1.0f);

        InputField input = gameObject.GetComponent<InputField>();
        input.targetGraphic = image;
        input.lineType = InputField.LineType.SingleLine;
        input.characterLimit = 80;
        input.customCaretColor = true;
        input.caretColor = new Color(1.0f, 0.84f, 0.35f, 1.0f);

        Text text = CreateText("Text", gameObject.transform, string.Empty, 19, FontStyle.Normal);
        text.supportRichText = false;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = new Color(0.96f, 0.97f, 0.98f, 1.0f);
        Stretch(text.rectTransform, 14.0f, 14.0f, 4.0f, 4.0f);

        Text placeholder = CreateText(
            "Placeholder",
            gameObject.transform,
            placeholderText,
            19,
            FontStyle.Normal);
        placeholder.supportRichText = false;
        placeholder.alignment = TextAnchor.MiddleLeft;
        placeholder.color = new Color(0.55f, 0.6f, 0.66f, 1.0f);
        Stretch(placeholder.rectTransform, 14.0f, 14.0f, 4.0f, 4.0f);

        input.textComponent = text;
        input.placeholder = placeholder;
        return input;
    }

    private Text CreateText(
        string name,
        Transform parent,
        string value,
        int size,
        FontStyle style)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        gameObject.transform.SetParent(parent, false);

        Text text = gameObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = style;
        text.text = value;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.transform.SetParent(parent, false);
        return gameObject.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static void SetTopRect(
        RectTransform rect,
        float left,
        float top,
        float width,
        float height)
    {
        rect.anchorMin = new Vector2(0.0f, 1.0f);
        rect.anchorMax = new Vector2(0.0f, 1.0f);
        rect.pivot = new Vector2(0.0f, 1.0f);
        rect.anchoredPosition = new Vector2(left, top);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void SetBottomRect(
        RectTransform rect,
        float horizontal,
        float bottom,
        float width,
        float height,
        bool right)
    {
        rect.anchorMin = new Vector2(right ? 1.0f : 0.0f, 0.0f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(right ? 1.0f : 0.0f, 0.0f);
        rect.anchoredPosition = new Vector2(right ? -horizontal : horizontal, bottom);
        rect.sizeDelta = new Vector2(width, height);
    }
}

public sealed class AbnormalityCardButton : Button
{
    internal AbnormalityEntry Entry;
    internal Sprite Portrait;
    internal GameObject Marker;
    internal Action ShowPreview;
    internal Action Confirm;

    public override void OnPointerEnter(PointerEventData eventData)
    {
        base.OnPointerEnter(eventData);
        if (IsInteractable() && ShowPreview != null) ShowPreview();
    }

    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        if (IsInteractable() && ShowPreview != null) ShowPreview();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!IsActive() || !IsInteractable() || eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.clickCount == 2 && Marker.activeSelf) Confirm();
        else base.OnPointerClick(eventData);
    }

    public override void OnSubmit(BaseEventData eventData)
    {
        if (!IsActive() || !IsInteractable()) return;
        if (Marker.activeSelf) Confirm();
        else base.OnSubmit(eventData);
    }
}

internal sealed class AbnormalityEntry
{
    public CreatureTypeInfo TypeInfo;
    public object PackageId;
    public long NumericId;
    public string DisplayName;
    public string Risk;
    public string Code;
    public string Source;
    public bool IsMod;
    public bool InFacility;

    public bool Matches(string query)
    {
        return Contains(DisplayName, query) ||
            Contains(Risk, query) ||
            Contains(Code, query) ||
            Contains(Source, query) ||
            Contains(NumericId.ToString(), query);
    }

    private static bool Contains(string value, string query)
    {
        return value != null &&
            value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}

internal static class AbnormalityCatalog
{
    private static readonly Regex NameFormatting = new Regex(
        @"</?(?:color|size|b|i)(?:=[^>]*)?>", RegexOptions.IgnoreCase);

    // BaseMod 5 uses numeric IDs. Mod Manager builds can also qualify an ID by package.
    private static readonly PropertyInfo PackageId = typeof(CreatureTypeInfo).GetProperty("LcId");
    internal static readonly MethodInfo InitWithPackageId = PackageId == null ? null :
        typeof(CreatureSelect.CreatureSelectUnit).GetMethod("Init_Mod", new Type[] { PackageId.PropertyType });
    private static readonly MethodInfo ReadPackagePool = typeof(CreatureGenerateInfo).GetMethod(
        "GetAll_Mod", new Type[] { typeof(bool) });
    private static readonly MethodInfo ResolvePackageId = PackageId == null ? null :
        typeof(CreatureTypeList).GetMethod("GetData_Mod", new Type[] { PackageId.PropertyType });
    private static readonly FieldInfo PackageName = PackageId == null ? null :
        PackageId.PropertyType.GetField("packageId");

    private static System.Collections.IList GetPackagePool()
    {
        return (System.Collections.IList)ReadPackagePool.Invoke(null, new object[] { false });
    }

    private static bool HasSelectionData(CreatureTypeInfo info)
    {
        return info != null && info.dataTable != null && info.dataTable.GetList("codeNo") != null;
    }

    internal static bool IsExtractable(AbnormalityEntry entry)
    {
        if (!HasSelectionData(entry.TypeInfo))
        {
            return false;
        }
        return entry.PackageId == null
            ? Array.IndexOf(CreatureGenerateInfo.GetAll(false), entry.NumericId) >= 0
            : GetPackagePool().Contains(entry.PackageId);
    }

    public static List<AbnormalityEntry> Load()
    {
        CreatureTypeList typeList = CreatureTypeList.instance;
        if (typeList == null)
        {
            throw new InvalidOperationException("CreatureTypeList.instance 为空");
        }

        List<AbnormalityEntry> result = new List<AbnormalityEntry>();
        Dictionary<CreatureTypeInfo, AbnormalityEntry> seen = new Dictionary<CreatureTypeInfo, AbnormalityEntry>();
        Dictionary<long, string> sources = ReadModSources(Application.dataPath,
            Add_On.instance == null ? null : Add_On.instance.DirList);
        // The loader applies the base pool and active mods' additions/removals here.
        // Passing false includes tool abnormalities and bypasses the daily three-card roll.
        foreach (long id in CreatureGenerateInfo.GetAll(false))
        {
            AddEntry(result, seen, sources, typeList.GetData(id), null, null);
        }

        if (InitWithPackageId != null)
        {
            if (ReadPackagePool == null || ResolvePackageId == null || PackageName == null)
            {
                throw new InvalidOperationException("无法读取此版本的 Mod 抽取池");
            }
            foreach (object id in GetPackagePool())
            {
                if (id == null) continue;
                string source = (string)PackageName.GetValue(id);
                CreatureTypeInfo info = (CreatureTypeInfo)ResolvePackageId.Invoke(typeList, new object[] { id });
                AddEntry(result, seen, sources, info, id, source);
            }
        }

        // The roster and extraction pool share the loaded type definitions, including package-specific ones.
        CreatureManager facility = CreatureManager.instance;
        if (facility != null)
        {
            foreach (CreatureModel model in facility.GetCreatureList())
            {
                AbnormalityEntry entry;
                if (model != null && model.metaInfo != null && seen.TryGetValue(model.metaInfo, out entry))
                {
                    entry.InFacility = true;
                }
            }
        }
        return result;
    }

    private static void AddEntry(
        List<AbnormalityEntry> result,
        Dictionary<CreatureTypeInfo, AbnormalityEntry> seen,
        Dictionary<long, string> sources,
        CreatureTypeInfo info,
        object packageId,
        string packageName)
    {
        if (!HasSelectionData(info))
        {
            return;
        }

        bool qualified = !string.IsNullOrEmpty(packageName);
        AbnormalityEntry entry;
        if (seen.TryGetValue(info, out entry))
        {
            // Both pools can return this object. Select it with its loader-assigned package ID.
            if (qualified)
            {
                entry.PackageId = packageId;
                entry.Source = packageName;
                entry.IsMod = true;
            }
            return;
        }

        entry = new AbnormalityEntry();
        seen.Add(info, entry);
        entry.TypeInfo = info;
        entry.PackageId = packageId;
        entry.NumericId = info.id;
        entry.Risk = info.riskLevelForce;
        entry.Code = info.codeId;
        entry.DisplayName = NameOf(info);
        string source = packageName;
        entry.IsMod = qualified || sources.TryGetValue(info.id, out source);
        entry.Source = entry.IsMod ? source : "本体";
        result.Add(entry);
    }

    internal static string NameOf(CreatureTypeInfo info)
    {
        string name = NameFormatting.Replace(info.name ?? string.Empty, string.Empty);
        return string.IsNullOrEmpty(name) ? info.script : name;
    }

    private static Dictionary<long, string> ReadModSources(string dataPath, IEnumerable<DirectoryInfo> loadedMods)
    {
        Dictionary<long, string> sources = new Dictionary<long, string>();
        HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (loadedMods != null)
        {
            foreach (DirectoryInfo mod in loadedMods)
            {
                ReadModDirectory(mod, visited, sources);
            }
        }

        // Unity resolves the data directory for the running copy, including custom Steam libraries.
        DirectoryInfo installed = new DirectoryInfo(Path.Combine(dataPath, "BaseMods"));
        try
        {
            if (installed.Exists)
            {
                foreach (DirectoryInfo mod in installed.GetDirectories())
                {
                    ReadModDirectory(mod, visited, sources);
                }
            }
        }
        catch (IOException error) { WarnSource(installed.FullName, error); }
        catch (UnauthorizedAccessException error) { WarnSource(installed.FullName, error); }

        string baseList = Path.Combine(Path.Combine(Path.Combine(dataPath, "Managed"), "BaseMod"), "BaseList.txt");
        if (File.Exists(baseList))
        {
            // A packaged mod can reuse a native number. File-based matches only identify legacy IDs.
            ReadCreatureIds(baseList, delegate(long id) { sources.Remove(id); });
        }
        return sources;
    }

    private static void ReadModDirectory(DirectoryInfo mod, HashSet<string> visited, Dictionary<long, string> sources)
    {
        if (mod == null || !visited.Add(mod.FullName))
        {
            return;
        }
        DirectoryInfo list = new DirectoryInfo(Path.Combine(Path.Combine(mod.FullName, "Creature"), "CreatureList"));
        try
        {
            if (!list.Exists)
            {
                return;
            }
            foreach (FileInfo file in list.GetFiles())
            {
                if (string.Equals(file.Extension, ".txt", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(file.Extension, ".xml", StringComparison.OrdinalIgnoreCase))
                {
                    ReadCreatureIds(file.FullName, delegate(long id)
                    {
                        if (!sources.ContainsKey(id)) sources.Add(id, mod.Name);
                    });
                }
            }
        }
        catch (IOException error) { WarnSource(list.FullName, error); }
        catch (UnauthorizedAccessException error) { WarnSource(list.FullName, error); }
    }

    private static void ReadCreatureIds(string path, Action<long> accept)
    {
        try
        {
            XmlDocument document = new XmlDocument();
            document.XmlResolver = null;
            using (XmlReader reader = XmlReader.Create(path))
            {
                document.Load(reader);
            }
            foreach (XmlElement creature in document.SelectNodes("/creature_list/creature"))
            {
                long id;
                if (long.TryParse(creature.GetAttribute("id"), out id)) accept(id);
            }
        }
        catch (XmlException error) { WarnSource(path, error); }
        catch (IOException error) { WarnSource(path, error); }
        catch (UnauthorizedAccessException error) { WarnSource(path, error); }
    }

    private static void WarnSource(string path, Exception error)
    {
        Debug.LogWarning("[AbnormalityPicker] " + path + ": " + error.Message);
    }
}

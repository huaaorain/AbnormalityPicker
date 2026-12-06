using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class AbnormalityPickerOverlay
{
    private Button replacementButton;
    private GameObject replacementDialog;

    private void BuildReplacementButton(RectTransform detail)
    {
        replacementButton = CreateButton("ReplaceMode", detail, "替换场上异想体", OpenReplacementTargets);
        replacementButton.interactable = false;
        var rect = replacementButton.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.right;
        rect.offsetMin = new Vector2(26, 16);
        rect.offsetMax = new Vector2(-26, 66);
    }

    private void CloseReplacementDialog()
    {
        if (replacementDialog == null) return;
        replacementDialog.SetActive(false);
        Destroy(replacementDialog);
        replacementDialog = null;
        panel.GetComponent<CanvasGroup>().interactable = true;
    }

    private void OpenReplacementTargets()
    {
        if (selectedCard == null || replacementDialog != null ||
            AbnormalityPickerWatcher.GetOpenSlot(CreatureSelectUI.instance) == null) return;
        var incoming = selectedCard.Entry;
        var targets = new List<CreatureModel>();
        foreach (var model in CreatureManager.instance.GetCreatureList())
            if (FacilityReplacement.HasRoom(model)) targets.Add(model);
        targets.Sort(delegate(CreatureModel a, CreatureModel b)
        {
            int department = a.sefira.index.CompareTo(b.sefira.index);
            return department != 0 ? department : a.isolateRoomData.index.CompareTo(b.isolateRoomData.index);
        });
        ShowReplacementDialog(incoming, targets, 0, null);
    }

    private void ShowReplacementDialog(AbnormalityEntry incoming, List<CreatureModel> targets,
        int targetPage, CreatureModel selected)
    {
        CloseReplacementDialog();
        var gallery = panel.GetComponent<CanvasGroup>() ?? panel.AddComponent<CanvasGroup>();
        gallery.interactable = false;
        replacementDialog = CreatePanel("ReplacementDialog", transform);
        var shade = replacementDialog.GetComponent<Image>();
        Stretch(shade.rectTransform, 0, 0, 0, 0);
        shade.color = new Color(0, 0, 0, 0.84f);
        var box = CreatePanel("Rooms", shade.transform).GetComponent<Image>();
        box.color = new Color32(35, 38, 40, 255);
        var rect = box.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = rect.anchorMin;
        rect.sizeDelta = new Vector2(810, 536);
        Text heading = CreateText("Heading", rect, "将「" + incoming.DisplayName + "」放入收容室", 30, FontStyle.Bold);
        heading.color = Gold;
        heading.supportRichText = false;
        SetTopRect(heading.rectTransform, 26, -16, 758, 54);
        Text prompt = CreateText("RoomPrompt", rect, "", 23, FontStyle.Normal);
        prompt.supportRichText = false;
        SetTopRect(prompt.rectTransform, 26, -78, 758, 70);
        var cancel = CreateButton("CancelReplacement", rect, "取消", CloseReplacementDialog);
        SetBottomRect(cancel.GetComponent<RectTransform>(), 26, 18, 120, 46, false);
        if (selected != null)
        {
            prompt.text = "替换 " + FacilityReplacement.RoomLabel(selected) + "？";
            Text note = CreateText("DrawNote", rect, "确认后仍可继续本轮抽取。", 22, FontStyle.Normal);
            SetTopRect(note.rectTransform, 26, -165, 758, 50);
            var back = CreateButton("BackToRooms", rect, "重选收容室",
                delegate { ShowReplacementDialog(incoming, targets, targetPage, null); });
            SetBottomRect(back.GetComponent<RectTransform>(), 155, 18, 160, 46, false);
            var confirm = CreateButton("ConfirmReplacement", rect, "确认替换", delegate
            {
                if (replacementDialog != shade.gameObject || selectedCard == null || selectedCard.Entry != incoming ||
                    AbnormalityPickerWatcher.GetOpenSlot(CreatureSelectUI.instance) == null) return;
                string result;
                try
                {
                    FacilityReplacement.Apply(selected, incoming);
                    result = "已替换为「" + incoming.DisplayName + "」，可继续本轮抽取";
                }
                catch (Exception error)
                {
                    result = "替换失败：" + error.GetBaseException().Message;
                    Debug.LogWarning("[AbnormalityPicker] Replacement failed: " + error);
                }
                CloseReplacementDialog();
                ReloadCatalog();
                SetStatus(result);
            });
            SetBottomRect(confirm.GetComponent<RectTransform>(), 26, 18, 160, 46, true);
            return;
        }

        const int rowsPerPage = 5;
        int pages = Math.Max(1, (targets.Count + rowsPerPage - 1) / rowsPerPage);
        prompt.text = targets.Count == 0 ? "当前设施还没有已收容的异想体。" :
            "选择要替换的收容室    " + (targetPage + 1) + " / " + pages;
        for (int i = targetPage * rowsPerPage; i < targets.Count && i < (targetPage + 1) * rowsPerPage; i++)
        {
            CreatureModel target = targets[i];
            var row = CreateButton("Room_" + target.instanceId, rect, FacilityReplacement.RoomLabel(target),
                delegate { ShowReplacementDialog(incoming, targets, targetPage, target); });
            row.transform.Find("Label").GetComponent<Text>().supportRichText = false;
            row.interactable = target.metaInfo != incoming.TypeInfo;
            SetTopRect(row.GetComponent<RectTransform>(), 26, -152 - (i % rowsPerPage) * 58, 758, 51);
        }
        if (pages <= 1) return;
        var previous = CreateButton("PreviousRooms", rect, "上一页",
            delegate { ShowReplacementDialog(incoming, targets, targetPage - 1, null); });
        previous.interactable = targetPage > 0;
        SetBottomRect(previous.GetComponent<RectTransform>(), 155, 18, 120, 46, true);
        var next = CreateButton("NextRooms", rect, "下一页",
            delegate { ShowReplacementDialog(incoming, targets, targetPage + 1, null); });
        next.interactable = targetPage + 1 < pages;
        SetBottomRect(next.GetComponent<RectTransform>(), 26, 18, 120, 46, true);
    }
}

using System;
using UnityEngine;

internal static class AbnormalityPortraits
{
    public static Sprite Get(AbnormalityEntry entry)
    {
        try
        {
            if (entry.TypeInfo.dataTable != null)
            {
                string path = entry.TypeInfo.portraitSrcForcely;
                if (!string.IsNullOrEmpty(path))
                {
                    // Use the same loader as CreatureInfoCodexSlot, including BaseMod's custom sprite cache.
                    Sprite portrait = Add_On.GetPortrait(path);
                    if (portrait != null)
                    {
                        return portrait;
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[AbnormalityPicker] Portrait unavailable for " + entry.Source +
                "/" + entry.NumericId + ": " + exception.Message);
        }

        return Resources.Load<Sprite>("Sprites/Unit/creature/NoData");
    }
}

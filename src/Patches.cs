using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace OverfillQOL;

class Patches {
    public static Dictionary<int, List<string>> lines = new()
    {
        {0, ["Whoops...", "Did I drop something?", "Doesn't it fit?", "That wasn't stored very well.", "Ah...", "It fell..."]},
        {1, ["I seem to have overestimated the capacity of this bag.", "Something fell.", "I appear to have dropped that.", "I should have fixed that more securely.", "I still need that.", "Looks like this doesn't fit any more."]},
        {2, ["Du-ne drop thi-ng...", "Wh-ere... it-em?", "Thi-ngy slip aw-y!", "Du-ne need th-at!", "Lo-st so-mething...", "Where du-ne thi-ng go?"]}
    };

    static void DisplaceItem(Container container, Item item, Body? body = null)
    {
        body = item.GetComponentInParent<Body>();
        container.UnloadItem(item);
        body.AutoPickUpItem(item);
        if (!body.HoldingItem(item))
        {
            List<string> choices = lines[body.charType];
            body.talker.Talk(choices[Random.Range(0, choices.Count)]);
        }
    }

    static IEnumerable<CodeInstruction> ReplaceUnload(IEnumerable<CodeInstruction> instructions)
    {
        var patchNext = false;

        foreach (CodeInstruction inst in instructions)
        {
            if (inst.Calls(
                typeof(Container).GetMethod(nameof(Container.AboveHoldingWeight))
            ))
            {
                patchNext = true;
            }
            else if (patchNext && inst.Calls(
                typeof(Container).GetMethod(nameof(Container.UnloadItem))
            ))
            {
                patchNext = false;
                yield return CodeInstruction.Call(
                    typeof(Patches),
                    nameof(DisplaceItem)
                );
                continue;
            }

            yield return inst;
        }
    }

    [HarmonyPatch(typeof(Item), nameof(Item.DrawBlood))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> DrawBloodPatch(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceUnload(instructions);
    }

    [HarmonyPatch(typeof(RecipeResult), nameof(RecipeResult.SpawnResult))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> SpawnResultPatch(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceUnload(instructions);
    }

    [HarmonyPatch(typeof(Body), nameof(Body.CombineLiquids))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> CombineLiquidsPatch(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceUnload(instructions);
    }

    [HarmonyPatch(typeof(Body), nameof(Body.CombineItems))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> CombineItemsPatch(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceUnload(instructions);
    }
}

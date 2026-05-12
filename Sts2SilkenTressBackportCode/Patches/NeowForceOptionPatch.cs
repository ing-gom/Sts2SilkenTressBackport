using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Events;
using Sts2SilkenTressBackport.Models;

namespace Sts2SilkenTressBackport.Patches;

// 테스트 전용: Neow.GenerateInitialOptions 결과에 SilkenTressBackport 옵션을 무조건 append.
// MainFile.ForceTestMode == false 면 no-op. DeckBomb 의 NeowAddCloneOption 와 동일 패턴.
[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
public static class NeowForceSilkenTressOption
{
    public static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            if (!MainFile.ForceTestMode) return;
            if (__instance?.Owner == null || __result == null) return;

            // Modifier(Ascension 등) 분기에선 ModifierOptions 단일 옵션만 반환 — 건드리지 않음.
            if (__instance.Owner.RunState.Modifiers.Count > 0) return;

            var forced = __instance.RelicOption<SilkenTressBackport>(
                "INITIAL", "NEOW.pages.DONE.POSITIVE.description");

            var newList = new List<EventOption>(__result.Count + 1);
            newList.AddRange(__result);
            newList.Add(forced);
            __result = newList;

            MainFile.Logger.Info($"[SilkenTressBackport] ForceTestMode: SilkenTressBackport 옵션을 Neow 결과에 강제 추가 (총 {newList.Count}개).");
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"[SilkenTressBackport] Neow GenerateInitialOptions Postfix 실패: {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

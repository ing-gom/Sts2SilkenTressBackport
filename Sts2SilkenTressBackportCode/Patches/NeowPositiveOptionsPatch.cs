using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Events;
using Sts2SilkenTressBackport.Models;

namespace Sts2SilkenTressBackport.Patches;

// Neow.PositiveOptions getter Postfix: SilkenTressBackport 옵션을 1개 더 append 해
// GenerateInitialOptions 내부의 후보 풀 14 -> 15로 확장. 셔플 후 2장 뽑는 흐름 그대로 사용.
[HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
public static class NeowPositiveOptionsAddBackport
{
    public static void Postfix(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        try
        {
            if (__instance?.Owner == null || __result == null) return;

            // 테스트 모드(강제 추가)가 활성이면 풀 확장은 skip — 동일 옵션 중복 등장 방지.
            if (MainFile.ForceTestMode) return;

            // Modifier 분기에선 PositiveOptions 미사용 — 안전망.
            if (__instance.Owner.RunState.Modifiers.Count > 0) return;

            var extra = __instance.RelicOption<SilkenTressBackport>(
                "INITIAL", "NEOW.pages.DONE.POSITIVE.description");

            __result = __result.Concat(new[] { extra });
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"[SilkenTressBackport] Neow PositiveOptions Postfix 실패: {ex.Message}");
        }
    }
}

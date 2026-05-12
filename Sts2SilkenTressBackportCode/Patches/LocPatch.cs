using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace Sts2SilkenTressBackport.Patches;

// LocManager.SetLanguage 후 우리 키들을 해당 LocTable 에 MergeWith 로 주입.
// 영어/한국어만 제공 — 그 외 언어는 영어로 fallback.
// 키는 StringHelper.Slugify(typeof(SilkenTressBackport).Name) = "SILKEN_TRESS_BACKPORT" 형식.
//   relic 이름:        relics.SILKEN_TRESS_BACKPORT.title
//   relic 설명:        relics.SILKEN_TRESS_BACKPORT.description
//   relic flavor:      relics.SILKEN_TRESS_BACKPORT.flavor
//   Neow 선택지:       events.NEOW.pages.INITIAL.options.SILKEN_TRESS_BACKPORT
// stable 에는 Glam 이 이미 있으므로 enchantments 테이블은 건드리지 않음.
[HarmonyPatch(typeof(LocManager), "SetLanguage")]
public static class LocManagerSetLanguagePatch
{
    public static void Postfix(LocManager __instance, string language)
    {
        try
        {
            bool kor = language?.StartsWith("kor", StringComparison.OrdinalIgnoreCase) == true
                       || language?.StartsWith("ko", StringComparison.OrdinalIgnoreCase) == true;

            Merge(__instance, "relics", RelicTable(kor));
            Merge(__instance, "events", EventTable(kor));
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"[SilkenTressBackport] LocPatch 실패: {ex.Message}");
        }
    }

    private static void Merge(LocManager mgr, string table, Dictionary<string, string> entries)
    {
        var t = mgr.GetTable(table);
        if (t == null) return;
        t.MergeWith(entries);
    }

    // vanilla GLITTER 의 description 마크업 패턴을 차용:
    //   eng "[gold]Enchant[/gold] all card rewards with [purple]Glam[/purple]."
    //   kor "모든 카드 보상에 [purple]호화[/purple]를 [gold]인챈트[/gold]합니다."
    // STS2 description 은 BBCode 스타일 색상 태그만 인식하고 [glam] 같은 키워드 자동 hover-tip 변환은 없음.
    // 인챈트 한국어 명: "호화" (vanilla kor/enchantments.json GLAM.title 확인).
    private static Dictionary<string, string> RelicTable(bool kor) => kor
        ? new()
        {
            ["SILKEN_TRESS_BACKPORT.title"] = "비단 머리칼",
            ["SILKEN_TRESS_BACKPORT.description"] = "다음 카드 보상에 [purple]호화[/purple]를 [gold]인챈트[/gold]합니다.",
            ["SILKEN_TRESS_BACKPORT.flavor"] = "탑의 가장 깊은 곳에서 빗질당한 머리칼.",
        }
        : new()
        {
            ["SILKEN_TRESS_BACKPORT.title"] = "Silken Tress",
            ["SILKEN_TRESS_BACKPORT.description"] = "[gold]Enchant[/gold] your next card reward with [purple]Glam[/purple].",
            ["SILKEN_TRESS_BACKPORT.flavor"] = "Combed at the bottom of the spire.",
        };

    private static Dictionary<string, string> EventTable(bool kor) => kor
        ? new()
        {
            ["NEOW.pages.INITIAL.options.SILKEN_TRESS_BACKPORT"] = "비단 머리칼을 받는다.",
        }
        : new()
        {
            ["NEOW.pages.INITIAL.options.SILKEN_TRESS_BACKPORT"] = "Take the Silken Tress.",
        };
}

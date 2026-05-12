using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.RelicPools;
using Sts2SilkenTressBackport.Models;

namespace Sts2SilkenTressBackport;

[ModInitializer(nameof(Initialize))]
public class MainFile
{
    public const string ModId = "Sts2SilkenTressBackport";

    // false (기본/정상): PositiveOptions 풀에 후보로만 추가 → 베타 빌드와 동일한 자연 등장 확률 (≈ 2/15).
    // true (테스트):     Neow 초기 옵션에 SilkenTressBackport 를 무조건 1개 강제 추가.
    //                    풀 확장 패치는 자동으로 skip 되어 중복 등장 회피.
    public const bool ForceTestMode = false;

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; }
        = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    // 베타에서는 vanilla SilkenTress 가 이미 존재 — 그 경우 Harmony 패치를 skip 해 중복을 회피.
    public static bool VanillaPresent { get; private set; }

    public static void Initialize()
    {
        try
        {
            VanillaPresent = Type.GetType("MegaCrit.Sts2.Core.Models.Relics.SilkenTress, sts2") != null;

            if (VanillaPresent)
            {
                Logger.Info("[SilkenTressBackport] vanilla SilkenTress 감지됨 — 베타 빌드로 보임. Harmony 패치 skip (모드는 no-op).");
                return;
            }

            // RelicModel.Pool 의 First() 가 throw 하지 않도록 EventRelicPool 에 등록.
            // 풀 freeze 전에 호출돼야 함 — ModInitializer 단계라 안전.
            ModHelper.AddModelToPool<EventRelicPool, SilkenTressBackport>();

            var harmony = new Harmony(ModId);
            harmony.PatchAll(typeof(MainFile).Assembly);
            Logger.Info("[SilkenTressBackport] initialized. EventRelicPool 에 등록 + Harmony 패치 적용.");
        }
        catch (Exception ex)
        {
            Logger.Warn($"[SilkenTressBackport] init failed: {ex.Message}");
        }
    }
}

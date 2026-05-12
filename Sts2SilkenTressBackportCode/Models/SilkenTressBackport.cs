using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Sts2SilkenTressBackport.Models;

// 베타 SilkenTress 유물의 stable 백포트.
// stable 에는 이미 Glam 인챈트가 존재하므로 vanilla Glam 을 그대로 사용.
// 다음 카드 보상에서 Glam 가능한 모든 카드에 Glam 부착, 1회 사용 후 비활성.
public sealed class SilkenTressBackport : RelicModel
{
    private bool _backportIsUsed;

    public override bool IsUsedUp => IsUsed;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    // 베타 v0.105.1 pck 에서 추출한 silken_tress 텍스처를 mod pck 에 동봉.
    // BigIcon → ResolvedBigIconPath 가 BigBetaIconPath ("relics/beta/silken_tress.png") 로 fallback,
    // 마운트된 mod pck 안의 이 파일이 매칭됨.
    // PackedIconPath (atlas-based 작은 아이콘) 은 베타 v0.105.1 빌드도 atlas 항목이 없어 동일 제약.
    protected override string IconBaseName => "silken_tress";

    protected override IEnumerable<IHoverTip> ExtraHoverTips
        => HoverTipFactory.FromEnchantment<Glam>();

    [SavedProperty]
    private bool IsUsed
    {
        get => _backportIsUsed;
        set
        {
            AssertMutable();
            _backportIsUsed = value;
            if (IsUsedUp) Status = RelicStatus.Disabled;
        }
    }

    // stable 의 CardCreationFlags 에는 IsCardReward 플래그가 없으나, 이 훅은
    // CardReward.OnRelicObtained / Hook.TryModifyCardRewardOptions 경로에서만 호출되므로
    // 별도 flag 체크 없이도 항상 card-reward context 임이 보장됨.
    public override bool TryModifyCardRewardOptionsLate(
        Player player,
        List<CardCreationResult> cardRewards,
        CardCreationOptions options)
    {
        if (player != Owner) return false;
        if (IsUsed) return false;

        Glam glam = ModelDb.Enchantment<Glam>();
        foreach (CardCreationResult cardReward in cardRewards)
        {
            CardModel card = cardReward.Card;
            if (glam.CanEnchant(card))
            {
                CardModel cloned = Owner.RunState.CloneCard(card);
                CardCmd.Enchant<Glam>(cloned, 1m);
                cardReward.ModifyCard(cloned, this);
            }
        }
        return true;
    }

    public override Task AfterModifyingCardRewardOptions()
    {
        if (IsUsed) return Task.CompletedTask;
        IsUsed = true;
        return Task.CompletedTask;
    }
}

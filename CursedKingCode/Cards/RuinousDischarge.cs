using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using CursedKing.CursedKingCode.Powers;

namespace CursedKing.CursedKingCode.Cards;

public sealed class RuinousDischarge : CursedKingCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DamagePerStack", 3m)];

    public RuinousDischarge() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int stacks = cardPlay.Target.GetPowerAmount<SlashPower>();
        decimal damage = base.DynamicVars["DamagePerStack"].BaseValue * stacks;

        await DamageCmd.Attack(damage).FromCard(this).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (stacks > 0)
        {
            var slash = cardPlay.Target.GetPower<SlashPower>();
            if (slash != null)
            {
                await PowerCmd.Remove(slash);
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["DamagePerStack"].UpgradeValueBy(1m);
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using CursedKing.CursedKingCode.Powers;

namespace CursedKing.CursedKingCode.Cards;

public sealed class EndlessMalice : CursedKingCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public EndlessMalice() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int strength = base.Owner.Creature.GetPowerAmount<StrengthPower>();
        if (strength > 0)
        {
            await PowerCmd.Apply<SlashPower>(choiceContext, base.CombatState.HittableEnemies, (decimal)strength, base.Owner.Creature, this);
        }
    }
}

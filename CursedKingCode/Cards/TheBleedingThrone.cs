using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using CursedKing.CursedKingCode.Powers;

namespace CursedKing.CursedKingCode.Cards;

public sealed class TheBleedingThrone : CursedKingCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public TheBleedingThrone() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<TheBleedingThronePower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
    }
}

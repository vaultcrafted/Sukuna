using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using CursedKing.CursedKingCode.Powers;

namespace CursedKing.CursedKingCode.Cards;

public sealed class MarkOfRuin : CursedKingCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SlashPower>(3m)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public MarkOfRuin() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await PowerCmd.Apply<SlashPower>(choiceContext, cardPlay.Target, base.DynamicVars["Slash"].BaseValue, base.Owner.Creature, this);
    }
}

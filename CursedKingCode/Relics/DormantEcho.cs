using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Saves.Runs;
using CursedKing.CursedKingCode.Powers;

namespace CursedKing.CursedKingCode.Relics;

public sealed class DormantEcho : CursedKingRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    private int _attacksPlayed;

    [SavedProperty]
    public int AttacksPlayed
    {
        get => _attacksPlayed;
        private set
        {
            AssertMutable();
            _attacksPlayed = value;
        }
    }

    public override async Task BeforeCombatStart()
    {
        await ApplySlashToRandomEnemy(new ThrowingPlayerChoiceContext());
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Card.Owner != base.Owner)
        {
            return;
        }
        AttacksPlayed++;
        if (AttacksPlayed >= 3)
        {
            AttacksPlayed = 0;
            await ApplySlashToRandomEnemy(choiceContext);
        }
    }

    private async Task ApplySlashToRandomEnemy(PlayerChoiceContext choiceContext)
    {
        Creature? target = base.Owner.RunState.Rng.CombatTargets.NextItem(base.Owner.Creature.CombatState.HittableEnemies);
        if (target == null)
        {
            return;
        }
        Flash();
        await PowerCmd.Apply<SlashPower>(choiceContext, target, 1m, base.Owner.Creature, null);
    }
}

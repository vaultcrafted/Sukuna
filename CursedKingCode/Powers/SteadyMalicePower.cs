using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace CursedKing.CursedKingCode.Powers;

public sealed class SteadyMalicePower : CursedKingPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(base.Owner))
        {
            return;
        }
        var player = base.Owner.Player;
        if (player == null)
        {
            return;
        }
        Creature? target = player.RunState.Rng.CombatTargets.NextItem(combatState.HittableEnemies);
        if (target == null)
        {
            return;
        }
        await PowerCmd.Apply<SlashPower>(new ThrowingPlayerChoiceContext(), target, 1m, base.Owner, null);
    }
}

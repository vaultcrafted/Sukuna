using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace CursedKing.CursedKingCode.Powers;

public sealed class TheBleedingThronePower : CursedKingPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(base.Owner))
        {
            return;
        }
        foreach (Creature enemy in combatState.HittableEnemies)
        {
            int stacks = enemy.GetPowerAmount<SlashPower>();
            if (stacks > 0)
            {
                await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), enemy, (decimal)stacks, ValueProp.Unblockable | ValueProp.Unpowered, base.Owner, null);
            }
        }
    }
}

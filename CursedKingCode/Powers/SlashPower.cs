using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace CursedKing.CursedKingCode.Powers;

public sealed class SlashPower : CursedKingPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

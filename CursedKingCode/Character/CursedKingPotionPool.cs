using BaseLib.Abstracts;
using CursedKing.CursedKingCode.Extensions;
using Godot;

namespace CursedKing.CursedKingCode.Character;

public class CursedKingPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => CursedKing.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
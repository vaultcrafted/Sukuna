using BaseLib.Abstracts;
using BaseLib.Utils;
using CursedKing.CursedKingCode.Character;

namespace CursedKing.CursedKingCode.Potions;

[Pool(typeof(CursedKingPotionPool))]
public abstract class CursedKingPotion : CustomPotionModel;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using CursedKing.CursedKingCode.Extensions;
using CursedKing.CursedKingCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using CKCards = global::CursedKing.CursedKingCode.Cards;

namespace CursedKing.CursedKingCode.Character;

public class CursedKing : PlaceholderCharacterModel
{
    public const string CharacterId = "CursedKing";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;

    public override string CustomCharacterSelectBg => $"{MainFile.ResPath}/scenes/char_select_bg_cursedking.tscn";

    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<CKCards.Strike>(),
        ModelDb.Card<CKCards.Strike>(),
        ModelDb.Card<CKCards.Strike>(),
        ModelDb.Card<CKCards.Strike>(),
        ModelDb.Card<CKCards.Strike>(),
        ModelDb.Card<CKCards.Defend>(),
        ModelDb.Card<CKCards.Defend>(),
        ModelDb.Card<CKCards.Defend>(),
        ModelDb.Card<CKCards.Defend>(),
        ModelDb.Card<CKCards.Defend>(),
        ModelDb.Card<CKCards.Dismantle>(),
        ModelDb.Card<CKCards.Cleave>(),
        ModelDb.Card<CKCards.QuietVow>(),
        ModelDb.Card<CKCards.OpenWound>(),
        ModelDb.Card<CKCards.RuinousDischarge>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<DormantEcho>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<CursedKingCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<CursedKingRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<CursedKingPotionPool>();

    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}

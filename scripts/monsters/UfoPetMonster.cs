using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Combat;
using TouhouAncients.Scripts.relics;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 幻灭三叉戟在战斗中召唤的环绕 UFO 宠物（不进图鉴、不可交互）。
/// </summary>
public sealed class UfoPetMonster : CustomMonsterModel
{
    private const string ScenePath = "res://scenes/creature_visuals/UfoPetMonster.tscn";

    public override int MinInitialHp => 9999;

    public override int MaxInitialHp => 9999;

    public override bool IsInteractable => false;

    public override bool ShouldShowInCompendium => false;

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        NCreatureVisuals? visuals = NodeFactory<NCreatureVisuals>.CreateFromScene(ScenePath);
        if (visuals is UfoPetVisuals ufoVisuals)
        {
            ufoVisuals.SetSkin(ResolveSkin());
        }
        return visuals;
    }

    private string ResolveSkin()
    {
        if (!base.IsMutable)
        {
            return DisillusionTrident.SkinOptions[0];
        }

        return base.Creature.PetOwner?.GetRelic<DisillusionTrident>()?.Skin
            ?? DisillusionTrident.SkinOptions[0];
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState nothing = new("NOTHING_MOVE", (IReadOnlyList<Creature> _) => Task.CompletedTask);
        nothing.FollowUpState = nothing;
        return new MonsterMoveStateMachine([nothing], nothing);
    }
}

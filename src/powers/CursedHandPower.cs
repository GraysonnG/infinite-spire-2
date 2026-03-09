using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace InfiniteSpire.powers;

public class CursedHandPower : PowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar("SelfDamage", 0m, ValueProp.Unblockable | ValueProp.Unpowered)
    ];
    
    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (fromHandDraw || card.Owner.Creature != Owner ||
            card.Owner.Creature.CombatState?.CurrentSide != card.Owner.Creature.Side)
            return;
        
        var dynamicVar = (DamageVar) DynamicVars["SelfDamage"];

        await CreatureCmd.Damage(
            choiceContext,
            Owner,
            dynamicVar, Owner);
    }

    public void IncrementSelfDamage()
    {
        AssertMutable();
        ++DynamicVars["SelfDamage"].BaseValue;
    }
}
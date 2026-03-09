using System.Threading.Tasks;
using InfiniteSpire.powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace InfiniteSpire.relics;

public class Veilshard : RelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            (await PowerCmd.Apply<CursedHandPower>(Owner.Creature, 1, Owner.Creature, null))?.IncrementSelfDamage();
        }
    }
}

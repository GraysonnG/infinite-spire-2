using System.Threading.Tasks;
using InfiniteSpire.powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace InfiniteSpire.relics;

public class GraveLocket : RelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            Flash();
            await PowerCmd.Apply<RewindSicknessPower>(Owner.Creature, 1, Owner.Creature, null);
        }
    }
}

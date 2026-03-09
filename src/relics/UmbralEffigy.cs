using System.Threading.Tasks;
using InfiniteSpire.powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace InfiniteSpire.relics;

public class UmbralEffigy : RelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            foreach (var creature in (room as CombatRoom).Enemies)
            {
                await CreatureCmd.GainMaxHp(creature, creature.MaxHp);
                await PowerCmd.Apply<EverLargerPower>(creature, 1, creature, null);
            }
        }
    }
}

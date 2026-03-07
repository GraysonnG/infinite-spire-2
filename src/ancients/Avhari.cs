using System.Collections.Generic;
using System.Linq;
using InfiniteSpire.relics;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace InfiniteSpire.ancients;

public class Avhari : AncientEventModel
{
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return AllPossibleOptions.ToList();
    }

    protected override AncientDialogueSet DefineDialogues()
    {
        AncientDialogueSet set = new AncientDialogueSet()
        {
            FirstVisitEverDialogue = new AncientDialogue(),
            AgnosticDialogues = [],
            CharacterDialogues = []
        };
        
        
        return set;
    }

    public override IEnumerable<EventOption> AllPossibleOptions
    {
        get
        {
            return [
                RelicOption<Veilshard>(),
                RelicOption<GraveLocket>(),
                RelicOption<UmbralEffigy>(),
            ];
        }
    }
}
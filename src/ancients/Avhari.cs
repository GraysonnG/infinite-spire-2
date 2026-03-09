using System.Collections.Generic;
using System.Linq;
using Godot;
using InfiniteSpire.relics;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace InfiniteSpire.ancients;

public class Avhari : AncientEventModel
{
    public override Color ButtonColor => new Color(140, 0, 255);

    public override Color DialogueColor => new Color(140, 0, 255);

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

    public override IEnumerable<EventOption> AllPossibleOptions =>
    [
        RelicOption<Veilshard>(),
        RelicOption<GraveLocket>(),
        RelicOption<UmbralEffigy>(),
    ];
}

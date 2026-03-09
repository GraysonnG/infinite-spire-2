using System.Collections.Generic;
using System.Linq;
using Godot;
using InfiniteSpire.relics;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace InfiniteSpire.ancients;

public class Avhari : AncientEventModel
{
    public override Color ButtonColor => new Color(0.05f, 0.06f, 0.12f, 0.8f);

    public override Color DialogueColor => new Color(140/255f, 0f, 1f);

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return AllPossibleOptions.ToList();
    }

    protected override AncientDialogueSet DefineDialogues()
    {
        var characterDialogs = new Dictionary<string, IReadOnlyList<AncientDialogue>>();
        var ironcladDialog = GetDialogsForCharacter<Ironclad>();
        var silentDialog = GetDialogsForCharacter<Silent>();
        var defectDialog = GetDialogsForCharacter<Defect>();
        var regentDialog = GetDialogsForCharacter<Regent>();
        var necroDialog = GetDialogsForCharacter<Necrobinder>();
        
        characterDialogs.Add(ironcladDialog.Key, ironcladDialog.Value);
        characterDialogs.Add(silentDialog.Key, silentDialog.Value);
        characterDialogs.Add(defectDialog.Key, defectDialog.Value);
        characterDialogs.Add(regentDialog.Key, regentDialog.Value);
        characterDialogs.Add(necroDialog.Key, necroDialog.Value);
        
        AncientDialogueSet set = new AncientDialogueSet()
        {
            FirstVisitEverDialogue = new AncientDialogue(""),
            AgnosticDialogues = [
                new AncientDialogue(""),
                new AncientDialogue(""),
                new AncientDialogue(""),
            ],
            CharacterDialogues = characterDialogs
        };
        
        return set;
    }

    public override IEnumerable<EventOption> AllPossibleOptions =>
    [
        RelicOption<Veilshard>(),
        RelicOption<GraveLocket>(),
        RelicOption<UmbralEffigy>(),
    ];

    private KeyValuePair<string, IReadOnlyList<AncientDialogue>> GetDialogsForCharacter<T>() where T : CharacterModel
    {
        var key = CharKey<T>();
        IReadOnlyList<AncientDialogue> value = [new (""), new (""), new ("")];
        return new KeyValuePair<string, IReadOnlyList<AncientDialogue>>(key, value);
    }
}

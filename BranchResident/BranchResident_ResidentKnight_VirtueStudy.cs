using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.Utility;
using RimWorld;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder;

/// <summary>
/// 美德培养
/// </summary>
public class BranchResident_ResidentKnight_VirtueTrain : BranchResident_ResidentKnightStudy
{
    private KnightVirtueDef virtueDef;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Defs.Look(ref virtueDef, nameof(virtueDef));
    }

    public override void EndResidency()
    {
        if (!ResidentPawnsManager.Instance.TryGetKnightRecord(pawn, out ResidentKnight residentKnight))
            return;

        if (virtueDef is null)
            return;

        StringBuilder extraTextSB = new(64);
        if (Rand.Chance(KnightDiaryUtility.DiaryGenerationChance))
        {
            Book diary = KnightDiaryUtility.GenerateKnightDiary(this, residentKnight);
            if (diary is not null)
            {
                extraTextSB.AppendLine("OARO_ResidentKnightStudy_DiaryGain".Translate(pawn.Named(KeyLibrary_FormatArgName.PAWN)));
                pawn.inventory.TryAddAndUnforbid(diary);
            }
        }

        ResidentKnightStatRequestData_ResidentKnightStudy requestData = new(residentKnight, ResidentKnightStatDefOf.OARO_VirtueTrainSuccessChance)
        {
            MedalsCost = medalsCost,
            VirtueDef = virtueDef
        };
        float successChance = ResidentKnightStatDefOf.OARO_VirtueTrainSuccessChance.GetStatValue(requestData);
        if (Rand.Chance(successChance))
        {
            SuccessOutcome(residentKnight, extraTextSB.ToString());
        }
        else
        {
            Messages.Message(
                text: "OARO_Message_VirtueTrainFailed".Translate(pawn.Named(KeyLibrary_FormatArgName.PAWN)),
                lookTargets: pawn,
                def: MessageTypeDefOf.NegativeEvent);
        }


    }

    private void SuccessOutcome(ResidentKnight residentKnight, string extraText)
    {

        int level = GetTrainOutcomeLevel(resultOnly: true, explanation: out _);
        string reason = "OARO_KnightVirtueGainReason_VirtueTrain".Translate(branch.NameColored.Named(OARO_KeyLibrary_FormatArgName.BranchName));

        KnightVirtueHandler virtueHandler = residentKnight.VirtueHandler;
        if (virtueHandler.HasVirtue(virtueDef))
        {
            virtueHandler.UpgradeVirtueTo(virtueDef, level, reason);
        }
        else
        {
            virtueHandler.TryAddVirtue(virtueDef, level, reason);
        }


        StringBuilder letterTextSB = new("OARO_LetterText_VirtueTrainSuccess".Translate(
                                            pawn.Named(KeyLibrary_FormatArgName.PAWN),
                                            virtueDef.Named(OARO_KeyLibrary_FormatArgName.VIRTUEDEF),
                                            level.Named(KeyLibrary_FormatArgName.Level)));
        letterTextSB.AppendLine();
        letterTextSB.AppendLine(extraText);

        OrderLetterUtility.ReceiveLetter(
            label: "OARO_LetterLabel_VirtueTrainSuccess".Translate(pawn.Named(KeyLibrary_FormatArgName.PAWN)),
            text: letterTextSB.ToTaggedString(),
            def: OrderLetterDefOf.OARO_OfficialLetter,
            relatedOrder: branch.RatkinOrder,
            relatedBranch: branch,
            sender: branch.NameColored,
            relatedLetterType: OrderLetter.RelatedLetterType.Positive);
    }

    private static void FailureOutcome(ResidentKnight residentKnight, string extraText)
    {
        //目前先不设计失败的具体后果，后续可以考虑增加一些负面效果
    }

    public int GetTrainOutcomeLevel(bool resultOnly, out string explanation)
    {
        explanation = string.Empty;
        KnightChivalryDef virtueChivalry = virtueDef.chivalry;

        int totalMedalsCost = medalsCost.Values.Sum();
        bool sameChivalryWithHonor = virtueChivalry.IsSameDefNonNullable(branch.HonorDef?.chivalry);
        bool isOathVirtue = virtueChivalry.IsSameDefNonNullable(OARO_ModDefOf.OARO_Oath);

        medalsCost.TryGetValue(virtueChivalry, out int medalsHasSameChivalry);

        int branchTraditionLevelHasSameChivalry = 0;
        foreach (BranchTradition tradition in branch.TraditionHandler.Traditions)
        {
            if (!virtueChivalry.IsSameDefNonNullable(tradition.Def.chivalry))
                continue;

            branchTraditionLevelHasSameChivalry += tradition.Level;
        }

        (int, float)[] levelWeightPair = new (int, float)[4];
        float curLevelWeight = 0f;

        //等级1
        curLevelWeight = 120f;
        curLevelWeight -= (branchTraditionLevelHasSameChivalry * 10f);
        if (sameChivalryWithHonor)
            curLevelWeight -= 20f;

        curLevelWeight = Mathf.Max(0f, curLevelWeight);
        levelWeightPair[0] = (1, curLevelWeight);

        //等级2
        curLevelWeight = 40f;
        curLevelWeight += (branchTraditionLevelHasSameChivalry * 5f);
        curLevelWeight += (totalMedalsCost * (isOathVirtue ? 4f : 2f));
        if (sameChivalryWithHonor)
            curLevelWeight += 10f;

        curLevelWeight = Mathf.Max(0f, curLevelWeight);
        levelWeightPair[1] = (2, curLevelWeight);

        //等级3
        curLevelWeight = -30f;
        curLevelWeight += (branchTraditionLevelHasSameChivalry * 20f);
        curLevelWeight += (totalMedalsCost * (isOathVirtue ? 4f : 1f));
        curLevelWeight += (medalsHasSameChivalry * 3f);
        if (sameChivalryWithHonor)
            curLevelWeight += 25f;

        curLevelWeight = Mathf.Max(0f, curLevelWeight);
        levelWeightPair[2] = (3, curLevelWeight);

        //等级4
        curLevelWeight = -90f;
        curLevelWeight += (branchTraditionLevelHasSameChivalry * 20f);
        curLevelWeight += (totalMedalsCost * 4f);
        if (sameChivalryWithHonor)
            curLevelWeight += 25f;

        curLevelWeight = Mathf.Max(0f, curLevelWeight);
        levelWeightPair[3] = (4, curLevelWeight);

        float totalWeight = levelWeightPair.Sum(pair => pair.Item2);

        if (!resultOnly)
        {
            StringBuilder expSB = new(32);
            for (int i = 0; i < levelWeightPair.Length; i++)
            {
                expSB.AppendLine($"OARO_BranchResident_VirtueTrain_LevelChance".Translate
                    (
                        levelWeightPair[i].Item1.Named(KeyLibrary_FormatArgName.Level),
                        (levelWeightPair[i].Item2 / totalWeight).ToStringPercent("0.##").Named(KeyLibrary_FormatArgName.Chance)
                    ));
            }
            explanation = expSB.ToString();
        }

        return levelWeightPair.RandomElementByWeight(pair => pair.Item2).Item1;
    }

}
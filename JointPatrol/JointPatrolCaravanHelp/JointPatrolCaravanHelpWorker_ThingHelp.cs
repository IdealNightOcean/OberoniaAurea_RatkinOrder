using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.Utility;
using RimWorld.Planet;
using Verse;

namespace OberoniaAurea.RatkinOrder;

public class JointPatrolCaravanHelpWorker_ThingHelp : JointPatrolCaravanHelpWorker
{
    public override string RequestHelpReason(Branch branch)
    {
        JointPatrolCaravanHelp_ThingHelpExtension modEx_ThingHelp = Def.GetModExtension<JointPatrolCaravanHelp_ThingHelpExtension>();
        if (modEx_ThingHelp is null || modEx_ThingHelp.requestHelpReason is null)
        {
            return base.RequestHelpReason(branch);
        }

        return modEx_ThingHelp.requestHelpReason.Formatted(branch.Name.Named(OARO_KeyLibrary_FormatArgName.BranchName),
                                                           modEx_ThingHelp.requireThing.Named(KeyLibrary_FormatArgName.THING),
                                                           modEx_ThingHelp.requireCount.Named(KeyLibrary_FormatArgName.Count),
                                                           Def.Named(OARO_KeyLibrary_FormatArgName.CARAVANHELPDEF));
    }

    public override bool Notify_CaravanArrived(Caravan caravan, Branch branch, WorldObject_InteractiveBase incidentSite)
    {
        JointPatrolCaravanHelp_ThingHelpExtension modEx_ThingHelp = Def.GetModExtension<JointPatrolCaravanHelp_ThingHelpExtension>();
        if (modEx_ThingHelp is null)
        {
            return false;
        }
        Dialog_NodeTreeWithRatkinOrderInfo nodeTree = new(GiveNode(caravan, branch, incidentSite), branch.RatkinOrder);
        Find.WindowStack.Add(nodeTree);

        return true;
    }

    private DiaNode GiveNode(Caravan caravan, Branch branch, WorldObject_InteractiveBase incidentSite)
    {
        JointPatrolCaravanHelp_ThingHelpExtension modEx_ThingHelp = Def.GetModExtension<JointPatrolCaravanHelp_ThingHelpExtension>();
        DiaNode rootNode = new(modEx_ThingHelp.requestHelpReason.Formatted(
            branch.NameColored.Named(OARO_KeyLibrary_FormatArgName.BranchName),
            modEx_ThingHelp.requireThing.Named(KeyLibrary_FormatArgName.THING),
            modEx_ThingHelp.requireCount.Named(KeyLibrary_FormatArgName.Count),
            Def.Named(OARO_KeyLibrary_FormatArgName.CARAVANHELPDEF)));

        DiaOption giveOpt = new("OARO_GiveRequestThings".Translate())
        {
            action = delegate
            {
                caravan.RemoveThingsOfDef(modEx_ThingHelp.requireThing, modEx_ThingHelp.requireCount);
                base.ApplyEffect(branch);
                incidentSite.SendWorkResolvedSignal();
                incidentSite.SafeDestroy();
            },
            resolveTree = true
        };
        rootNode.options.Add(giveOpt);
        rootNode.options.Add(OberoniaAurea_Frame.Utility.OAFrame_DiaUtility.DefaultCancelOption);
        return rootNode;
    }
}

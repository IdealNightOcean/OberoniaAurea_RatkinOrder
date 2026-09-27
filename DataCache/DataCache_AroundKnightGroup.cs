using NightOcean;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_AroundKnightGroup : DataCacheBase
{
    public AroundKnightGroup Group { get; private set; }

    public float InvisitionChance { get; private set; }

    public LazyMutable<string> InvisitionChanceExplaination { get; }

    public DataCache_AroundKnightGroup(AroundKnightGroup group)
    {
        this.Group = group;
        InvisitionChanceExplaination = new(refreshFunc: RefreshInvisitionChanceExplaination);
    }

    public static DataCache_AroundKnightGroup EmptyData => new(group: null);

    protected override DataCacheState RefreshInner()
    {
        if (Group is null || Group.Branch is null)
            return DataCacheState.Invalid;

        InvisitionChance = GlobalInteractionUtility.InvitationAcceptanceChance(Group, resultOnly: true, out _);
        InvisitionChanceExplaination.MarkDirty();
        return DataCacheState.Ready;
    }

    private string RefreshInvisitionChanceExplaination()
    {
        if (!IsDataValid)
            return string.Empty;

        InvisitionChance = GlobalInteractionUtility.InvitationAcceptanceChance(Group, resultOnly: false, out string explaination);
        return explaination;
    }
}

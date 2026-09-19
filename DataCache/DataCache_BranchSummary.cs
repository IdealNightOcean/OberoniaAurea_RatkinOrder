using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using OberoniaAurea_Frame.DataLibrary;
using Verse;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_BranchSummary : DataCacheBase
{
    public Branch Branch { get; protected set; }
    public Map Map { get; protected set; }

    public BranchSquad Squad { get; protected set; }
    public string SquadName => Squad?.Name ?? KeyLibrary_Misc.ErrorTipWithColor;

    public string BaseSiteName { get; protected set; } = string.Empty;
    public float Distance { get; protected set; } = -1f;
    public float AffectedRange { get; protected set; } = -1f;
    public int MemberCeiling { get; protected set; }
    public int CommanderCeiling { get; protected set; }
    public int CrewCeiling => MemberCeiling + CommanderCeiling;

    public bool IsInAffectedRange => AffectedRange >= 0f && AffectedRange >= Distance;
    public int AllCrewCount => Squad?.AllCrewCountInt ?? 0;

    public DataCache_BranchSummary(Branch branch, Map map)
    {
        this.Branch = branch;
        this.Map = map;
        this.Squad = branch?.Squad;
    }

    public void ResetData(Branch branch, Map map)
    {
        this.Branch = branch;
        this.Map = map;
        this.Squad = branch?.Squad;
        MarkDirty();
    }

    protected override DataCacheState RefreshInner()
    {
        if (this.Branch is null || this.Map is null)
            return DataCacheState.Empty;

        BaseSiteName = BranchUtility.GetBranchSiteName(this.Branch);

        Distance = this.Branch.DistanceTo(Map.Tile);
        AffectedRange = this.Branch.GetStatValue(BranchStatDefOf.OARO_AffectRadius);
        MemberCeiling = (int)this.Squad.MemberCeiling;
        CommanderCeiling = (int)this.Squad.CommanderCeiling;

        return DataCacheState.Ready;
    }

}

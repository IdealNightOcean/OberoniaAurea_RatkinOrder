using OberoniaAurea_Frame;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_KnightVirtue : DataCacheBase
{
    public ResidentKnight Knight { get; }
    public KnightVirtue Virtue { get; }

    public KnightVirtueDef VirtueDef => Virtue.Def;

    public DataCache_KnightVirtue(ResidentKnight knight, KnightVirtue virtue)
    {
        this.Knight = knight;
        this.Virtue = virtue;
    }

    protected override DataCacheState RefreshInner()
    {
        if (this.Knight is null || this.Virtue is null)
            return DataCacheState.Empty;

        return DataCacheState.Ready;
    }
}
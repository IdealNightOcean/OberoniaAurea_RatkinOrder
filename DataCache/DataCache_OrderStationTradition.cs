using OberoniaAurea_Frame;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_OrderStationTradition : DataCacheBase
{

    public readonly OrderStationTraditionDef TraditionDef;

    public bool IsActive { get; private set; }


    protected override DataCacheState RefreshInner()
    {
        if (TraditionDef is null)
            return DataCacheState.Empty;

        IsActive = OrderStationHandler.TraditionsManager.HasTradition(TraditionDef);
        return DataCacheState.Ready;
    }

}

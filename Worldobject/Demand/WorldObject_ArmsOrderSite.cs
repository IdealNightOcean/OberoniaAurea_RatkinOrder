using OberoniaAurea_Frame;
using OberoniaAurea_Frame.DataLibrary;
using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder;

/// <summary>
/// 军备订单交易点（特化类）
/// </summary> 
public sealed class WorldObject_ArmsOrderSite : WorldObject_InteractiveBase, IThingRequester
{
    private static readonly CachedTexture FulfillIcon = new("UI/Commands/FulfillTradeRequest");

    private ThingDef requestDef;
    private int requestCount = -1;
    private int requestCountLeft = -1;

    public bool IsRequestActive => requestCountLeft > 0 && requestDef is not null;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Defs.Look(ref requestDef, "requestDef");
        Scribe_Values.Look(ref requestCount, "requestCount", -1);
        Scribe_Values.Look(ref requestCountLeft, "requestCountLeft", -1);
    }

    public override void Notify_CaravanArrived(Caravan caravan) { }

    public override IEnumerable<Gizmo> GetCaravanGizmos(Caravan caravan)
    {
        foreach (Gizmo gizmo in base.GetCaravanGizmos(caravan))
        {
            yield return gizmo;
        }
        if (IsRequestActive)
        {
            Command_Action command_Fulfillment = new()
            {
                icon = FulfillIcon.Texture,
                action = delegate { FulfillRequest(caravan); }
            };

            if (!CaravanInventoryUtility.HasThings(caravan, requestDef, requestCountLeft))
            {
                command_Fulfillment.Disable();
            }
            yield return command_Fulfillment;
        }
    }

    public void InitThingRequest(ThingDef requestDef, int requestCount)
    {
        this.requestDef = requestDef;
        this.requestCount = requestCount;
        requestCountLeft = requestCount;
    }

    public void DisableRequest()
    {
        requestCount = -1;
        requestCountLeft = -1;
        requestDef = null;
    }

    public void FulfillRequest(Caravan caravan)
    {
        if (caravan is null || !IsRequestActive)
        {
            return;
        }

        List<Thing> weapons = CaravanInventoryUtility.AllInventoryItems(caravan)
                                                     .Where(thing => thing.def == requestDef)
                                                     .OrderByDescending(GetQuality)
                                                     .ToList();
        if (weapons.Sum(thing => thing.stackCount) < requestCountLeft)
        {
            return;
        }

        QualityCategory lowestDeliveredQuality = QualityCategory.Legendary;
        foreach (Thing weapon in weapons)
        {
            int takeCount = Mathf.Min(requestCountLeft, weapon.stackCount);
            lowestDeliveredQuality = GetQuality(weapon);
            weapon.holdingOwner.Take(weapon, takeCount).Destroy();
            requestCountLeft -= takeCount;

            if (requestCountLeft <= 0)
                break;
        }

        string outcome = lowestDeliveredQuality >= QualityCategory.Good ? "PerfectRequestFulfilled" : "RequestFulfilled";
        QuestUtility.SendQuestTargetSignals(questTags, outcome, this.Named(KeyLibrary_FormatArgName.SUBJECT), caravan.Named(KeyLibrary_FormatArgName.CARAVAN));

        static QualityCategory GetQuality(Thing weapon) => weapon.TryGetQuality(out QualityCategory quality) ? quality : QualityCategory.Awful;
    }
}

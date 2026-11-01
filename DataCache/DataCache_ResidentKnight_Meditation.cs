using NightOcean;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_ResidentKnight_Meditation : DataCacheBase
{
    public readonly ResidentKnight Knight;

    public readonly LazyMutable<string> RoleExplanationStr;
    public readonly LazyMutable<string> ResonateChivalriesStr;

    private AcceptanceReport? rankUpgradeAcceptance;
    public AcceptanceReport RankUpgradeAcceptance
    {
        get
        {
            if (DataState != DataCacheState.Ready)
                return false;
            if (!rankUpgradeAcceptance.HasValue)
                rankUpgradeAcceptance = GlobalInteractionUtility.CanUpgradeResidentKnightRank(Knight, OrderStationHandler.Instance.OrderStationMap, resultOnly: false);
            return rankUpgradeAcceptance.Value;
        }
        set
        {
            rankUpgradeAcceptance = value;
        }
    }

    public readonly LazyMutable<(int, int)> PreferredFurnitureCount;
    public readonly LazyMutable<string> PreferredFurnitureExplanation;

    private float meditationFactor = -1f;
    public float MeditationFactor
    {
        get
        {
            if (DataState != DataCacheState.Ready)
                return -1f;

            if (meditationFactor < 0f)
                meditationFactor = Knight.Pawn.GetStatValue(OARO_ModDefOf.OARO_Stat_MeditationFactor);

            return meditationFactor;
        }
    }

    public DataCache_ResidentKnight_Meditation(ResidentKnight knight)
    {
        Knight = knight;

        RoleExplanationStr = new(refreshFunc: () => Knight?.CurRole?.GetRoleDetailDesc() ?? string.Empty);
        ResonateChivalriesStr = new(refreshFunc: () => RefreshResonateChivalriesStr(Knight));
        PreferredFurnitureCount = new(refreshFunc: () => RefreshPreferredFurnitureCount(Knight));
        PreferredFurnitureExplanation = new(refreshFunc: () => RefreshFurnitureExplanation(Knight));
    }

    protected override DataCacheState RefreshInner()
    {
        if (Knight is null)
            return DataCacheState.Empty;

        meditationFactor = -1f;
        RoleExplanationStr.MarkDirty();
        ResonateChivalriesStr.MarkDirty();
        rankUpgradeAcceptance = null;
        return DataCacheState.Ready;
    }

    private static string RefreshResonateChivalriesStr(ResidentKnight knight)
    {
        IReadOnlyCollection<KnightChivalryDef> allHasChivalryDefs = ResidentPawnsManager.CacheManager?.AllHasChivalriesDefs;
        if (allHasChivalryDefs is null)
            return string.Empty;

        StringBuilder resultSB = new(32);
        foreach (KnightChivalryDef chivalry in knight.Chivalry.resonateChivalries)
        {
            if (resultSB.Length > 0)
            {
                resultSB.Append("  ");
            }
            if (allHasChivalryDefs.Contains(chivalry))
            {
                resultSB.Append(chivalry.LabelCap);
            }
            else
            {
                resultSB.Append(chivalry.LabelCap.Colorize(Color.gray));
            }
        }
        return resultSB.ToString();
    }

    private static (int, int) RefreshPreferredFurnitureCount(ResidentKnight knight)
    {
        int allPreferredBuildingsCount = knight.Chivalry?.AllPreferredBuildings?.Count ?? -1;
        if (allPreferredBuildingsCount < 0)
        {
            return (0, 0);
        }
        if (OrderStationHandler.BuildingHandler.KnightBuildingDefsByChivalry.TryGetValue(knight.Chivalry, out HashSet<ThingDef> curPreferredBuildings))
        {
            return (curPreferredBuildings.Count, allPreferredBuildingsCount);
        }
        return (0, allPreferredBuildingsCount);
    }

    private static string RefreshFurnitureExplanation(ResidentKnight knight)
    {
        List<ThingDef> allPreferredBuildings = knight.Chivalry?.AllPreferredBuildings;
        if (allPreferredBuildings.NullOrEmpty())
        {
            return string.Empty;
        }
        OrderStationHandler.BuildingHandler.KnightBuildingDefsByChivalry.TryGetValue(knight.Chivalry, out HashSet<ThingDef> curPreferredBuildings);
        curPreferredBuildings ??= [];

        StringBuilder sb = new();
        foreach (ThingDef def in allPreferredBuildings)
        {
            if (curPreferredBuildings.Contains(def))
            {
                sb.AppendLine(def.label);
            }
            else
            {
                sb.AppendLine(def.label.Colorize(Color.gray));
            }
        }
        return sb.ToString();
    }
}
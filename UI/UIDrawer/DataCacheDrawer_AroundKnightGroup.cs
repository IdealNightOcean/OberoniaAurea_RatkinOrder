using NightOcean.Utility;
using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using OberoniaAurea_Frame.UI;
using System;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_AroundKnightGroup : DataCacheDrawerBase<DataCache_AroundKnightGroup>, IDisposable
{
    public Color BackgroundColor;
    public readonly EventDispatcher<Action<DataCache_AroundKnightGroup>> OnInvitationButtonClicked = new();

    public DataCacheDrawer_AroundKnightGroup()
    {
        DrawSize = new(615f, 155f);
        BackgroundColor = OARO_ColorLibrary.DimDarkBackground;
    }

    protected override void DrawInner(Vector2 position)
    {
        Rect boxRect = new(position, DrawSize);
        Widgets.DrawBoxSolid(boxRect, BackgroundColor);

        Rect iconRect = new(position.x + DrawSize.x * 0.05f, 0f, DrawSize.y * 0.6f, DrawSize.y * 0.6f);
        iconRect = GenUI.CenteredOnYIn(iconRect, boxRect);

        Rect squadNameRect = boxRect.RightPart(0.45f);
        squadNameRect.xMin = iconRect.xMax + 8f;

        // BusyLevel：x (0.45f~0.6f)
        Rect busyLevelRect = new(position.x + DrawSize.x * 0.45f, position.y, DrawSize.x * 0.15f, DrawSize.y);
        busyLevelRect = busyLevelRect.CenterSegmentOnX(0.9f);

        // Route：x (0.6f~0.8f)
        Rect routeRect = new(position.x + DrawSize.x * 0.6f, position.y, DrawSize.x * 0.2f, DrawSize.y);
        routeRect = routeRect.CenterSegment(xSplitRatio: 0.9f, ySplitRatio: 0.9f);

        // InvitationButton：x (0.8f~1.0f)
        Rect buttonRect = new(position.x + DrawSize.x * 0.8f, position.y, DrawSize.x * 0.1f, DrawSize.y);
        buttonRect = buttonRect.CenterSegmentOnX(0.9f);

        if (DrawData.IsDataValid)
        {
            TextStyle = new(GameFont.Medium, TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabelEllipsesWithOriginalTip(squadNameRect.TopHalf(), DrawData.Group.Branch.Name, TextStyle);
            TextStyle = new(DrawData.Group.RatkinOrder.Color, GameFont.Medium, TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabelEllipsesWithOriginalTip(squadNameRect.BottomHalf(), $" └  {DrawData.Group.RatkinOrder.Name}", TextStyle);

            TextStyle = new(GameFont.Medium, TextAnchor.MiddleCenter);
            OAFrame_Widgets.DrawLabel(busyLevelRect, $"OARO_AroundKnightGroup_{DrawData.Group.CurBusyLevel}".Translate(), TextStyle);

            TextStyle = new(GameFont.Medium, TextAnchor.MiddleCenter);
            OAFrame_Widgets.DrawLabel(routeRect.TopPart(0.4f), DrawData.Group.Source, TextStyle);
            OAFrame_Widgets.DrawLabel(routeRect.CenterSegmentOnY(0.2f), "↓", TextStyle);
            OAFrame_Widgets.DrawLabel(routeRect.BottomPart(0.4f), DrawData.Group.Destination, TextStyle);

            string buttonText = $"{"OAFrame_Invite".Translate()}\n{DrawData.InvisitionChance.ToStringPercent("F0")}";
            if (OARO_Widgets.DefaultTextButton(buttonRect, buttonText))
            {
                Map map = OARO_MapUtility.GetRationalPlayerHomeMap(forQuest: true, canBeSpace: false);
                GlobalInteractionUtility.InviteAroundKnightGroup(DrawData.Group, map);
            }

            TooltipHandler.TipRegion(buttonRect, () => DrawData.InvisitionChanceExplaination.Value ?? string.Empty, 21345447);
        }
        else
        {

            TextStyle = new(Color.gray, GameFont.Medium, TextAnchor.MiddleCenter);
            OAFrame_Widgets.DrawLabel(boxRect, "OARO_StationWin_NoOtherAroundKnightGroup".Translate(), TextStyle);

            /*
            TextStyle = new(GameFont.Medium, TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(squadNameRect.TopHalf(), "--", TextStyle);
            TextStyle = new(GameFont.Medium, TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(squadNameRect.BottomHalf(), " └  --", TextStyle);

            TextStyle = new(GameFont.Medium, TextAnchor.MiddleCenter);
            OAFrame_Widgets.DrawLabel(busyLevelRect, "--", TextStyle);

            TextStyle = new(GameFont.Medium, TextAnchor.MiddleCenter);
            OAFrame_Widgets.DrawLabel(routeRect.TopPart(0.4f), "--", TextStyle);
            OAFrame_Widgets.DrawLabel(routeRect.CenterSegmentOnY(0.2f), "↓", TextStyle);
            OAFrame_Widgets.DrawLabel(routeRect.BottomPart(0.4f), "--", TextStyle);

            string buttonText = $"{"OAFrame_Invite".Translate()}\n--";
            OARO_Widgets.DefaultTextButtonDisableable(buttonRect, buttonText, acceptance: false);
            */
        }
    }

    public void Dispose()
    {
        OnInvitationButtonClicked.Clear();
    }
}

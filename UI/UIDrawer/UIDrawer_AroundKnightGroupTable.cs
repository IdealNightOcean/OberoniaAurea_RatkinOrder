using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea_Frame.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class UIDrawer_AroundKnightGroupTable : UIDrawerBase
{
    public DataCacheDrawer_AroundKnightGroupTable BodyDrawer { get; protected set; }

    public UIDrawer_AroundKnightGroupTable(IList<DataCache_AroundKnightGroup> drawDatas)
    {
        BodyDrawer = new DataCacheDrawer_AroundKnightGroupTable(new DataCacheDrawer_AroundKnightGroup(), drawDatas)
        {
            RowLimit = 5,
            ColumnLimit = 1,
            HorizontalScroll = false,
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };
    }

    public void Draw(Vector2 position)
    {
        Rect boxRect = new(position, DrawSize);

        float headerHeight = Mathf.Max(boxRect.height, 30f);
        Rect headerRect = new(boxRect.x, boxRect.y, boxRect.width, headerHeight);
        Rect tailRect = new(boxRect.x, boxRect.yMax - headerHeight, boxRect.width, headerHeight);

        this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleCenter);
        Rect headingRect = new(boxRect.x, boxRect.y, headerRect.width * 0.45f, headerRect.height);
        OAFrame_Widgets.DrawLabel(headingRect, "OARO_StationWin_GroupInfo".Translate(), TextStyle);

        headingRect = new(headingRect.xMax, boxRect.y, headerRect.width * 0.15f, headerRect.height);
        OAFrame_Widgets.DrawLabel(headingRect, "OARO_StationWin_BusyLevel".Translate(), TextStyle);

        headingRect = new(headingRect.xMax, boxRect.y, headerRect.width * 0.2f, headerRect.height);
        OAFrame_Widgets.DrawLabel(headingRect, "OARO_StationWin_Route".Translate(), TextStyle);

        headingRect = new(headingRect.xMax, boxRect.y, headerRect.width * 0.2f, headerRect.height);
        OAFrame_Widgets.DrawLabel(headingRect, "OARO_SuccessRate".Translate(), TextStyle);

        Rect bodyRect = new(boxRect.x, headerRect.yMax, boxRect.width, boxRect.height - headerHeight * 2f);
        BodyDrawer.SetDrawSizeAspectFit(bodyRect.size);
        BodyDrawer.Draw(bodyRect.position);


    }
}

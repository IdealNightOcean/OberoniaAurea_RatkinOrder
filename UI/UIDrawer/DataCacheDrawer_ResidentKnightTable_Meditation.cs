using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea_Frame.UI;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_ResidentKnightTable_Meditation : UIDrawerBase
{
    public DataCacheDrawer_SelectableList<DataCache_ResidentKnight_Meditation, DataCacheDrawer_ResidentKnight_Meditation> BodyDrawer { get; protected set; }

    public DataCacheDrawer_ResidentKnightTable_Meditation(IList<DataCache_ResidentKnight_Meditation> drawDatas)
    {
        BodyDrawer = new DataCacheDrawer_SelectableList<DataCache_ResidentKnight_Meditation, DataCacheDrawer_ResidentKnight_Meditation>(new DataCacheDrawer_ResidentKnight_Meditation(), drawDatas)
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

        float headerHeight = Mathf.Max(boxRect.height * 0.075f, 30f);
        Rect headerRect = new(boxRect.x, boxRect.y, boxRect.width - 20f, headerHeight);
        Rect bodyRect = new(boxRect.x, headerRect.yMax, boxRect.width, boxRect.height - headerHeight);

        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleCenter);

        Rect portraitAndNameRect = headerRect.LeftPart(0.35f);
        Rect roleIconRect = new(portraitAndNameRect.xMax, headerRect.yMin, headerRect.width * 0.2f, headerRect.height);
        Rect meditationFactorRect = new(roleIconRect.xMax, headerRect.yMin, headerRect.width * 0.225f, headerRect.height);
        Rect meditationPointsRect = new(meditationFactorRect.xMax, headerRect.yMin, headerRect.width * 0.225f, headerRect.height);

        OAFrame_Widgets.DrawLabel(portraitAndNameRect, "OARO_StationWin_Knight".Translate(), TextStyle);
        OAFrame_Widgets.DrawLabel(roleIconRect, "OARO_StationWin_KnightRole".Translate(), TextStyle);
        OAFrame_Widgets.DrawLabel(meditationFactorRect, "OARO_StationWin_MeditationFactor".Translate(), TextStyle);
        OAFrame_Widgets.DrawLabel(meditationPointsRect, "OARO_StationWin_MeditationPoint".Translate(), TextStyle);

        BodyDrawer.SetDrawSize(bodyRect.size);
        BodyDrawer.Draw(bodyRect.position);
    }
}

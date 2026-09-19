using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea_Frame.UI;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_SelectableList_KnightAcademicStage : DataCacheDrawer_SelectableList<DataCache_KnightAcademicStage, DataCacheDrawer_KnightAcademicProgressBar_Stage>
{
    private DataCache_KnightAcademic ParentAcademicData { get; set; }

    public DataCacheDrawer_SelectableList_KnightAcademicStage(DataCacheDrawer_KnightAcademicProgressBar_Stage drawer, IList<DataCache_KnightAcademicStage> drawDatas, DataCache_KnightAcademic parentAcademicData) : base(drawer, drawDatas)
    {
        ParentAcademicData = parentAcademicData;
        Drawer?.SetParentKnightAcademic(ParentAcademicData);
    }

    public override void SetDrawer(DataCacheDrawer_KnightAcademicProgressBar_Stage drawer)
    {
        base.SetDrawer(drawer);
        Drawer?.SetParentKnightAcademic(ParentAcademicData);
    }

    public void SetParentAcademicData(DataCache_KnightAcademic parentAcademicData)
    {
        ParentAcademicData = parentAcademicData;
        Drawer?.SetParentKnightAcademic(ParentAcademicData);
        ResetSelection();
    }

    protected override void DrawEntry(Rect inRect, int dataIndex)
    {
        Drawer.SetDrawData(DrawDatas[dataIndex], isSelected: dataIndex == SelectedIndex);
        Drawer.Draw(inRect.position);

        if (Widgets.ButtonInvisible(inRect))
            SelectItem(dataIndex);

        if (dataIndex == SelectedIndex)
            Widgets.DrawHighlightSelected(inRect);

        else if (Mouse.IsOver(inRect))
            Widgets.DrawHighlight(inRect);
    }
}

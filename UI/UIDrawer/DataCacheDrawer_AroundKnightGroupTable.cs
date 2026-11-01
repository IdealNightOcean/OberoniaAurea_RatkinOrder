using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea_Frame.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_AroundKnightGroupTable : DataCacheDrawer_SelectableList<DataCache_AroundKnightGroup, DataCacheDrawer_AroundKnightGroup>, IDisposable
{
    public DataCacheDrawer_AroundKnightGroupTable(DataCacheDrawer_AroundKnightGroup drawer, IList<DataCache_AroundKnightGroup> drawDatas) : base(drawer, drawDatas)
    {
        Drawer.OnInvitationButtonClicked.Register(OnInvitationGroup);
    }

    private void OnInvitationGroup(DataCache_AroundKnightGroup group)
    {
        if (DrawDatas is null)
            return;

        bool contains = AroundKnightGroupsManager.AroundKnightGroups.Contains(group.Group);
        bool cacheContains = DrawDatas.Contains(group);
        if (contains == cacheContains)
            return;

        if (contains && !cacheContains)
            DrawDatas.Add(group);
        else
            DrawDatas.Remove(group);
    }

    public override void SetDrawer(DataCacheDrawer_AroundKnightGroup drawer)
    {
        Drawer?.OnInvitationButtonClicked.Deregister(OnInvitationGroup);
        base.SetDrawer(drawer);
        Drawer?.OnInvitationButtonClicked.Register(OnInvitationGroup);
    }

    protected override void DrawEntry(Rect inRect, int dataIndex)
    {
        Drawer.BackgroundColor = (dataIndex & 1) == 0 ? OARO_ColorLibrary.DimDarkBackground : OARO_ColorLibrary.MediumDarkBackground;
        base.DrawEntry(inRect, dataIndex);
    }

    public void Dispose()
    {
        Drawer?.OnInvitationButtonClicked.Deregister(OnInvitationGroup);
        GC.SuppressFinalize(this);
    }
}

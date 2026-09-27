using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea_Frame;
using OberoniaAurea_Frame.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_AroundKnightGroupTable : DataCacheDrawer_SelectableList<DataCache_AroundKnightGroup, DataCacheDrawer_AroundKnightGroup>, IDisposable
{
    public readonly EventDispatcher<Action<DataCache_AroundKnightGroup>> OnInvitationButtonClicked = new();

    public DataCacheDrawer_AroundKnightGroupTable(DataCacheDrawer_AroundKnightGroup drawer, IList<DataCache_AroundKnightGroup> drawDatas) : base(drawer, drawDatas)
    {
        drawer?.OnInvitationButtonClicked.Register(OnInvitationButtonClickedHandler);
    }

    public override void SetDrawer(DataCacheDrawer_AroundKnightGroup drawer)
    {
        Drawer?.OnInvitationButtonClicked.Deregister(OnInvitationButtonClickedHandler);
        base.SetDrawer(drawer);
        Drawer?.OnInvitationButtonClicked.Register(OnInvitationButtonClickedHandler);
    }

    protected override void DrawEntry(Rect inRect, int dataIndex)
    {
        Drawer.BackgroundColor = (dataIndex & 1) == 0 ? OARO_ColorLibrary.DimDarkBackground : OARO_ColorLibrary.MediumDarkBackground;
        base.DrawEntry(inRect, dataIndex);
    }

    private void OnInvitationButtonClickedHandler(DataCache_AroundKnightGroup group)
    {
        OnInvitationButtonClicked.Raise(handler => handler(group));
    }

    public void Dispose()
    {
        OnInvitationButtonClicked.Clear();
        Drawer?.OnInvitationButtonClicked.Deregister(OnInvitationButtonClickedHandler);
    }
}

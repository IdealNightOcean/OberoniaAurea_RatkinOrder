using NightOcean.Collection;
using NightOcean.Utility;
using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.UI;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.UI;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder;

public class Window_ResidentKnight_AcademicArrange : OrderWindowBase
{
    private enum TabType
    {
        PawnInfo,
        AcademicProgress,
        VirtueInfo,
    }

    public override Vector2 InitialSize => new(1736f, 926f);

    public Action PostArrangeNewAcademic { get; set; }

    private ResidentKnight Knight { get; }
    public AcademicHandler AcademicHandler { get; }
    private int NoAdditionalCostAcademicCeiling { get; }

    private AcceptanceReport CheckAcademicStageAcceptance { get; set; }

    /*
     * 新字段
     */
    private readonly List<DataCache_KnightAcademic> availableAcademics = [];
    private readonly List<DataCache_KnightVirtue> availableVirtues = [];

    private readonly DataCacheDrawer_SelectableList<DataCache_KnightAcademic, DataCacheDrawer_KnightAcademic> academicListDrawer;
    private readonly DataCacheDrawer_KnightAcademicProgress AcademicProgressDrawer;
    private readonly DataCacheDrawer_SelectableList<DataCache_KnightVirtue, DataCacheDrawer_KnightVirtueProgressBar> virtueProgressListDrawer;
    private readonly DataCacheDrawer_SelectableList<DataCache_KnightVirtue, DataCacheDrawer_KnightVirtue> virtueListDrawer;
    private readonly PaddedList<DataCache_MentorshipStudent> students;
    private readonly DataCacheDrawer_SelectableList<DataCache_MentorshipStudent, DataCacheDrawer_MentorshipStudent> studentsDrawer;

    private readonly UIDrawer_KnightVirtueTable virtueTableDrawer;
    private DataCache_KnightAcademicWithStage selAcademicData;

    private TabType CurTab { get; set; } = TabType.PawnInfo;
    private List<TabRecord> Tabs { get; } = new(3);

    public Window_ResidentKnight_AcademicArrange(ResidentKnight record) : base()
    {
        Knight = record ?? throw new ArgumentNullException(nameof(record));
        AcademicHandler = record.AcademicHandler ?? throw new ArgumentNullException(nameof(AcademicHandler));

        NoAdditionalCostAcademicCeiling = AcademicUtility.GetNoAdditionalCostAcademicCeiling(Knight.CurRank);

        availableAcademics.Capacity = AcademicHandler.Academics.Count;
        HashSet<KnightAcademicDef> academicHash = new(AcademicHandler.Academics.Count);

        foreach (KnightAcademicDef academicDef in AcademicUtility.GetAllActivateAcademicsBySelf(Knight))
        {
            academicHash.Add(academicDef);
            availableAcademics.Add(new DataCache_KnightAcademic(this.Knight, academicDef));
        }

        foreach (KnightAcademicDef academicDef in AcademicHandler.Academics.Keys)
        {
            if (academicHash.Add(academicDef))
            {
                availableAcademics.Add(new DataCache_KnightAcademic(this.Knight, academicDef));
            }
        }

        DataCacheDrawer_KnightAcademic academicEntryDrawer = new();
        academicEntryDrawer.SetDrawSize(new(260f, 94f));
        academicListDrawer = new(academicEntryDrawer, availableAcademics)
        {
            RowLimit = 5,
            ColumnLimit = 1,
            HorizontalScroll = false,
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };

        availableVirtues.Capacity = record.VirtueHandler.Virtues.Count;
        foreach (KnightVirtue virtue in record.VirtueHandler.Virtues)
        {
            availableVirtues.Add(new DataCache_KnightVirtue(this.Knight, virtue));
        }
        virtueProgressListDrawer = new(new DataCacheDrawer_KnightVirtueProgressBar(), availableVirtues)
        {
            RowLimit = 4,
            ColumnLimit = 1,
            HorizontalScroll = false,
            ItemInterval = new(0f, 48f),
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };
        virtueListDrawer = new(new DataCacheDrawer_KnightVirtue(), availableVirtues)
        {
            RowLimit = 3,
            ColumnLimit = 1,
            HorizontalScroll = false,
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };

        students = new(minCount: 2, fillValueFactory: () => DataCache_MentorshipStudent.EmptyData);
        if (MentorshipManager.Instance.TryGetStudentsOfTeacher(Knight, out HashSet<ResidentPawn> studentsOfKnight))
        {
            students.AddRange(studentsOfKnight.Select(student => new DataCache_MentorshipStudent(this.Knight, student)));
        }
        studentsDrawer = new(new DataCacheDrawer_MentorshipStudent(), students)
        {
            RowLimit = 2,
            ColumnLimit = 1,
            HorizontalScroll = false,
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };

        virtueTableDrawer = new();
        virtueTableDrawer.SetKnight(Knight);

        AcademicProgressDrawer = new();

        Tabs =
            [
                new TabRecord(label: "OARO_BranchSquad_All".Translate().CapitalizeFirst(),
                              clickedAction: () => CurTab = TabType.PawnInfo,
                              selected: () => CurTab == TabType.PawnInfo),
                new TabRecord(label: "OARO_BranchSquad_All".Translate().CapitalizeFirst(),
                              clickedAction: () => CurTab = TabType.AcademicProgress,
                              selected: () => CurTab == TabType.AcademicProgress),
                new TabRecord(label: "OARO_BranchSquad_All".Translate().CapitalizeFirst(),
                              clickedAction: () => CurTab = TabType.VirtueInfo,
                              selected: () => CurTab == TabType.VirtueInfo),
            ];
    }

    public override void PreOpen()
    {
        base.PreOpen();
        academicListDrawer.OnSelectedItem.Register(SwitchAcademic);
        academicListDrawer.SelectItem(0);
    }

    public override void Close(bool doCloseSound = true)
    {
        base.Close(doCloseSound);
        PostArrangeNewAcademic = null;
    }

    public override void DoWindowContents(Rect inRect)
    {
        //Rect mainRect = OARO_UIUtility.CenterRect(inRect, 1308f, 695f);
        Rect mainRect = inRect;
        GUI.DrawTexture(mainRect, mainBackground, ScaleMode.StretchToFill);

        Rect mainInnerRect = GenUI.ContractedBy(inRect, 3f); // (1730f,920f)

        if (OARO_UIUtility.DrawCloseX_Corner(mainInnerRect))
        {
            Close();
            return;
        }

        Rect pawnRect = new(mainInnerRect.xMin, mainInnerRect.yMin, 198f, 272f);
        DrawPawnSummary(pawnRect);

        float academicRectHeight = mainInnerRect.height * 0.6f;
        Rect academicRect = new(mainInnerRect.xMin, mainInnerRect.yMax - academicRectHeight, mainInnerRect.width * 0.15f, academicRectHeight);
        academicListDrawer.SetDrawSize(academicRect.size);
        academicListDrawer.Draw(academicRect.position);

        Rect rightRect = mainInnerRect;
        rightRect.xMin = academicRect.xMax;

        Rect tabInfoRect = new(0f, 0f, mainInnerRect.width * 0.85f, mainInnerRect.height * 0.85f);
        tabInfoRect = tabInfoRect.CenteredIn(rightRect);

        Rect tabRect = new(tabInfoRect.xMin, tabInfoRect.yMin - 32f, tabInfoRect.width, 32f);
        TabDrawer.DrawTabs(tabRect, Tabs, maxTabWidth: 140f);

        switch (CurTab)
        {
            case TabType.PawnInfo:
                {
                    DrawPawnInfo(tabInfoRect);
                    break;
                }
            case TabType.AcademicProgress:
                {
                    DrawAcademicInfo(tabInfoRect);

                    break;
                }
            case TabType.VirtueInfo:
                {
                    DrawVirtueInfo(tabInfoRect);
                    break;
                }
            default: break;
        }

        OberoniaAurea_Frame.UI.OAFrame_UIUtility.ResetTextStyleToDefault();
    }

    private void DrawPawnSummary(Rect inRect)
    {
        Rect innerRect = GenUI.ContractedBy(inRect, 2f);
        float innerX = innerRect.xMin;
        float innerY = innerRect.yMin;
        float innerWidth = innerRect.width;
        Rect reusedRect = OARO_UIUtility.CenterRectOnX(innerRect, innerY + 20f, 75f, 75f);
        GUI.DrawTexture(reusedRect, PortraitsCache.Get(Knight.Pawn, reusedRect.size, Rot4.South));

        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.MiddleCenter;
        reusedRect = OARO_UIUtility.CenterRectOnX(innerRect, reusedRect.yMax + 8f, innerWidth, 20f);
        Widgets.Label(reusedRect, Knight.Pawn.NameShortColored);

        reusedRect = OARO_UIUtility.CenterRectOnX(innerRect, innerY + 125f, 114f, 41f);
        DrawRankBackGround(reusedRect);
        Widgets.Label(reusedRect, $"OARO_ResidentKnightRank_{Knight.CurRank}Knight".Translate());

        reusedRect = OARO_UIUtility.CenterRectOnX(innerRect, innerY + 190f, innerWidth, 24f);
        Widgets.Label(reusedRect, "OARO_MeditationPoints".Translate(Knight.MeditationPoints.ToString("F0").Named(KeyLibrary_FormatArgName.Count)));
        reusedRect = OARO_UIUtility.CenterRectOnX(innerRect, reusedRect.yMax, innerWidth, 24f);
        Widgets.Label(reusedRect, "OARO_NoAdditionalCostAcademicCeilingInfo".Translate(AcademicHandler.TotalAcademicLevel.Value, NoAdditionalCostAcademicCeiling));

        OberoniaAurea_Frame.UI.OAFrame_UIUtility.ResetTextStyleToDefault();
    }

    private void DrawPawnInfo(Rect inRect)
    {
        Rect leftRect = inRect.LeftPart(0.55f);

        Rect virtueProgressOutRect = leftRect.BottomPart(0.7f);
        Rect virtueProgressRect = virtueProgressOutRect.CenterSegment(0.75f, 0.8f);
        virtueProgressListDrawer.SetDrawSize(virtueProgressRect.size);
        virtueProgressListDrawer.Draw(virtueProgressRect.position);

        Rect rightRect = inRect.RightPart(0.45f);
        Rect studentsOutRect = rightRect.TopPart(0.6f);
        Rect studentsRect = studentsOutRect.CenterSegment(0.6f, 0.8f);
        studentsDrawer.SetDrawSize(studentsRect.size);
        studentsDrawer.Draw(studentsRect.position);
    }

    private void DrawAcademicInfo(Rect inRect)
    {
        AcademicProgressDrawer.SetDrawSizeAspectFit(inRect.size);
        AcademicProgressDrawer.Draw(inRect.position);
    }

    private void DrawVirtueInfo(Rect inRect)
    {
        Rect listRect = inRect.LeftPart(0.34f);
        listRect = listRect.CenterSegmentOnY(0.75f);
        virtueListDrawer.SetDrawSize(listRect.size);
        virtueListDrawer.Draw(listRect.position);

        Rect tableRect = inRect.RightPart(0.64f);
        tableRect = tableRect.CenterSegmentOnY(0.75f);
        virtueTableDrawer.SetDrawSize(tableRect.size);
        virtueTableDrawer.Draw(tableRect.position);
    }

    private void SwitchAcademic(int oldSelectedIndex, int newSelectedIndex)
    {
        if (oldSelectedIndex == newSelectedIndex)
            return;

        if (newSelectedIndex == -1)
        {
            ClearSelection();
        }
        else
        {
            DataCache_KnightAcademic selAcademicBaseData = academicListDrawer.SelectedItem;
            selAcademicBaseData?.Refresh();
            if (selAcademicBaseData is null || !selAcademicBaseData.IsDataValid)
            {
                ClearSelection();
            }
            else
            {
                selAcademicData = new(selAcademicBaseData.Knight, selAcademicBaseData.Academic);
            }
        }

        AcademicProgressDrawer.SetDrawData(selAcademicData);
    }

    private void ClearSelection()
    {
        selAcademicData = DataCache_KnightAcademicWithStage.EmptyData;
    }

    private void DrawRankBackGround(Rect inRect)
    {
        switch (Knight.CurRank)
        {
            case ResidentKnightRank.Regular:
                {
                    GUI.DrawTexture(inRect, rankBackground_Regular, ScaleMode.StretchToFill);
                    return;
                }
            case ResidentKnightRank.Elite:
                {
                    GUI.DrawTexture(inRect, rankBackground_Elite, ScaleMode.StretchToFill);
                    return;
                }
            case ResidentKnightRank.Honor:
                {
                    GUI.DrawTexture(inRect, rankBackground_Honor, ScaleMode.StretchToFill);
                    return;
                }
            case ResidentKnightRank.Crown:
                {
                    GUI.DrawTexture(inRect, rankBackground_Crown, ScaleMode.StretchToFill);
                    return;
                }
            default: return;
        }
    }

    private static readonly Texture2D mainBackground = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_MainBackground");
    private static readonly Texture2D academicBackground = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_AcademicBackground");
    private static readonly Texture2D stageBackground = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_StageBackground");

    private static readonly Texture2D textLace = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_TextLace");

    private static readonly Texture2D unlockButton = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_UnlockButton");
    private static readonly Texture2D unlockButton_Down = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_UnlockButton_Down");

    private static readonly Texture2D academicCuttingLine = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_AcademicCuttingLine");

    private static readonly Texture2D rankBackground_Regular = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_RankBackground_Regular");
    private static readonly Texture2D rankBackground_Elite = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_RankBackground_Elite");
    private static readonly Texture2D rankBackground_Honor = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_RankBackground_Honor");
    private static readonly Texture2D rankBackground_Crown = ContentFinder<Texture2D>.Get("UI/ResidentKnight/AcademicArrange/OARO_RankBackground_Crown");
}
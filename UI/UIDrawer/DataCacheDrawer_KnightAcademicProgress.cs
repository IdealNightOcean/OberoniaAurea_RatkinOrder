using NightOcean.Utility;
using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.UI;
using RimWorld;
using UnityEngine;
using Verse;
namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_KnightAcademicProgress : DataCacheDrawerBase<DataCache_KnightAcademicWithStage>
{
    private int SelectedStageIndex => stagesListDrawer.SelectedIndex;
    private DataCache_KnightAcademicStage SelectedStage => stagesListDrawer.SelectedItem;

    private readonly DataCacheDrawer_SelectableList_KnightAcademicStage stagesListDrawer;

    public DataCacheDrawer_KnightAcademicProgress()
    {
        DrawSize = new Vector2(1384f, 736f);
        OutlineThickness = 2;

        this.stagesListDrawer = new(
            drawer: new DataCacheDrawer_KnightAcademicProgressBar_Stage(),
            drawDatas: [],
            parentAcademicData: null)
        {
            RowLimit = 1,
            ColumnLimit = 4,
            HorizontalScroll = true,
            LayoutStrategy = ScrollLayoutStrategy.ViewGivenItemAdapt
        };
    }

    public override void SetDrawData(DataCache_KnightAcademicWithStage drawData)
    {
        if (drawData == DrawData)
            return;

        drawData ??= DataCache_KnightAcademicWithStage.EmptyData;
        base.SetDrawData(drawData);

        stagesListDrawer.SetParentAcademicData(DrawData);
    }

    protected override void DrawInner(Vector2 position)
    {
        Rect boxRect = new(position, DrawSize);
        OAFrame_Widgets.DrawBox(boxRect, OARO_ColorLibrary.CommonOutline);

        Rect innerRect = GenUI.ContractedBy(boxRect, OutlineThickness);

        Rect topRect = innerRect.TopHalf();
        Rect bottomRect = innerRect.BottomHalf();

        Rect labelRect = topRect.TopPart(1f / 3f);
        this.TextStyle = new(guiColor: DrawData.Color, fontSize: 40, anchor: TextAnchor.MiddleCenter);
        OAFrame_Widgets.DrawLabel(labelRect, DrawData.IsDataValid ? DrawData.Academic.LabelCap : "---", this.TextStyle);

        float stagesRectHeight = topRect.height * (2f / 3f);
        Rect stagesRect = new(0f, topRect.yMax - stagesRectHeight, topRect.width * 0.92f, stagesRectHeight);
        stagesRect = GenUI.CenteredOnXIn(stagesRect, topRect);
        DrawStages(stagesRect);

        DrawBottom(bottomRect);

    }

    private void DrawStages(Rect inRect)
    {
        Widgets.DrawBox(inRect);
        Rect innerRect = GenUI.ContractedBy(inRect, 1);

        stagesListDrawer.SetDrawSize(innerRect.size);
        stagesListDrawer.Draw(innerRect.position);
    }

    private void DrawBottom(Rect inRect)
    {
        Rect validRect = inRect.CenterSegment(0.85f);
        DataCache_KnightAcademicStage selectedStage = SelectedStage;
        bool isStageValid = selectedStage is not null && selectedStage.IsDataValid;

        Rect descRect = validRect.LeftHalf();
        Rect descLabelRect = descRect.TopPart((1f / 3f));
        Rect descInfoRect = descRect;
        descInfoRect.yMin = descLabelRect.yMax;

        this.TextStyle = new(guiColor: DrawData.Color, fontSize: 30, anchor: TextAnchor.MiddleCenter);
        OAFrame_Widgets.DrawLabel(descLabelRect, isStageValid ? selectedStage.Stage.label : "---", this.TextStyle);

        this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleCenter);
        OAFrame_Widgets.DrawLabel(descInfoRect, isStageValid ? selectedStage.Stage.shortDescription : "---", this.TextStyle);

        Rect unlockRect = validRect.RightHalf();
        Rect unlockPointRect = unlockRect.TopPart((1f / 3f));
        Rect unlockButtonRect = unlockRect;
        unlockButtonRect.yMin = unlockPointRect.yMax;

        if (DrawData.IsDataValid && isStageValid)
        {
            if (selectedStage.StageLevel <= DrawData.StageLevel)
            {
                this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleCenter);
                OAFrame_Widgets.DrawLabel(unlockButtonRect, "OARO_Unlocked".Translate(), this.TextStyle);
            }
            else if (selectedStage.StageLevel == DrawData.StageLevel + 1)
            {
                this.TextStyle = new(fontSize: 30, anchor: TextAnchor.MiddleCenter);
                OAFrame_Widgets.DrawLabel(
                    rect: unlockPointRect,
                    label: "OARO_MeditationPointsSuffix".Translate(DrawData.UpgradePointsCost.ToString("F0").Named(KeyLibrary_FormatArgName.Count)),
                    textStyle: this.TextStyle);
                TooltipHandler.TipRegion(unlockPointRect, () => DrawData.UpgradePointsCostExplanation.Value ?? string.Empty, 325832412);

                if (OARO_Widgets.DefaultTextButtonFittedDisableable(unlockButtonRect, "OARO_Unlock".Translate(), DrawData.CanActiveBySelf))
                {
                    AcceptanceReport acceptance = DrawData.Knight.AcademicHandler.CanUpgradeAcademic(academicDef: DrawData.Academic,
                                                                                                     directly: false,
                                                                                                     resultOnly: false);
                    if (acceptance)
                    {
                        DrawData.Knight.AcademicHandler.UpgradeAcademic(DrawData.Academic);
                    }
                    else
                    {
                        Messages.Message(
                            text: "OARO_CanUpgradeAcademicLevelWithReason".Translate(acceptance.Reason.Named(KeyLibrary_FormatArgName.Reason)),
                            def: MessageTypeDefOf.RejectInput,
                            historical: false);
                    }
                }

                if (DebugSettings.godMode)
                {
                    Text.Font = GameFont.Tiny;
                    Rect devButtonRect = new(unlockButtonRect.xMax + 20f, unlockButtonRect.yMax - 20f, 40f, 20f);
                    if (OARO_Widgets.DefaultTextButtonFitted(devButtonRect, "Dev：直接激活"))
                    {
                        DrawData.Knight.AcademicHandler.UpgradeAcademic(DrawData.Academic, directly: true);
                    }
                }
            }
            else
            {
                this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleCenter);
                OAFrame_Widgets.DrawLabel(unlockButtonRect, "OARO_NeedPreAcademicLevel".Translate(), this.TextStyle);
            }
        }
    }

}
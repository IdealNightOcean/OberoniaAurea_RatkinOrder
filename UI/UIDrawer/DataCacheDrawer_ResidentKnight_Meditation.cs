using NightOcean;
using NightOcean.Utility;
using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea.RatkinOrder.UI;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.UI;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;


namespace OberoniaAurea.RatkinOrder;

public class DataCacheDrawer_ResidentKnight_Meditation : DataCacheDrawerBase<DataCache_ResidentKnight_Meditation>
{
    public Vector2 BaseSize { get; protected set; }
    public Vector2 ExpandedSize { get; protected set; }

    private Vector2 scrollbar_Star;

    public bool DrawExpanded { get; protected set; }

    public readonly EventDispatcher<Action<DataCache_ResidentKnight_Meditation>> OnDismissButtonClicked = new();

    public void SetExpanded(bool expanded)
    {
        if (DrawExpanded != expanded)
        {
            DrawExpanded = expanded;
            DrawSize = DrawExpanded ? ExpandedSize : BaseSize;
        }
    }

    public override bool SetDrawSize(Vector2 size)
    {
        if (size.x > 1E-06f && size.y > 1E-06f)
        {
            BaseSize = size;
            ExpandedSize = new Vector2(size.x, size.y * 4.5f);
            DrawSize = DrawExpanded ? ExpandedSize : BaseSize;
            return true;
        }

        return false;
    }

    protected override void DrawInner(Vector2 position)
    {
        if (DrawData.IsDataValid)
        {
            DrawBaseInfo(position);
        }

        if (DrawExpanded)
        {
            DrawExpandedInfo(new Vector2(position.x, position.y + BaseSize.y - OutlineThickness));
        }

    }

    private void DrawBaseInfo(Vector2 position)
    {
        Rect boxRect = new(position, BaseSize);
        Widgets.DrawBoxSolid(boxRect, OARO_ColorLibrary.MediumDarkBackground);

        Rect innerRect = GenUI.ContractedBy(boxRect, OutlineThickness);

        Rect topRect = innerRect.TopPart(0.65f);

        Rect portraitRect = topRect.LeftPart(0.15f);
        Rect nameRect = new(portraitRect.xMax, topRect.yMin, topRect.width * 0.2f, topRect.height);
        Rect roleIconRect = new(nameRect.xMax, topRect.yMin, topRect.width * 0.2f, topRect.height);
        Rect meditationFactorRect = new(roleIconRect.xMax, topRect.yMin, topRect.width * 0.225f, topRect.height);
        Rect meditationPointsRect = new(meditationFactorRect.xMax, topRect.yMin, topRect.width * 0.225f, topRect.height);
        Rect rankBGRect = topRect.RightPart(0.45f);

        Rect bottomRect = innerRect.BottomPart(0.35f);
        bottomRect.yMin += 1f;

        ResidentKnight knight = DrawData.Knight;
        GUI.DrawTexture(portraitRect, PortraitsCache.Get(knight.Pawn, portraitRect.size, Rot4.South));

        GUI.DrawTexture(roleIconRect, knight.CurRole is null ? OARO_IconLibrary.SmallIdleIcon : knight.CurRole.iconTexture.Texture, ScaleMode.ScaleToFit);

        if (Mouse.IsOver(roleIconRect))
        {
            Widgets.DrawHighlight(roleIconRect);
            TooltipHandler.TipRegion(roleIconRect, () => DrawData.RoleExplanationStr.Value, uniqueId: 36431436);
        }
        if (Widgets.ButtonInvisible(roleIconRect))
        {
            RoleFloatMenu();
        }

        TextStyle = new(DrawData.MeditationFactor < 1f ? ColorLibrary.RedReadable : Color.green, GameFont.Medium, TextAnchor.MiddleCenter);
        OAFrame_Widgets.DrawLabel(meditationFactorRect, DrawData.MeditationFactor.ToStringPercent(), TextStyle);

        TextStyle = new(GameFont.Medium, TextAnchor.MiddleCenter);
        OAFrame_Widgets.DrawLabel(meditationPointsRect, knight.MeditationPoints.ToString("F0"), TextStyle);

        Texture2D buttonTex = OARO_IconLibrary.AttackUpIcon;
        if (OAFrame_Widgets.DefaultTextButtonImageFitted(bottomRect, string.Empty, buttonTex, doMouseoverSound: true))
        {
            DrawExpanded = !DrawExpanded;
        }

        OAFrame_Widgets.DrawLineHorizontal(topRect.BottomLeftCorner(), topRect.width, OARO_ColorLibrary.CommonOutline, OutlineThickness);
        OAFrame_Widgets.DrawBox(boxRect, OARO_ColorLibrary.CommonOutline, OutlineThickness);
    }

    private void DrawExpandedInfo(Vector2 position)
    {
        Rect boxRect = new(position.x, position.y, ExpandedSize.x, ExpandedSize.y - BaseSize.y);

        Rect innerBoxRect = GenUI.ContractedBy(boxRect, OutlineThickness);

        float rowHeight = innerBoxRect.height / 7f;
        ResidentKnight knight = DrawData.Knight;

        Rect leftRowRect = new(innerBoxRect.xMin + 0.1f * innerBoxRect.width, innerBoxRect.y, innerBoxRect.width * 0.4f, rowHeight);
        Rect rightRowRect = new(innerBoxRect.xMin + 0.6f * innerBoxRect.width, leftRowRect.yMax, innerBoxRect.width * 0.4f, rowHeight);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(leftRowRect, "OARO_StationWin_AttachToBranch".Translate(), TextStyle);
        this.TextStyle = new(guiColor: knight.Branch.Color, font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(rightRowRect, knight.Branch.Name, TextStyle);

        leftRowRect = leftRowRect.OffsetVertical(rowHeight);
        rightRowRect = rightRowRect.OffsetVertical(rowHeight);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(leftRowRect, "OARO_StationWin_KnightChivalry".Translate(), TextStyle);
        OAFrame_Widgets.DrawLabel(leftRowRect, knight.Chivalry.LabelCap, TextStyle);

        leftRowRect = leftRowRect.OffsetVertical(rowHeight);
        rightRowRect = rightRowRect.OffsetVertical(rowHeight);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(leftRowRect, "OARO_StationWin_KnightResonateChivalries".Translate(), TextStyle);
        OAFrame_Widgets.DrawLabel(leftRowRect, DrawData.ResonateChivalriesStr.Value, TextStyle);


        leftRowRect = leftRowRect.OffsetVertical(rowHeight);
        rightRowRect = rightRowRect.OffsetVertical(rowHeight);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(leftRowRect, "OARO_StationWin_KnightRank".Translate(), TextStyle);
        this.TextStyle = new(guiColor: knight.CurRank.GetColor(), font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(rightRowRect, $"OARO_ResidentKnightRank_{knight.CurRank}Knight".Translate(), TextStyle);

        Rect rankButtonRect = new(rightRowRect.xMin + rightRowRect.width * 0.5f, rightRowRect.y, rightRowRect.width * 0.375f, rightRowRect.height);
        if (OARO_Widgets.DefaultTextButtonFittedDisableable(
            butRect: rankButtonRect,
            text: "OARO_StationWin_UpgradeRank".Translate(),
            acceptance: DrawData.RankUpgradeAcceptance,
            doMouseoverSound: true))
        {
            Window_ResidentKnight_RankUpgrade rankUpgradeWin = new(knight, OrderStationHandler.Instance.OrderStationMap);
            rankUpgradeWin.PostAcceptAction += DrawData.MarkDirty;
            Find.WindowStack.Add(rankUpgradeWin);
        }

        leftRowRect = leftRowRect.OffsetVertical(rowHeight);
        rightRowRect = rightRowRect.OffsetVertical(rowHeight);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);
        OAFrame_Widgets.DrawLabel(leftRowRect, "OARO_StationWin_PreferredFurniture".Translate(), TextStyle);
        float starSize = Mathf.Min(rightRowRect.width / 6f, rightRowRect.height);
        OARO_UIUtility.DrawStarGroup(rightRowRect, new Vector2(starSize, starSize), 2f, DrawData.PreferredFurnitureCount.Value.Item1, DrawData.PreferredFurnitureCount.Value.Item2, ref scrollbar_Star);
        TooltipHandler.TipRegion(rightRowRect, () => DrawData?.PreferredFurnitureExplanation.Value ?? string.Empty, uniqueId: 6772910);

        leftRowRect = leftRowRect.OffsetVertical(rowHeight * 2f);
        rightRowRect = rightRowRect.OffsetVertical(rowHeight * 2f);
        this.TextStyle = new(font: GameFont.Small, anchor: TextAnchor.MiddleLeft);

        TaggedString resignationDayStr = "OARO_StationWin_ResignationDay".Translate(GenDate.DateFullStringAt(
            absTicks: GenDate.TickGameToAbs(knight.ResignationTick),
            location: Find.WorldGrid.LongLatOf(OrderStationHandler.Instance.OrderStationMap.Tile)));
        OAFrame_Widgets.DrawLabel(leftRowRect, resignationDayStr, TextStyle);

        Rect resignationDayButtonRect = new(rightRowRect.xMin + rightRowRect.width * 0.5f, rightRowRect.y, rightRowRect.width * 0.375f, rightRowRect.height);
        if (OARO_Widgets.DefaultTextButtonFittedDisableable(
            butRect: rankButtonRect,
            text: "OARO_StationWin_PostponeResignation".Translate(),
            acceptance: DrawData.RankUpgradeAcceptance,
            doMouseoverSound: true))
        {
            DrawData.RankUpgradeAcceptance = null;
            AcceptanceReport acceptance = DrawData.RankUpgradeAcceptance;
            if (acceptance)
            {
                Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
                    text: "OARO_StationWin_PostponeResignationConfirm".Translate(knight.Pawn.Named(KeyLibrary_FormatArgName.PAWN), knight.RatkinOrder.NameColored.Named(OARO_KeyLibrary_FormatArgName.OrderName)),
                    ratkinOrder: knight.RatkinOrder,
                    acceptAction: delegate
                    {
                        GlobalInteractionUtility.PostponeResidentKnightkResignation(knight, OARO_MapUtility.GetRationalPlayerHomeMap(forQuest: false));
                        DrawData.MarkDirty();
                    });
                Find.WindowStack.Add(nodeTree);
            }
            else
            {
                Messages.Message(
                    text: "OARO_CanNotPostponeResidentKnightkResignationWithReason".Translate(acceptance.Reason.Named(KeyLibrary_FormatArgName.Reason)),
                    def: MessageTypeDefOf.RejectInput,
                    historical: false);
                DrawData.MarkDirty();
            }
        }
        Rect dismissButtonRect = new(rightRowRect.xMin + rightRowRect.width * 0.5f, rightRowRect.y, rightRowRect.width * 0.375f, rightRowRect.height);
        if (OARO_Widgets.DefaultTextButtonFitted(
            butRect: dismissButtonRect,
            text: "OARO_StationWin_DismissalKnight".Translate(),
            doMouseoverSound: true))
        {
            Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
                              text: "OARO_StationWin_DismissalKnightConfirm".Translate(knight.Pawn.Named(KeyLibrary_FormatArgName.PAWN)),
                              ratkinOrder: knight.RatkinOrder,
                              acceptAction: delegate
                              {
                                  ResidentPawnsManager.Instance.DeregisterKnight(knight.Pawn, ResidentKnightRemovalReason.Player);
                                  OnDismissButtonClicked.Raise(handler => handler(DrawData));
                              });
            Find.WindowStack.Add(nodeTree);
        }

        OAFrame_Widgets.DrawBox(boxRect, OARO_ColorLibrary.CommonOutline, OutlineThickness);
    }

    private void RoleFloatMenu()
    {
        if (!DrawData.IsDataValid)
            return;

        ResidentKnight knight = DrawData.Knight;
        List<FloatMenuOption> options = [];
        int ticksGame = Find.TickManager.TicksGame;
        if (knight.NextRoleChangeableTick > ticksGame)
        {
            int coolingTicksLeft = knight.NextRoleChangeableTick - ticksGame;
            options.Add(new FloatMenuOption("WaitTime".Translate(coolingTicksLeft.ToStringTicksToPeriod()), action: null));
        }
        else
        {
            ResidentRoleManager roleManager = ResidentRoleManager.Instance;
            foreach (ResidentKnightRoleDef roleDef in DefDatabase<ResidentKnightRoleDef>.AllDefsListForReading)
            {
                if (roleManager.TryGetKnightOfRole(roleDef, out ResidentKnight otherRecord))
                {
                    if (otherRecord.NextRoleChangeableTick > ticksGame)
                    {
                        int coolingTicksLeft = knight.NextRoleChangeableTick - ticksGame;
                        options.Add(new FloatMenuOption(
                            label: $"{roleDef.label} ({otherRecord.Pawn.NameShortColored}), " + "WaitTime".Translate(coolingTicksLeft.ToStringTicksToPeriod()),
                            action: null));
                    }
                    else
                    {
                        options.Add(new FloatMenuOption(roleDef.label, action: () => RoleChangeConfirmDialog(roleDef, replaceCurRole: true)));
                    }
                }
                else
                {
                    options.Add(new FloatMenuOption(roleDef.label, action: () => RoleChangeConfirmDialog(roleDef, replaceCurRole: false)));
                }
            }
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    private void RoleChangeConfirmDialog(ResidentKnightRoleDef roleDef, bool replaceCurRole = true)
    {
        if (!DrawData.IsDataValid)
            return;

        ResidentKnight knight = DrawData.Knight;

        StringBuilder sb = new(256);
        ResidentRoleManager.Instance.TryGetKnightOfRole(roleDef, out ResidentKnight roleRecord);
        if (roleRecord is null)
        {
            sb.AppendLine("OARO_StationWin_RoleChangeConfirm".Translate(knight.Pawn.Named(KeyLibrary_FormatArgName.PAWN), roleDef.Named("ROLEDEF")));
        }
        else
        {
            sb.AppendLine("OARO_StationWin_RoleChangeConfirm_Replace".Translate(
                knight.Pawn.Named(KeyLibrary_FormatArgName.PAWN),
                roleRecord.Pawn.Named("OTHER"),
                roleDef.Named("ROLEDEF")));
        }

        sb.AppendLine();
        sb.AppendLine(roleDef.GetRoleDetailDesc());
        Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
            text: sb.ToTaggedString(),
            knight.RatkinOrder,
            acceptAction: delegate
            {
                if (ResidentRoleManager.Instance.TrySetKnightRole(knight.Pawn, roleDef, replaceCurRole: replaceCurRole))
                {
                    DrawData?.MarkDirty();
                }
            });
        Find.WindowStack.Add(nodeTree);
    }
}


public partial class Window_OrderStation
{
    [StaticConstructorOnStartup]
    private class ResidentKnightEntryDrawer
    {
        public const float Width = 426f;
        public const float SummaryHeight = 63f;
        public const float DetailHeight = 288f;

        private Vector2 scrollPosition_GeneralAcademic;
        public Window_OrderStation Parent { get; }
        public Map Map { get; }

        public ResidentKnight Record { get; }
        public AcademicHandler AcademicHandler { get; }
        public KnightAcademicDef HonorAcademicDef { get; }

        private float MeditationFactor { get; }
        public bool ShowDetail { get; set; }
        public LazyMutable<string> RoleExplanationStr { get; }
        public LazyMutable<string> ResonateChivalriesStr { get; }

        public LazyMutable<AcceptanceReport> RankUpgradeAcceptance { get; }
        public LazyMutable<AcceptanceReport> PostponeResignationAcceptance { get; }

        public LazyMutable<(int, int)> PreferredFurnitureCount { get; }
        public LazyMutable<string> PreferredFurnitureExplanation { get; }

        public ResidentKnightEntryDrawer(Window_OrderStation parent, ResidentKnight record, Map map)
        {
            Parent = parent;
            Map = map;
            Record = record;
            AcademicHandler = record.AcademicHandler;
            HonorAcademicDef = record.Branch.HonorDef?.academicDef;

            MeditationFactor = record.Pawn.GetStatValue(OARO_ModDefOf.OARO_Stat_MeditationFactor);

            RoleExplanationStr = new(refreshFunc: () => Record?.CurRole?.GetRoleDetailDesc() ?? string.Empty);
            ResonateChivalriesStr = new(refreshFunc: RefreshResonateChivalriesStr);
            RankUpgradeAcceptance = new(refreshFunc: () => GlobalInteractionUtility.CanUpgradeResidentKnightRank(Record, Map, resultOnly: false));
            PostponeResignationAcceptance = new(refreshFunc: () => GlobalInteractionUtility.CanPostponeResidentKnightkResignation(Record, Map, resultOnly: false));
            PreferredFurnitureCount = new(refreshFunc: RefreshPreferredFurnitureCount);
            PreferredFurnitureExplanation = new(refreshFunc: RefreshFurnitureExplanation);
        }

        public void ChangeShowDetail()
        {
            ShowDetail = !ShowDetail;
        }

        public void ClearCache()
        {
            ShowDetail = false;

            RoleExplanationStr.Reset();
            ResonateChivalriesStr.Reset();
            RankUpgradeAcceptance.Reset();
            PostponeResignationAcceptance.Reset();
            PreferredFurnitureCount.Reset();
            PreferredFurnitureExplanation.Reset();
        }

        public void OnConditionChanged()
        {
            RankUpgradeAcceptance.MarkDirty();
            PostponeResignationAcceptance.MarkDirty();
        }

        public float Draw(Vector2 position)
        {
            Rect summaryRect = new(position.x, position.y, Width, SummaryHeight);
            GUI.DrawTexture(summaryRect, residentKnightSummary);

            Rect summaryInnerRect = GenUI.ContractedBy(summaryRect, 2f);
            float summaryInnerRectX = summaryInnerRect.xMin;
            float summaryInnerRectY = summaryInnerRect.yMin;

            Rect tileRect = summaryInnerRect;
            float titleRectHeight = 36f;
            tileRect.height = titleRectHeight;

            Rect reusedRect = new(tileRect.xMax - 247f, summaryInnerRectY, 247f, titleRectHeight);
            DrawRankBackGround(reusedRect);

            reusedRect = new(tileRect.x + 4f, tileRect.y + 1f, 24f, titleRectHeight - 2f);
            GUI.DrawTexture(reusedRect, PortraitsCache.Get(Record.Pawn, reusedRect.size, Rot4.South));

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleCenter;
            reusedRect = new(summaryInnerRectX + 30f, summaryInnerRectY, 50f, titleRectHeight);
            Widgets.Label(reusedRect, Record.Pawn.NameShortColored);

            reusedRect = OARO_UIUtility.CenterRectOnY(tileRect, summaryInnerRectX + 105f, 45f, titleRectHeight - 2f);
            if (Record.CurRole is not null)
            {
                GUI.DrawTexture(reusedRect, Record.CurRole.iconTexture.Texture, ScaleMode.ScaleToFit);
            }
            else
            {
                GUI.DrawTexture(reusedRect, OARO_IconLibrary.SmallIdleIcon, ScaleMode.ScaleToFit);
            }
            if (Mouse.IsOver(reusedRect))
            {
                Widgets.DrawHighlight(reusedRect);
                TooltipHandler.TipRegion(reusedRect, () => RoleExplanationStr.Value, uniqueId: 36431436);
            }
            if (Widgets.ButtonInvisible(reusedRect))
            {
                RoleFloatMenu();
            }

            reusedRect = new(summaryInnerRectX + 150f, summaryInnerRectY, 85f, titleRectHeight);
            Widgets.Label(reusedRect, MeditationFactor.ToStringPercent().Colorize(MeditationFactor < 1f ? ColorLibrary.RedReadable : Color.green));

            reusedRect = new(summaryInnerRectX + 235f, summaryInnerRectY, 85f, titleRectHeight);
            Widgets.Label(reusedRect, Record.MeditationPoints.ToString("F0"));

            reusedRect = new(summaryInnerRectX + 320f, summaryInnerRectY, 85f, titleRectHeight);
            Widgets.Label(reusedRect, Record.CurRank.GetLabel());

            reusedRect = summaryInnerRect;
            reusedRect.yMin = tileRect.yMax + 1f;
            Rect buttomTextRect = reusedRect;
            buttomTextRect.xMin += 25f;
            if (ShowDetail)
            {
                GUI.DrawTexture(reusedRect, detailButton_Down);
                Text.Font = GameFont.Small;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(buttomTextRect, "OARO_StationWin_ShowDetail".Translate());
                Text.Anchor = TextAnchor.MiddleCenter;
                float bottomY = DrawDetail(new Vector2(position.x, summaryRect.yMax));
                if (Widgets.ButtonInvisible(reusedRect, doMouseoverSound: true))
                {
                    Parent.OnShowDrawerDetailChanged(this);
                    OberoniaAurea_Frame.UI.OAFrame_UIUtility.ResetTextStyleToDefault();
                }

                return bottomY;
            }
            else
            {
                GUI.DrawTexture(reusedRect, detailButton);
                Text.Font = GameFont.Small;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(buttomTextRect, "OARO_StationWin_ShowDetail".Translate());
                Text.Anchor = TextAnchor.MiddleCenter;
                if (Widgets.ButtonInvisible(reusedRect, doMouseoverSound: true))
                {
                    Parent.OnShowDrawerDetailChanged(this);
                }
                OberoniaAurea_Frame.UI.OAFrame_UIUtility.ResetTextStyleToDefault();
                return summaryRect.yMax;
            }
        }

        private float DrawDetail(Vector2 position)
        {
            Rect inRect = new(position.x, position.y, Width, DetailHeight);
            GUI.DrawTexture(inRect, residentKnightDetail);

            inRect = OARO_UIUtility.CenterRectOnX(inRect, inRect.y, 422f, DetailHeight);
            float inRectX = inRect.xMin;
            float inRectY = inRect.yMin;

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleLeft;
            Rect reusedRect = new(inRectX + 32f, inRectY + 4f, 128f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_AttachToBranch".Translate());
            reusedRect = new(inRectX + 32f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_KnightChivalry".Translate());
            reusedRect = new(inRectX + 32f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_KnightResonateChivalries".Translate());
            reusedRect = new(inRectX + 32f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_KnightRank".Translate());

            Rect buttonRect = OARO_UIUtility.CenterRectOnY(reusedRect, inRectX + 335f, 71f, 22f);
            if (OARO_UIUtility.TextButtonImageDisableable(
                butRect: buttonRect,
                label: "OARO_StationWin_UpgradeRank".Translate(),
                acceptance: RankUpgradeAcceptance.Value,
                baseTex: smallButton,
                downTex: smallButton_Down,
                doMouseoverSound: true))
            {
                Window_ResidentKnight_RankUpgrade rankUpgradeWin = new(Record, Map);
                rankUpgradeWin.PostAcceptAction += OnConditionChanged;
                Find.WindowStack.Add(rankUpgradeWin);
            }

            reusedRect = new(inRectX + 32f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_PreferredFurniture".Translate());

            reusedRect = new(inRectX + 32f, inRectY + 140f, 256f, 20f);

            Widgets.Label(reusedRect, "OARO_StationWin_ResignationDay".Translate(
                GenDate.DateFullStringAt(
                    absTicks: GenDate.TickGameToAbs(Record.ResignationTick),
                    location: Find.WorldGrid.LongLatOf(Map.Tile))));
            buttonRect = OARO_UIUtility.CenterRectOnY(reusedRect, inRectX + 264f, 71f, 22f);
            if (OARO_UIUtility.TextButtonImage(buttonRect, "OARO_StationWin_DismissalKnight".Translate(), smallButton, smallButton_Down, doMouseoverSound: true))
            {
                Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
                    text: "OARO_StationWin_DismissalKnightConfirm".Translate(Record.Pawn.Named(KeyLibrary_FormatArgName.PAWN)),
                    ratkinOrder: Record.RatkinOrder,
                    acceptAction: delegate
                    {
                        ResidentPawnsManager.Instance.DeregisterKnight(Record.Pawn, ResidentKnightRemovalReason.Player);
                        Parent.OnShowDrawerDetailChanged(this);
                        Parent.ResidentKnightDrawers.Remove(this);
                    });
                Find.WindowStack.Add(nodeTree);
            }
            buttonRect = OARO_UIUtility.CenterRectOnY(reusedRect, inRectX + 335f, 71f, 22f);
            if (OARO_UIUtility.TextButtonImageDisableable(buttonRect,
                label: "OARO_StationWin_PostponeResignation".Translate(),
                acceptance: PostponeResignationAcceptance.Value,
                baseTex: smallButton,
                downTex: smallButton_Down,
                doMouseoverSound: true))
            {
                AcceptanceReport acceptance = GlobalInteractionUtility.CanPostponeResidentKnightkResignation(Record, Map, resultOnly: false);
                if (acceptance)
                {
                    Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
                        text: "OARO_StationWin_PostponeResignationConfirm".Translate(Record.Pawn.Named(KeyLibrary_FormatArgName.PAWN), Record.RatkinOrder.NameColored.Named(OARO_KeyLibrary_FormatArgName.OrderName)),
                        ratkinOrder: Record.RatkinOrder,
                        acceptAction: delegate
                        {
                            GlobalInteractionUtility.PostponeResidentKnightkResignation(Record, Map);
                            OnConditionChanged();
                        });
                    Find.WindowStack.Add(nodeTree);
                }
                else
                {
                    Messages.Message("OARO_CanNotPostponeResidentKnightkResignationWithReason".Translate(acceptance.Reason.Named(KeyLibrary_FormatArgName.Reason)), MessageTypeDefOf.RejectInput, historical: false);
                    OnConditionChanged();
                }
            }

            reusedRect = new(inRectX + 260f, inRectY + 4f, 128f, 20f);
            Widgets.Label(reusedRect, Record.Branch.NameColored);
            reusedRect = new(inRectX + 260f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, Record.Chivalry.LabelCap);
            reusedRect = new(inRectX + 260f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, ResonateChivalriesStr.Value);
            reusedRect = new(inRectX + 260f, reusedRect.yMax + 6f, 128f, 20f);
            Widgets.Label(reusedRect, $"OARO_ResidentKnightRank_{Record.CurRank}Knight".Translate().Colorize(Record.CurRank.GetColor()));

            reusedRect = new(inRectX + 260f, reusedRect.yMax + 6f, 128f, 20f);
            Rect starRect = OARO_UIUtility.CenterRectOnY(reusedRect, reusedRect.xMin, 18f, 18f);
            float starRectX = starRect.xMin;
            float starRectY = starRect.yMin;
            int starCount = 0;
            while (starCount < 6 && starCount < PreferredFurnitureCount.Value.Item1)
            {
                starCount++;
                starRect = new(starRectX, starRectY, 18f, 18f);
                starRectX += 20f;
                GUI.DrawTexture(starRect, OARO_IconLibrary.StarWhite, ScaleMode.ScaleToFit);
            }
            while (starCount < 6 && starCount < PreferredFurnitureCount.Value.Item2)
            {
                starCount++;
                starRect = new(starRectX, starRectY, 18f, 18f);
                starRectX += 20f;
                OAFrame_Widgets.DrawTextureWithColor(starRect, OARO_IconLibrary.StarWhite, color: Color.black);
            }
            TooltipHandler.TipRegion(reusedRect, () => PreferredFurnitureExplanation.Value, uniqueId: 59748631);

            Text.Anchor = TextAnchor.MiddleCenter;
            reusedRect = new(inRectX + 260f, inRectY + 164f, 80f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_HonorAcademic".Translate());
            reusedRect = new(inRectX + 240f, reusedRect.yMax + 8f, 100f, 20f);


            if (HonorAcademicDef is null)
            {
                Widgets.Label(reusedRect, "None".Translate());

                reusedRect = new(inRectX + 260, inRectY + 226f, 128f, 22f);
                GUI.DrawTexture(reusedRect, BaseContent.BlackTex);
            }
            else
            {
                BranchHonorDef honorDef = Record.Branch.HonorDef;
                Widgets.Label(reusedRect, HonorAcademicDef.label.Colorize(honorDef.color));
                reusedRect = new(inRectX + 320f, inRectY + 164f, 90f, 55f);
                GUI.DrawTexture(reusedRect, honorDef.iconTexture.Texture, ScaleMode.ScaleToFit);

                float honorAcademicProgress = AcademicHandler.GetAcademicLevel(HonorAcademicDef) / (float)HonorAcademicDef.MaxStageLevel;
                reusedRect = new(inRectX + 260, inRectY + 226f, 128f, 22f);
                OAFrame_Widgets.FillableBar(reusedRect, honorAcademicProgress, honorDef.color);
            }

            Text.Anchor = TextAnchor.MiddleCenter;
            reusedRect = new(inRectX + 255, inRectY + 238f, 142f, 43f);
            if (OARO_UIUtility.TextButtonImage(
                butRect: reusedRect,
                label: "OARO_StationWin_ArrangeAcademic".Translate(),
                baseTex: academicButton,
                downTex: academicButton_Down,
                doMouseoverSound: true))
            {
                Window_ResidentKnight_AcademicArrange academicArrangeWin = new(Record);
                academicArrangeWin.PostArrangeNewAcademic += RankUpgradeAcceptance.MarkDirty;
                Find.WindowStack.Add(academicArrangeWin);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            reusedRect = new(inRectX + 32f, inRectY + 164f, 256f, 20f);
            Widgets.Label(reusedRect, "OARO_StationWin_GenealAcademic".Translate());
            Rect academicRect = Rect.MinMaxRect(inRectX + 32f, reusedRect.yMax + 8f, inRectX + (32f + 180f), inRect.yMax - 2f);
            float entryX = academicRect.xMin;
            float entryY = academicRect.yMin;
            float entryHeight = 22f;
            Rect academicViewRect = academicRect;
            float entryWidth = academicViewRect.width;
            academicViewRect.height = (AcademicHandler.Academics.Count + 1) * entryHeight;

            Widgets.BeginScrollView(academicRect, ref scrollPosition_GeneralAcademic, academicViewRect, showScrollbars: false);
            foreach (KeyValuePair<KnightAcademicDef, int> kv in AcademicHandler.Academics)
            {
                Vector2 entryPos = new(entryX, entryY);
                entryY += entryHeight;
                DrawGeneralAcademic(entryPos, kv.Key, kv.Value);
            }
            Widgets.EndScrollView();

            OberoniaAurea_Frame.UI.OAFrame_UIUtility.ResetTextStyleToDefault();
            return inRect.yMax;
        }

        private static void DrawGeneralAcademic(Vector2 position, KnightAcademicDef academicDef, int academicLevel)
        {
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.MiddleLeft;
            Rect textRect = new(position.x, position.y + 1f, 75f, 20f);
            Widgets.LabelEllipses(textRect, academicDef.label);

            Rect levelRect = new(textRect.xMax + 2f, position.y + 1f, 85f, 20f);
            GUI.DrawTexture(levelRect, BaseContent.BlackTex);
            levelRect = GenUI.ContractedBy(levelRect, 2f);

            float paneWidth = levelRect.width / academicDef.MaxStageLevel;
            float paneInterval = paneWidth * 0.33f;
            paneWidth *= 0.67f;

            float paneX = levelRect.x;
            float paneY = levelRect.y;
            float paneHeight = levelRect.height;

            for (int i = 0; i < academicLevel; i++)
            {
                Rect paneRect = new(paneX, paneY, paneWidth, paneHeight);
                paneX += (paneWidth + paneInterval);
                GUI.DrawTexture(paneRect, BaseContent.WhiteTex);
            }
        }

        private void DrawRankBackGround(Rect inRect)
        {
            switch (Record.CurRank)
            {
                case ResidentKnightRank.Regular:
                    {
                        GUI.DrawTexture(inRect, rankBackGround_RegularS, ScaleMode.StretchToFill);
                        return;
                    }
                case ResidentKnightRank.Elite:
                    {
                        GUI.DrawTexture(inRect, rankBackGround_EliteS, ScaleMode.StretchToFill);
                        return;
                    }
                case ResidentKnightRank.Honor:
                    {
                        GUI.DrawTexture(inRect, rankBackGround_HonorS, ScaleMode.StretchToFill);
                        return;
                    }
                case ResidentKnightRank.Crown:
                    {
                        GUI.DrawTexture(inRect, rankBackGround_CrownS, ScaleMode.StretchToFill);
                        return;
                    }
                default: return;
            }
        }

        private string RefreshResonateChivalriesStr()
        {
            IReadOnlyCollection<KnightChivalryDef> allHasChivalryDefs = ResidentPawnsManager.CacheManager?.AllHasChivalriesDefs;
            if (allHasChivalryDefs is null)
                return string.Empty;

            StringBuilder resultSB = new(32);
            foreach (KnightChivalryDef chivalry in Record.Chivalry.resonateChivalries)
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

        private (int, int) RefreshPreferredFurnitureCount()
        {
            int allPreferredBuildingsCount = Record.Chivalry?.AllPreferredBuildings?.Count ?? -1;
            if (allPreferredBuildingsCount < 0)
            {
                return (0, 0);
            }
            if (OrderStationHandler.BuildingHandler.KnightBuildingDefsByChivalry.TryGetValue(Record.Chivalry, out HashSet<ThingDef> curPreferredBuildings))
            {
                return (curPreferredBuildings.Count, allPreferredBuildingsCount);
            }
            return (0, allPreferredBuildingsCount);
        }

        private string RefreshFurnitureExplanation()
        {
            List<ThingDef> allPreferredBuildings = Record.Chivalry?.AllPreferredBuildings;
            if (allPreferredBuildings.NullOrEmpty())
            {
                return string.Empty;
            }
            OrderStationHandler.BuildingHandler.KnightBuildingDefsByChivalry.TryGetValue(Record.Chivalry, out HashSet<ThingDef> curPreferredBuildings);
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

        private void RoleFloatMenu()
        {
            List<FloatMenuOption> options = [];
            int ticksGame = Find.TickManager.TicksGame;
            if (Record.NextRoleChangeableTick > ticksGame)
            {
                int coolingTicksLeft = Record.NextRoleChangeableTick - ticksGame;
                options.Add(new FloatMenuOption("WaitTime".Translate(coolingTicksLeft.ToStringTicksToPeriod()), action: null));
            }
            else
            {
                ResidentRoleManager roleManager = ResidentRoleManager.Instance;
                foreach (ResidentKnightRoleDef roleDef in DefDatabase<ResidentKnightRoleDef>.AllDefsListForReading)
                {
                    if (roleManager.TryGetKnightOfRole(roleDef, out ResidentKnight otherRecord))
                    {
                        if (otherRecord.NextRoleChangeableTick > ticksGame)
                        {
                            int coolingTicksLeft = Record.NextRoleChangeableTick - ticksGame;
                            options.Add(new FloatMenuOption(
                                label: $"{roleDef.label} ({otherRecord.Pawn.NameShortColored}), " + "WaitTime".Translate(coolingTicksLeft.ToStringTicksToPeriod()),
                                action: null));
                        }
                        else
                        {
                            options.Add(new FloatMenuOption(roleDef.label, action: () => RoleChangeConfirmDialog(roleDef, replaceCurRole: true)));
                        }
                    }
                    else
                    {
                        options.Add(new FloatMenuOption(roleDef.label, action: () => RoleChangeConfirmDialog(roleDef, replaceCurRole: false)));
                    }
                }
            }

            Find.WindowStack.Add(new FloatMenu(options));
        }

        private void RoleChangeConfirmDialog(ResidentKnightRoleDef roleDef, bool replaceCurRole = true)
        {
            StringBuilder sb = new(256);
            ResidentRoleManager.Instance.TryGetKnightOfRole(roleDef, out ResidentKnight roleRecord);
            if (roleRecord is null)
            {
                sb.AppendLine("OARO_StationWin_RoleChangeConfirm".Translate(Record.Pawn.Named(KeyLibrary_FormatArgName.PAWN), roleDef.Named("ROLEDEF")));
            }
            else
            {
                sb.AppendLine("OARO_StationWin_RoleChangeConfirm_Replace".Translate(
                    Record.Pawn.Named(KeyLibrary_FormatArgName.PAWN),
                    roleRecord.Pawn.Named("OTHER"),
                    roleDef.Named("ROLEDEF")));
            }

            sb.AppendLine();
            sb.AppendLine(roleDef.GetRoleDetailDesc());
            Dialog_NodeTreeWithRatkinOrderInfo nodeTree = OARO_UIUtility.DefaultConfirmDiaNodeTreeWithRatkinOrderInfo(
                text: sb.ToTaggedString(),
                Record.RatkinOrder,
                acceptAction: delegate
                {
                    if (ResidentRoleManager.Instance.TrySetKnightRole(Record.Pawn, roleDef, replaceCurRole: replaceCurRole))
                    {
                        RoleExplanationStr.MarkDirty();
                    }
                });
            Find.WindowStack.Add(nodeTree);
        }


        private static readonly Texture2D residentKnightSummary = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_KnightSummary");
        private static readonly Texture2D residentKnightDetail = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_KnightDetail");

        private static readonly Texture2D detailButton = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_DetailButton");
        private static readonly Texture2D detailButton_Down = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_DetailButton_Down");

        private static readonly Texture2D smallButton = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_SmallButton");
        private static readonly Texture2D smallButton_Down = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_SmallButton_Down");

        private static readonly Texture2D academicButton = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_AcademicButton");
        private static readonly Texture2D academicButton_Down = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_AcademicButton_Down");

        private static readonly Texture2D rankBackGround_RegularS = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_RankBackground_RegularS");
        private static readonly Texture2D rankBackGround_EliteS = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_RankBackground_EliteS");
        private static readonly Texture2D rankBackGround_HonorS = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_RankBackground_HonorS");
        private static readonly Texture2D rankBackGround_CrownS = ContentFinder<Texture2D>.Get("UI/OrderStation/ResidentKnight/OARO_RankBackground_CrownS");
    }
}
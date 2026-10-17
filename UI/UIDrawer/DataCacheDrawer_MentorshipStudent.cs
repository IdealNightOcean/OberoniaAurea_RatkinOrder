using NightOcean.Utility;
using OberoniaAurea.RatkinOrder.DataCache;
using OberoniaAurea_Frame.DataLibrary;
using OberoniaAurea_Frame.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace OberoniaAurea.RatkinOrder.UI;

public class DataCacheDrawer_MentorshipStudent : DataCacheDrawerBase<DataCache_MentorshipStudent>
{
    public DataCacheDrawer_MentorshipStudent()
    {
        DrawSize = new(328f, 114f);
        OutlineThickness = 2;
    }

    protected override void DrawInner(Vector2 position)
    {
        Rect boxRect = new(position, DrawSize);
        Rect innerBoxRect = GenUI.ContractedBy(boxRect, OutlineThickness); //标准大约(320f,106f);

        Rect portraitRect = new(0f, 0f, innerBoxRect.width * 0.25f, innerBoxRect.height * 0.7f);
        portraitRect = portraitRect.MoveTo(innerBoxRect.position);

        Rect nameRect = innerBoxRect.BottomPart(0.3f);
        nameRect.width *= 0.3f;

        Rect relationRect = nameRect.MoveTo(nameRect.xMax, nameRect.yMin);

        Rect infoRect = innerBoxRect.RightPart(0.65f);
        infoRect.yMax = portraitRect.yMax;

        Rect taughtableCountRect = infoRect.TopHalf();
        Rect dailyTutoringSuccessChanceRect = infoRect.BottomHalf();

        if (DrawData.IsDataValid)
        {
            GUI.DrawTexture(position: portraitRect, image: PortraitsCache.Get(DrawData.Student.Pawn, portraitRect.size, Rot4.South));

            this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(nameRect, DrawData.Student.Pawn.NameShortColored, this.TextStyle);

            this.TextStyle = new(guiColor: DrawData.RelationBetweenEach.s2t > 0 ? Color.green : ColorLibrary.RedReadable,
                                 font: GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(rect: relationRect,
                                      label: $"{DrawData.RelationBetweenEach.s2t.ToStringWithSign()} ({DrawData.RelationBetweenEach.t2s.ToStringWithSign()})",
                                      textStyle: this.TextStyle);

            this.TextStyle = new(GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(
                rect: taughtableCountRect,
                label: "OARO_MentorshipStudent_TaughtableCount".Translate(
                    DrawData.TaughtableAcademicsCount.ToString()
                                                     .Colorize(Color.green)
                                                     .Named(KeyLibrary_FormatArgName.Count)),
                textStyle: this.TextStyle);
            OAFrame_Widgets.DrawLabel(
                rect: dailyTutoringSuccessChanceRect,
                label: "OARO_MentorshipStudent_DailyTutoringSuccessChance".Translate(
                    DrawData.DailyTutoringSuccessChance.ToStringPercent()
                                                       .Colorize(Color.green)
                                                       .Named(KeyLibrary_FormatArgName.Chance)),
                textStyle: this.TextStyle);
        }
        else
        {
            GUI.DrawTexture(position: portraitRect, image: IconLibrary_OAFrame.InsertPawnIcon);

            this.TextStyle = new(font: GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(nameRect, "OARO_MentorshipStudent_UnkownStudent".Translate(), this.TextStyle);

            this.TextStyle = new(guiColor: Color.gray, font: GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(relationRect, "0 (0)", this.TextStyle);

            this.TextStyle = new(GameFont.Medium, anchor: TextAnchor.MiddleLeft);
            OAFrame_Widgets.DrawLabel(
                rect: taughtableCountRect,
                label: "OARO_MentorshipStudent_TaughtableCountN".Translate(),
                textStyle: this.TextStyle);
            OAFrame_Widgets.DrawLabel(
                rect: dailyTutoringSuccessChanceRect,
                label: "OARO_MentorshipStudent_DailyTutoringSuccessChance".Translate(
                    0f.ToStringPercent()
                      .Colorize(Color.gray)
                      .Named(KeyLibrary_FormatArgName.Chance)),
                textStyle: this.TextStyle);
        }
    }
}

using NightOcean;
using OberoniaAurea.RatkinOrder.Utility;
using OberoniaAurea_Frame;
using System.Collections.Generic;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_MentorshipStudent : DataCacheBase
{
    public ResidentKnight Teacher { get; private set; }
    public ResidentPawn Student { get; private set; }

    public (int s2t, int t2s) RelationBetweenEach { get; private set; } = (0, 0);

    public float DailyTutoringSuccessChance { get; private set; }

    public LazyMutable<string> DailyTutoringSuccessChanceExplanation { get; }


    public List<(KnightAcademicDef def, int targetLevel)> TaughtableAcademics { get; } = [];
    public int TaughtableAcademicsCount => TaughtableAcademics.Count;

    public static DataCache_MentorshipStudent EmptyData => new(teacher: null, student: null);

    public DataCache_MentorshipStudent(ResidentKnight teacher, ResidentPawn student)
    {
        this.Teacher = teacher;
        this.Student = student;

        DailyTutoringSuccessChanceExplanation = new(refreshFunc: RefreshDailyTutoringSuccessChanceExplanation);
    }

    protected override DataCacheState RefreshInner()
    {
        if (Student is null || Teacher is null)
            return DataCacheState.Empty;

        TaughtableAcademics.Clear();
        TaughtableAcademics.AddRange(AcademicUtility.GetHigherAcademicsThanB(Teacher, Student));
        DailyTutoringSuccessChance = AcademicUtility.GetDailyTutoringSuccessChance(Teacher, Student.Pawn, resultOnly: true, out _);
        DailyTutoringSuccessChanceExplanation.MarkDirty();
        RelationBetweenEach = (Student.Pawn.relations.OpinionOf(Teacher.Pawn), Teacher.Pawn.relations.OpinionOf(Student.Pawn));

        return DataCacheState.Ready;
    }

    private string RefreshDailyTutoringSuccessChanceExplanation()
    {
        if (!IsDataValid)
            return string.Empty;

        DailyTutoringSuccessChance = AcademicUtility.GetDailyTutoringSuccessChance(Teacher, Student.Pawn, resultOnly: false, out string dailyTutoringSuccessChanceExplanation);
        return dailyTutoringSuccessChanceExplanation;
    }
}

using OberoniaAurea_Frame;
using System.Collections.Generic;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_KnightAcademicWithStage : DataCache_KnightAcademic
{
    public readonly List<DataCache_KnightAcademicStage> StagesDatas = [];

    public static DataCache_KnightAcademicWithStage EmptyData => new(null, null);

    public DataCache_KnightAcademicWithStage(ResidentKnight knight, KnightAcademicDef academic) : base(knight, academic) { }

    protected override DataCacheState RefreshInner()
    {
        DataCacheState dataState = base.RefreshInner();
        if (dataState != DataCacheState.Ready)
            return dataState;

        StagesDatas.Clear();
        StagesDatas.Capacity = Academic.MaxStageLevel;

        List<ResidentKnightAcademicStage> academicStages = Academic.academicStages;
        for (int i = 0; i < academicStages.Count; i++)
        {
            StagesDatas.Add(new DataCache_KnightAcademicStage(Academic, i + 1));
        }

        return DataCacheState.Ready;
    }
}
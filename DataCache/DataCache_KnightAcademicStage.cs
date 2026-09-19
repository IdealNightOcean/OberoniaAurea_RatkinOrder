using OberoniaAurea_Frame;
using UnityEngine;

namespace OberoniaAurea.RatkinOrder.DataCache;

public class DataCache_KnightAcademicStage : DataCacheBase
{
    public KnightAcademicDef Academic { get; }
    public int StageLevel { get; private set; }
    public ResidentKnightAcademicStage Stage { get; private set; }

    public DataCache_KnightAcademicStage(KnightAcademicDef academic, int stageLevel)
    {
        Academic = academic;
        if (academic is not null)
            StageLevel = Mathf.Clamp(stageLevel, 0, Academic.MaxStageLevel);
    }

    protected override DataCacheState RefreshInner()
    {
        if (Academic is null)
            return DataCacheState.Empty;

        Stage = Academic.GetStage(StageLevel);

        StageLevel = Mathf.Clamp(StageLevel, 0, Academic.MaxStageLevel);
        return DataCacheState.Ready;
    }
}

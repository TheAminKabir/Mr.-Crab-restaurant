using UnityEngine;

namespace KrustyRush
{
    [System.Serializable]
    public sealed class CookingTimingController
    {
        [Range(.2f,.8f)] public float center=.77f;
        [Range(0,.5f)] public float goodWidth=.32f, perfectWidth=.12f;
        [Range(0,.5f)] public float grillReduction=.1f;
        public float Progress { get; private set; }
        float duration;

        public void Begin(RecipeSO recipe,LevelConfigSO level)
        {
            duration=recipe.duration/level.timingSpeedMultiplier;
            if (level.improvedGrill && recipe.station==StationType.Grill) duration*=1-grillReduction;
            Progress=0;
        }

        public bool Advance(float seconds)
        {
            Progress=Mathf.Min(1,Progress+seconds/duration);
            return Progress>=1;
        }

        public CookingQuality Grade(float position)
        {
            float offset=Mathf.Abs(position-center);
            if (offset<=perfectWidth/2) return CookingQuality.Perfect;
            if (offset<=goodWidth/2) return CookingQuality.Good;
            return CookingQuality.Normal;
        }
    }
}

using System.Collections.Generic;

namespace FireDrill
{
    public struct DrillActionItem
    {
        public bool ok;
        public string text;
    }

    public class DrillResultData
    {
        public bool passed;
        public string failReason;
        public float score;
        public float elapsedSeconds;
        public int stars;
        public int hazardContacts;
        public int wrongActions;
        public float minAir;
        public float fpsAvg;
        public float fpsMin;
        public List<DrillActionItem> actions = new List<DrillActionItem>();
    }

    /// <summary>Builds the final drill result, score, star rating, and action checklist.</summary>
    public static class DrillResultBuilder
    {
        public static DrillResultData Build(
            bool reachedAssemblyPoint,
            string failReason,
            float elapsedSeconds,
            int hazardContacts,
            int wrongActions,
            bool touchedBag,
            bool touchedFire,
            bool reachedDoorB,
            bool stayedUnderSmoke,
            float minAir,
            float fpsAvg,
            float fpsMin,
            TuningConfig tuning)
        {
            float score = DrillMath.Score(
                hazardContacts,
                wrongActions,
                elapsedSeconds,
                tuning.scoreTimeGraceSeconds,
                tuning.scoreBase,
                tuning.scoreHazardPenalty,
                tuning.scoreWrongActionPenalty,
                tuning.scoreTimePenaltyPerSecond);

            bool passed = string.IsNullOrEmpty(failReason)
                && reachedDoorB
                && DrillMath.IsPass(reachedAssemblyPoint, score, tuning.passScore);
            if (!passed && string.IsNullOrEmpty(failReason))
            {
                if (!reachedDoorB)
                {
                    failReason = UiText.FailMissedExit;
                }
                else if (!reachedAssemblyPoint)
                {
                    failReason = UiText.FailNotReachedAssemblyPoint;
                }
                else
                {
                    failReason = UiText.FailLowScore;
                }
            }

            int stars = DrillMath.Stars(score, passed, tuning.star3Score, tuning.star2Score, tuning.star1Score);

            var result = new DrillResultData
            {
                passed = passed,
                failReason = failReason ?? string.Empty,
                score = score,
                elapsedSeconds = elapsedSeconds,
                stars = stars,
                hazardContacts = hazardContacts,
                wrongActions = wrongActions,
                minAir = minAir,
                fpsAvg = fpsAvg,
                fpsMin = fpsMin
            };

            result.actions.Add(new DrillActionItem
            {
                ok = !touchedBag,
                text = !touchedBag ? UiText.ActionAvoidedBag : UiText.ActionTouchedBag
            });
            result.actions.Add(new DrillActionItem
            {
                ok = !touchedFire,
                text = !touchedFire ? UiText.ActionAvoidedFire : UiText.ActionTouchedFire
            });
            result.actions.Add(new DrillActionItem
            {
                ok = reachedDoorB,
                text = reachedDoorB ? UiText.ActionUsedDoorB : UiText.ActionMissedDoorB
            });
            result.actions.Add(new DrillActionItem
            {
                ok = stayedUnderSmoke,
                text = stayedUnderSmoke ? UiText.ActionAvoidedSmoke : UiText.ActionBreathedSmoke
            });

            return result;
        }
    }
}

using UnityEngine;

namespace PsigenVision.Utilities
{
    [System.Serializable]
    public struct ScaledLerpConfig
    {
        [SerializeField] private float scaleFactor;
        [SerializeField] private AnimationCurve scaleCurve;
        [SerializeField] private LerpConfig motionLerpConfig;

        public void ChangeRateValue(float rateValue) => motionLerpConfig.ChangeRateValue(rateValue);
        
        public WaitForSeconds NextDelay => motionLerpConfig.NextDelay;
        public float NextDelayInSeconds => motionLerpConfig.NextDelayInSeconds;
        public bool HasDelay => motionLerpConfig.HasDelay;

        public float EvaluatedFixedTimeProgress(ref float progress, ref float scaleFactor)
        {
            var curvedProgress = motionLerpConfig.EvaluatedFixedTimeProgress(ref progress);
            scaleFactor = this.scaleFactor * scaleCurve.Evaluate(progress);
            return curvedProgress;
        }

        public float EvaluatedFixedSpeedProgress(float targetValueToReach, ref float progress, ref float scaleFactor)
        {
            var curvedProgress = motionLerpConfig.EvaluatedFixedSpeedProgress(targetValueToReach, ref progress);
            scaleFactor = this.scaleFactor * scaleCurve.Evaluate(progress);
            return curvedProgress;
        }

        public ScaledLerpConfig(float scaleFactor, AnimationCurve scaleCurve, LerpConfig motionLerpConfig)
        {
            this.scaleFactor = scaleFactor;
            this.scaleCurve = scaleCurve;
            this.motionLerpConfig = motionLerpConfig;
        }

        public ScaledLerpConfig(float scaleFactor, AnimationCurve scaleCurve, float rateValue, LerpConfig.RateType rateType,
            AnimationCurve motionCurve, Bounds1D delay)
        {
            this.scaleFactor = scaleFactor;
            this.scaleCurve = scaleCurve;
            this.motionLerpConfig = new(rateValue, rateType, motionCurve, delay);
        }
    }
}
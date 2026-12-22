using UnityEngine;

namespace PsigenVision.Utilities
{
    [System.Serializable]
    public struct LerpConfig
    {
        [SerializeField] private float rateValue;
        [SerializeField] private RateType rateType;
        [SerializeField] private AnimationCurve motionCurve;
        [SerializeField] private Bounds1D delay;
        public WaitForSeconds NextDelay => new WaitForSeconds(delay.Next());
        public float NextDelayInSeconds => delay.Next();
        public bool HasDelay => !Mathf.Approximately(delay.Size(), 0f);
        public void ChangeRateValue(float rateValue) => this.rateValue = rateValue;
        public float EvaluatedFixedTimeProgress(ref float progress)
        {
            progress += rateType switch
            {
                RateType.Duration => Time.deltaTime / rateValue,
                RateType.Speed => Time.deltaTime * rateValue
            };
            return motionCurve.Evaluate(progress);
        } 
        
        public float EvaluatedFixedSpeedProgress(float targetValueToReach, ref float progress)
        {
            float movementThisFrame = rateType switch
            {
                RateType.Duration => Time.deltaTime / rateValue,
                RateType.Speed => Time.deltaTime * rateValue
            };
            progress += movementThisFrame / targetValueToReach;
            return motionCurve.Evaluate(progress);
        }
        public enum RateType
        {
            Duration,
            Speed
        }

        public LerpConfig(float rateValue, RateType rateType, AnimationCurve motionCurve, Bounds1D delay)
        {
            this.rateValue = rateValue;
            this.rateType = rateType;
            this.motionCurve = motionCurve;
            this.delay = delay;
        }
    }
}
using UnityEngine;

namespace PsigenVision.Utilities
{
    [System.Serializable]
    public struct BoundsCylinderConfig
    {
        [field: SerializeField] public Vector3 Center { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public Bounds1D Height { get; private set; }

        public Vector3 Next(bool negateLowerBound) =>
            Center + ToVector3(Radius * Random.insideUnitCircle, Height.Next(negateLowerBound));
        private Vector3 ToVector3(Vector2 xzPosition, float yPosition) =>
            new Vector3(xzPosition.x, yPosition, xzPosition.y);

        public BoundsCylinderConfig(Vector3 center, float radius, Bounds1D height)
        {
            this.Center = center;
            this.Radius = radius;
            this.Height = height;
        }
    }

    [System.Serializable]
    public struct Bounds1D
    {
        [field: SerializeField] private float lower;
        [field: SerializeField] private float upper;
        [field: SerializeField] private bool fixAtUpperBound;

        public float Lower(bool negateLowerBound = false) => negateLowerBound ? -lower : lower;
        public float Upper => upper;
        public float Next(bool negateLowerBound = false) => fixAtUpperBound
            ? upper
            : Random.Range(Lower(negateLowerBound), upper);
        
        public float Size(bool negateLowerBound = false) => upper - (negateLowerBound ? -lower : lower);
        public bool PassedLower(float value, bool negateLowerBound = false) => value < Lower(negateLowerBound);
        public bool PassedUpper(float value) => value > upper;
        public bool OutOfBounds(float value, bool negateLowerBound = false) =>
            value < Lower(negateLowerBound) || value > upper;

        public Bounds1D(float lowerBound, float upperBound, bool fixAtUpperBound)
        {
            lower = lowerBound;
            upper = upperBound;
            this.fixAtUpperBound = fixAtUpperBound;
        }
    }
    
    [System.Serializable]
    public struct Range1D
    {
        [field: SerializeField] public float From { get; private set; }
        [field: SerializeField] public float To { get; private set; }

        private float Lower(bool negateLowerBound = false) => negateLowerBound ? -From : From; 
        
        public float Size(bool negateLowerBound = false) => To - (negateLowerBound ? -From : From);
        public bool PassedLower(float value, bool negateLowerBound = false) => value < Lower(negateLowerBound);
        public bool PassedUpper(float value) => value > To;
        public bool OutOfBounds(float value, bool negateLowerBound = false) =>
            value < Lower(negateLowerBound) || value > To;

        public Range1D(float fromBound, float toBound)
        {
            From = fromBound;
            To = toBound;
        }
    }

    [System.Serializable]
    public struct BoundsInt1D
    {
        [field: SerializeField] private int lower;
        [field: SerializeField] private int upper;
        [field: SerializeField] private bool fixAtUpperBound;

        private int Lower(bool negateLowerBound = false) => negateLowerBound ? -lower : lower; 
        
        public int Next(bool negateLowerBound = false) => fixAtUpperBound
            ? upper
            : Random.Range(Lower(negateLowerBound), upper + 1);

        public int Size(bool negateLowerBound = false) => upper - (negateLowerBound ? -lower : lower);
        
        public bool PassedLower(float value, bool negateLowerBound = false) => value < Lower(negateLowerBound);
        public bool PassedUpper(float value) => value > upper;
        public bool OutOfBounds(float value, bool negateLowerBound = false) =>
            value < Lower(negateLowerBound) || value > upper;
        
        public BoundsInt1D(int lowerBound, int upperBound, bool fixAtUpperBound)
        {
            lower = lowerBound;
            upper = upperBound;
            this.fixAtUpperBound = fixAtUpperBound;
        }
    }
}
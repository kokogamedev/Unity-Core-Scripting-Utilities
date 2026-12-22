using UnityEngine;

namespace PsigenVision.Utilities
{
    [System.Serializable]
    public struct EulerPose
    {
        [SerializeField] private Vector3 position;
        [SerializeField] private Vector3 rotation;
        public Pose ToPose() => new Pose(position, Quaternion.Euler(rotation));
        public EulerPose(Vector3 position, Vector3 rotation)
        {
            this.position = position;
            this.rotation = rotation;
        }
        
        public EulerPose(Transform transform)
        {
            this.position = transform.position;
            this.rotation = transform.rotation.eulerAngles;
        }
        
        public EulerPose(Component component)
        {
            var transform = component.transform;
            this.position = transform.position;
            this.rotation = transform.rotation.eulerAngles;
        }
    }
}
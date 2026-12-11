using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(DroneLift))]
    public sealed class DronePropellerVisuals : MonoBehaviour
    {
        [SerializeField] private Transform[] propellers;
        [SerializeField, Min(0f)] private float hoverDegreesPerSecond = 1440f;

        private DroneLift _lift;

        private void Awake()
        {
            _lift = GetComponent<DroneLift>();
        }

        private void Update()
        {
            if (propellers == null) return;

            float ratio = _lift.ThrustAcceleration / _lift.HoverAcceleration;
            float step = ratio * hoverDegreesPerSecond * Time.deltaTime;

            for (int i = 0; i < propellers.Length; i++)
            {
                if (propellers[i] == null) continue;
                // Соседние винты вращаются в разные стороны.
                float direction = i % 2 == 0 ? 1f : -1f;
                propellers[i].Rotate(Vector3.up, direction * step, Space.Self);
            }
        }
    }
}
using UnityEngine;

namespace SimulationCourse
{
    public sealed class DroneMotor : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float maxThrust = 6f; // ьаксимальна€ т€га
        [SerializeField] private bool spinsClockwise; // направление вращени€ винта
        [SerializeField, Min(0f)] private float torqueCoefficient = 0.05f; // отношение реактивного момента к т€ге
        [SerializeField, Min(0.001f)] private float responseTime = 0.05f; // насколько медленно мотор  набирает и сбрасывает обороты

        [Header("¬изуал")]
        [SerializeField] private Transform propellerVisual; // ссылка на винт
        [SerializeField, Min(0f)] private float visualDegreesPerNewton = 600f; // скорость оборотов

        public float Command { get; set; } // колоичество т€ги которое просит микшер
        public float Thrust { get; private set; } // сколько т€ги выдает мотор
        public bool Failed { get; set; } // отказ мотора
        public float MaxThrust => maxThrust;
        public float TorqueCoefficient => torqueCoefficient;

        // –еактивный момент корпуса направлен против вращени€ винта.
        // ¬ Unity положительный поворот вокруг +Y виден сверху как по часовой.
        public float YawSign => spinsClockwise ? -1f : 1f;

        public void Apply(Rigidbody body, float deltaTime)
        {
            float target = Failed ? 0f : Mathf.Clamp(Command, 0f, maxThrust);

            // ћотор не мен€ет обороты мгновенно: простое запаздывание.
            float blend = Mathf.Clamp01(deltaTime / responseTime);
            Thrust += (target - Thrust) * blend;

            Vector3 force = transform.up * Thrust;
            body.AddForceAtPosition(force, transform.position, ForceMode.Force);

            Vector3 reaction = transform.up * (YawSign * torqueCoefficient * Thrust);
            body.AddTorque(reaction, ForceMode.Force);

            Debug.DrawRay(transform.position, force * 0.1f, Failed ? Color.red : Color.green);
        }

        private void Update()
        {
            if (propellerVisual == null) return;

            float direction = spinsClockwise ? 1f : -1f;
            float step = direction * Thrust * visualDegreesPerNewton * Time.deltaTime;
            propellerVisual.Rotate(Vector3.up, step, Space.Self);
        }
    }
}
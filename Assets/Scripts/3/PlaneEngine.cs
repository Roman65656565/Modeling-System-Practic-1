using SimulationCourse;
using UnityEngine;

public class PlaneEngine : MonoBehaviour
{
    [SerializeField] private Rigidbody _body;
    [SerializeField, Min(0f)] private float _maxThrust = 3500f; // Н
    [SerializeField, Min(1f)] private float _zeroThrustSpeed = 80f; // м/с, при такой скорости тяга исчезает
    [SerializeField, Min(0f)] private float _response = 2f; // 1/c

    private float _smoothedThrottle;

    /// <summary>Заданный газ 0..1.</summary>
    public float Throttle { get; set; }

    /// <summary>Текущая тяга, Н.</summary>
    public float Thrust { get; private set; }

    private void FixedUpdate()
    {
        // Сглаживание изменения газа
        _smoothedThrottle = Mathf.MoveTowards(_smoothedThrottle, Mathf.Clamp01(Throttle), _response * Time.fixedDeltaTime);

        // Скорость вперед
        float forwardSpeed = Mathf.Max(0f, Vector3.Dot(_body.linearVelocity, transform.forward));

        // Расчет тяги с учетом падения на скорости
        Thrust = _maxThrust * _smoothedThrottle * Mathf.Clamp01(1f - forwardSpeed / _zeroThrustSpeed);

        _body.AddForceAtPosition(transform.forward * Thrust, transform.position, ForceMode.Force);
    }
}

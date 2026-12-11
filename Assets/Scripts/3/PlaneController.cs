using UnityEngine;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    [Header("Ввод")]
    [SerializeField] private InputActionReference _pitch;
    [SerializeField] private InputActionReference _roll;
    [SerializeField] private InputActionReference _yaw;
    [SerializeField] private InputActionReference _throttle;

    [Header("Корпус")]
    [SerializeField] private Rigidbody _body;
    [SerializeField] private Vector3 _centerOfMass = Vector3.zero;
    [Tooltip("Моменты инерции (тангаж X, рысканье Y, крен Z), кг·м².")]
    [SerializeField] private Vector3 _inertiaTensor = new Vector3(2000f, 2500f, 1500f);

    [Header("Модули")]
    [SerializeField] private AeroSurface _leftWing;
    [SerializeField] private AeroSurface _rightWing;
    [SerializeField] private AeroSurface _elevator;
    [SerializeField] private AeroSurface _rudder;
    [SerializeField] private PlaneEngine _engine;

    [SerializeField, Min(0f)] private float _throttleRate = 0.5f; // доля газа в секунду

    private float _throttleLevel;

    public float ThrottleLevel => _throttleLevel;

    private void Awake()
    {
        _body.centerOfMass = _centerOfMass;
        _body.inertiaTensor = _inertiaTensor;
        _body.inertiaTensorRotation = Quaternion.identity;

        _body.AddForce(transform.forward * 45f);
    }

    private void OnEnable()
    {
        _pitch.action.Enable();
        _roll.action.Enable();
        _yaw.action.Enable();
        _throttle.action.Enable();
    }

    private void OnDisable()
    {
        _pitch.action.Disable();
        _roll.action.Disable();
        _yaw.action.Disable();
        _throttle.action.Disable();
    }

    private void FixedUpdate()
    {
        float pitch = _pitch.action.ReadValue<float>(); // +1 — штурвал на себя, нос вверх
        float roll = _roll.action.ReadValue<float>(); // +1 — крен вправо
        float yaw = _yaw.action.ReadValue<float>(); // +1 — нос вправо

        Debug.Log("Pinch" + pitch);
        Debug.Log("Roll" + roll);
        Debug.Log("Yaw" + yaw);
        

        // Положительное отклонение поверхности увеличивает ее подъемную силу.
        _elevator.Deflection = -pitch; // подъемная сила хвоста вниз -> нос вверх
        _leftWing.Deflection = roll; // левое крыло вверх -> крен вправо
        _rightWing.Deflection = -roll;
        _rudder.Deflection = yaw;

        _throttleLevel = Mathf.Clamp01(_throttleLevel + _throttle.action.ReadValue<float>() * _throttleRate * Time.fixedDeltaTime);
        _engine.Throttle = _throttleLevel;
        Debug.Log(_throttleLevel);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(TrajectoryRender))]
public class CannonController : MonoBehaviour
{
    [SerializeField] private Transform _muzzle;
    [SerializeField] private TrajectoryRender _trajectoryRender;
    [SerializeField] private Transform _muzzleAxis;
    [SerializeField] private GameObject _projectilePrefab;

    [SerializeField] private float _launchSpeed = 40f;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotateSpeed = 90f;

    [SerializeField] private float _massMin = 0.5f;
    [SerializeField] private float _massMax = 3f;
    [SerializeField] private float _radiusMin = 0.1f;
    [SerializeField] private float _radiusMax = 0.5f;

    [SerializeField] private float _dragCoefficient = 0.47f;
    [SerializeField] private float _airDensity = 1.225f;
    [SerializeField] private Vector3 _wind = Vector3.zero;

    private float _currentMass;
    private float _currentRadius;
    Vector3 initialVelocity;

    private void Awake()
    {
        if (_trajectoryRender == null)
            _trajectoryRender = GetComponent<TrajectoryRender>();

        RollNewProjectileParams();
    }

    private void Update()
    {
        HandleMoveInput();
        HandleRotateInput();
        HandleFireInput();
        UpdateTrajectory();
    }

    private void HandleMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector3 move = Vector3.zero;
        if (keyboard.wKey.isPressed) move += transform.forward;
        if (keyboard.sKey.isPressed) move -= transform.forward;
        if (keyboard.dKey.isPressed) move += transform.right;
        if (keyboard.aKey.isPressed) move -= transform.right;

        move.y = 0f;
        if (move.sqrMagnitude > 1e-6f)
            transform.position += move.normalized * _moveSpeed * Time.deltaTime;
    }

    private void HandleRotateInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || _muzzleAxis == null) return;

        float rotate = 0f;
        if (keyboard.eKey.isPressed) rotate += 1f;
        if (keyboard.qKey.isPressed) rotate -= 1f;

        if (Mathf.Abs(rotate) > 0f)
        {
            _muzzleAxis.Rotate(Vector3.right, rotate * _rotateSpeed * Time.deltaTime, Space.Self);
        }
    }

    private void HandleFireInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame)
            Fire(_muzzle.forward * _launchSpeed);
    }

    private void RollNewProjectileParams()
    {
        _currentMass = Random.Range(_massMin, _massMax);
        _currentRadius = Random.Range(_radiusMin, _radiusMax);
    }

    private void Fire(Vector3 initialVelocity)
    {
        if (_projectilePrefab == null) return;

        GameObject core = Instantiate(_projectilePrefab, _muzzle.position, Quaternion.identity);
        var drag = core.GetComponent<QuadraticDrag>();
        drag.SetPhysicalParams(_currentMass, _currentRadius, _dragCoefficient, _airDensity, _wind, initialVelocity);
        RollNewProjectileParams();
    }

    private void UpdateTrajectory()
    {
        if (_muzzle == null || _trajectoryRender == null) return;

        _trajectoryRender.SetPhysicalParams(_currentMass, _currentRadius, _dragCoefficient, _airDensity, _wind);

        Vector3 velocity = _muzzle.forward * _launchSpeed;
        _trajectoryRender.DrawWithAirEulerClipped(_muzzle.position, velocity, _currentRadius);
    }
}
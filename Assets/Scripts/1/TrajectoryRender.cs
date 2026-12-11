using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryRender : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 30;
    [SerializeField] private float _timeStep = 0.1f;
    [SerializeField] private float _widthLine = 0.2f;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;
    [SerializeField] private float _radius = 0.1f;
    [SerializeField] private float _dragCoefficient = 0.47f;
    [SerializeField] private float _airDensity = 1.225f;
    [SerializeField] private Vector3 _wind = Vector3.zero;

    [Header("Препятствия")]
    [SerializeField] private LayerMask _obstacleMask;

    private float _area;
    private LineRenderer _line;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.startWidth = _widthLine;
        _line.material = new Material(Shader.Find("Sprites/Default"));
    }

    public void SetPhysicalParams(float mass, float radius, float dragCoefficient, float airDensity, Vector3 wind)
    {
        _mass = Mathf.Max(0.001f, mass);
        _radius = Mathf.Max(0.001f, radius);
        _dragCoefficient = Mathf.Max(0f, dragCoefficient);
        _airDensity = Mathf.Max(0f, airDensity);
        _wind = wind;

        RecalculateArea();
    }

    private void RecalculateArea()
    {
        _area = Mathf.PI * _radius * _radius;
    }

    public void DrawVacuum(Vector3 startPosition, Vector3 startVelocity)
    {
        if (_pointsCount < 2) _pointsCount = 2;
        _line.positionCount = _pointsCount;

        for (int i = 0; i < _pointsCount; i++)
        {
            float t = i * _timeStep;
            Vector3 p = startPosition + startVelocity * t + 0.5f * Physics.gravity * (t * t);
            _line.SetPosition(i, p);
        }
    }

    public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
    {
        float dt = Time.fixedDeltaTime;
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        _line.positionCount = _pointsCount;

        for (int i = 0; i < _pointsCount; i++)
        {
            _line.SetPosition(i, p);
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f
                ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel
                : Vector3.zero;

            Vector3 a = Physics.gravity + drag / _mass;
            v += a * dt;
            p += v * dt;
        }
    }

    public void DrawWithAirEulerClipped(Vector3 startPosition, Vector3 startVelocity, float projectileRadius)
    {
        float dt = Time.fixedDeltaTime;
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        int count = 0;

        _line.positionCount = _pointsCount + 1;

        for (int i = 0; i < _pointsCount; i++)
        {
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f
                ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel
                : Vector3.zero;
            Vector3 a = Physics.gravity + drag / _mass;
            Vector3 nextV = v + a * dt;
            Vector3 nextP = p + nextV * dt;

            Vector3 delta = nextP - p;
            float dist = delta.magnitude;

            if (dist > 1e-6f &&
                Physics.SphereCast(p, projectileRadius, delta / dist, out RaycastHit hit, dist, _obstacleMask))
            {
                _line.SetPosition(count++, hit.point);
                break;
            }

            _line.SetPosition(count++, p);
            p = nextP;
            v = nextV;
        }

        _line.positionCount = count;
    }
}
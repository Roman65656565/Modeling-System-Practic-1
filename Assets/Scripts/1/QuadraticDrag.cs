using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class QuadraticDrag : MonoBehaviour
{
    [SerializeField] private SphereCollider _collider;

    private float _mass = 1f;
    private float _radius = 0.1f;
    private float _dragCoefficient = 0.47f;
    private float _airDensity = 1.225f;
    private Vector3 _wind = Vector3.zero;
    private Rigidbody _rb;
    private float _area;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        if (_collider == null)
            _collider = GetComponent<SphereCollider>();

        _area = Mathf.PI * _radius * _radius;
    }

    private void FixedUpdate()
    {
        Vector3 vRel = _rb.linearVelocity - _wind;
        float speed = vRel.magnitude;
        if (speed < 1e-6f) return;

        Vector3 drag = -0.5f * _airDensity * _dragCoefficient * _area * speed * vRel;
        _rb.AddForce(drag, ForceMode.Force);
    }

    public void SetPhysicalParams(float m, float r, float cd, float rho, Vector3 wind, Vector3 initialVelocity)
    {
        _mass = Mathf.Max(0.001f, m);
        _radius = Mathf.Max(0.001f, r);
        _dragCoefficient = Mathf.Max(0f, cd);
        _airDensity = Mathf.Max(0f, rho);
        _wind = wind;
        _area = Mathf.PI * _radius * _radius;

        _rb.mass = _mass;
        _rb.linearDamping = 0f;
        _rb.useGravity = true;
        _rb.linearVelocity = initialVelocity;

        transform.localScale = Vector3.one * (_radius * 2f) * 100;
        _collider.radius = 0.5f/1000;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision == null) return;

        if (collision.gameObject.tag == "Target")
        {
            collision.gameObject.GetComponent<Target>().DestroyTarget();
            Destroy(this);
        }
    }
}
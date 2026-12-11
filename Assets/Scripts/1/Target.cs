using UnityEngine;

public class Target : MonoBehaviour
{
    private float speed;
    private float minXLimit;
    private float maxXLimit;
    private TargetSpawner spawner;

    private int direction = 1;

    public void Init(TargetSpawner spawnerRef, float moveSpeed, float mass, float radius, float leftBound, float rightBound)
    {
        spawner = spawnerRef;
        speed = moveSpeed;
        minXLimit = leftBound;
        maxXLimit = rightBound;

        direction = moveSpeed >= 0 ? 1 : -1;
        speed = Mathf.Abs(moveSpeed);

        transform.localScale = Vector3.one * (radius * 2f);

        Rigidbody rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.mass = mass;
    }

    private void Update()
    {
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime, Space.World);

        if (transform.position.x >= maxXLimit)
        {
            transform.position = new Vector3(maxXLimit, transform.position.y, transform.position.z);
            direction = -1;
        }
        else if (transform.position.x <= minXLimit)
        {
            transform.position = new Vector3(minXLimit, transform.position.y, transform.position.z);
            direction = 1;
        }
    }



    public void DestroyTarget()
    {
        Debug.Log("EEEE");
        if (spawner != null)
        {
            spawner.OnTargetDestroyed();
        }

        Destroy(gameObject);
    }
}
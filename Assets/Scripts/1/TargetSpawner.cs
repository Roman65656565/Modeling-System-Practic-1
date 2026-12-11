using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private int maxTargets = 5;
    [Header("Диапазон")]
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minY = 1f;
    [SerializeField] private float maxY = 6f;
    [SerializeField] private float spawnZ = 0f;

    [Header("Параметры")]
    [SerializeField] private float minRadius = 0.5f;
    [SerializeField] private float maxRadius = 1.5f;
    [SerializeField] private float minMass = 0.5f;
    [SerializeField] private float maxMass = 5.0f;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float maxSpeed = 6f;


    private int _count = 0;
    private void Start()
    {
        for (int i = 0; i < maxTargets; i++)
        {
            SpawnSingleTarget();
        }
    }

    public void SpawnSingleTarget()
    {
        if (targetPrefab == null) return;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(randomX, randomY, spawnZ);

        GameObject newTargetObj = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);

        float randomRadius = Random.Range(minRadius, maxRadius);
        float randomMass = Random.Range(minMass, maxMass);
        float randomSpeed = Random.Range(minSpeed, maxSpeed);

        float direction = Random.value > 0.5f ? 1f : -1f;
        float finalSpeed = randomSpeed * direction;

        Target targetComponent = newTargetObj.GetComponent<Target>();

        targetComponent.Init(this, randomSpeed, randomMass, randomRadius, minX, maxX);
    }

    public void OnTargetDestroyed()
    {
        SpawnSingleTarget();
        Debug.Log(_count);
        _count++;
    }
}
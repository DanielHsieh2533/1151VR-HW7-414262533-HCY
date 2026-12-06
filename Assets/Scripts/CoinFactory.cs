using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("硬幣 Prefab")]
    [SerializeField] private GameObject goldCoinPrefab;
    [SerializeField] private GameObject silverCoinPrefab;
    [SerializeField] private GameObject copperCoinPrefab;

    [Header("生成參數 (可於 Inspector 調整)")]
    [SerializeField] private float spawnInterval = 1.0f; // Interval：生成間隔(秒)
    [SerializeField] private float fallSpeed = 5.0f;     // Speed：掉落速度
    [Range(0f, 100f)]
    [SerializeField] private float goldRate = 10f;       // Rate：金幣機率(%)
    [Range(0f, 100f)]
    [SerializeField] private float silverRate = 30f;     // Rate：銀幣機率(%)，剩餘機率為銅幣

    [Header("生成範圍")]
    [SerializeField] private float minX = -7.5f;
    [SerializeField] private float maxX = 7.5f;
    [SerializeField] private float spawnY = 8.0f;

    [Header("系統參照")]
    [SerializeField] private GameDirector director;

    private float timer = 0f;

    void Update()
    {
        if (director != null && director.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnRandomCoin();
            timer = 0f;
        }
    }

    private void SpawnRandomCoin()
    {
        float randomValue = Random.Range(0f, 100f);
        GameObject prefabToSpawn;

        if (randomValue < goldRate)
        {
            prefabToSpawn = goldCoinPrefab;
        }
        else if (randomValue < goldRate + silverRate)
        {
            prefabToSpawn = silverCoinPrefab;
        }
        else
        {
            prefabToSpawn = copperCoinPrefab;
        }

        if (prefabToSpawn == null) return;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
        GameObject spawnedCoin = Instantiate(prefabToSpawn, spawnPos, prefabToSpawn.transform.rotation);

        if (spawnedCoin.TryGetComponent<CoinController>(out CoinController coin))
        {
            coin.Initialize(fallSpeed);
        }
    }
}
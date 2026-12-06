using UnityEngine;

public class CoinController : MonoBehaviour
{
    [Header("硬幣數值設定")]
    [SerializeField] private int coinValue = 10;
    [SerializeField] private float destroyY = -2f;

    private float fallSpeed = 5f;

    // 由 Factory 生成時動態注入掉落速度
    public void Initialize(float speed)
    {
        fallSpeed = speed;
    }

    void Update()
    {
        // 使用 Space.World 確保不受物件自身 Rotation 影響，穩定垂直向下掉落
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.CatchCoin(coinValue);
            }
            Destroy(gameObject);
        }
    }
}
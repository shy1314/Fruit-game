using UnityEngine;

namespace FruitGame.Fruit
{
    /// <summary>
    /// 水果行为 - 控制水果的物理运动、生命周期
    /// </summary>
    public class Fruit : MonoBehaviour
    {
        [Header("Fruit Settings")]
        [SerializeField] private float minForce = 8f;
        [SerializeField] private float maxForce = 12f;
        [SerializeField] private float minTorque = -5f;
        [SerializeField] private float maxTorque = 5f;
        [SerializeField] private float lifetime = 5f;

        [Header("Slice Effect")]
        [SerializeField] private GameObject slicedPrefab;    // 切开后的预制体
        [SerializeField] private GameObject wholePrefab;     // 完整水果预制体（用于生成粒子效果）

        private Rigidbody2D rb;
        private Collider2D col;
        private SpriteRenderer spriteRenderer;
        private float spawnTime;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            spawnTime = Time.time;
            ApplyLaunchForce();
        }

        private void Update()
        {
            // 如果水果超出生命周期或者掉出屏幕，销毁
            if (Time.time - spawnTime > lifetime)
            {
                Destroy(gameObject);
                return;
            }

            // 如果水果掉到屏幕下方太远，通知GameManager游戏结束
            if (transform.position.y < -6f)
            {
                // 只有还在屏幕内的水果才算miss
                if (spriteRenderer != null && spriteRenderer.isVisible)
                {
                    Game.GameManager.Instance?.GameOver();
                }
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 施加随机抛出力
        /// </summary>
        private void ApplyLaunchForce()
        {
            if (rb == null) return;

            // 随机水平方向（左或右）
            float xForce = Random.Range(minForce * 0.5f, maxForce * 0.8f);
            xForce *= (Random.value > 0.5f) ? 1 : -1;

            // 垂直向上
            float yForce = Random.Range(minForce, maxForce);

            rb.AddForce(new Vector2(xForce, yForce), ForceMode2D.Impulse);

            // 随机旋转
            float torque = Random.Range(minTorque, maxTorque);
            rb.AddTorque(torque, ForceMode2D.Impulse);
        }

        /// <summary>
        /// 水果被切开时调用
        /// </summary>
        public void Slice()
        {
            // 增加分数
            Game.GameManager.Instance?.AddScore();

            // 生成切开效果
            if (slicedPrefab != null)
            {
                GameObject slice = Instantiate(slicedPrefab, transform.position, transform.rotation);
                // 传递当前速度信息给切片
                FruitSlice sliceComponent = slice.GetComponent<FruitSlice>();
                if (sliceComponent != null && rb != null)
                {
                    sliceComponent.Initialize(rb.velocity, rb.angularVelocity);
                }
            }

            // 销毁完整水果
            Destroy(gameObject);
        }

        private void OnBecameInvisible()
        {
            // 当水果飞出屏幕后，一定时间后销毁
            Destroy(gameObject, 2f);
        }
    }
}

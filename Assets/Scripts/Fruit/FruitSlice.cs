using UnityEngine;

namespace FruitGame.Fruit
{
    /// <summary>
    /// 水果切片效果 - 水果被切开后生成两半，模拟物理分离
    /// </summary>
    public class FruitSlice : MonoBehaviour
    {
        [Header("Slice Parts")]
        [SerializeField] private Transform leftHalf;   // 左半部分
        [SerializeField] private Transform rightHalf;  // 右半部分

        [Header("Slice Settings")]
        [SerializeField] private float sliceForce = 3f;       // 分离力
        [SerializeField] private float sliceTorque = 2f;      // 分离旋转
        [SerializeField] private float destroyDelay = 3f;     // 销毁延迟
        [SerializeField] private float fadeDuration = 1f;     // 淡出时间

        private Rigidbody2D leftRb;
        private Rigidbody2D rightRb;
        private SpriteRenderer leftRenderer;
        private SpriteRenderer rightRenderer;
        private float elapsedTime = 0f;
        private bool isInitialized = false;

        private void Awake()
        {
            if (leftHalf != null)
            {
                leftRb = leftHalf.GetComponent<Rigidbody2D>();
                leftRenderer = leftHalf.GetComponent<SpriteRenderer>();
            }

            if (rightHalf != null)
            {
                rightRb = rightHalf.GetComponent<Rigidbody2D>();
                rightRenderer = rightHalf.GetComponent<SpriteRenderer>();
            }
        }

        /// <summary>
        /// 初始化切片，传递原始水果的速度
        /// </summary>
        public void Initialize(Vector2 originalVelocity, float originalAngularVelocity)
        {
            if (leftRb != null)
            {
                // 左半部分：继承原速度 + 向左分离
                leftRb.velocity = originalVelocity + Vector2.left * sliceForce;
                leftRb.angularVelocity = originalAngularVelocity + sliceTorque;
            }

            if (rightRb != null)
            {
                // 右半部分：继承原速度 + 向右分离
                rightRb.velocity = originalVelocity + Vector2.right * sliceForce;
                rightRb.angularVelocity = originalAngularVelocity - sliceTorque;
            }

            isInitialized = true;

            // 定时销毁
            Destroy(gameObject, destroyDelay);
        }

        private void Update()
        {
            if (!isInitialized) return;

            elapsedTime += Time.deltaTime;

            // 淡出效果
            if (elapsedTime > destroyDelay - fadeDuration)
            {
                float alpha = Mathf.Lerp(1f, 0f, (elapsedTime - (destroyDelay - fadeDuration)) / fadeDuration);

                if (leftRenderer != null)
                {
                    Color leftColor = leftRenderer.color;
                    leftColor.a = alpha;
                    leftRenderer.color = leftColor;
                }

                if (rightRenderer != null)
                {
                    Color rightColor = rightRenderer.color;
                    rightColor.a = alpha;
                    rightRenderer.color = rightColor;
                }
            }
        }
    }
}

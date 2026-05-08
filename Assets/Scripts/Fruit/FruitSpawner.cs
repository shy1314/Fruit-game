using System.Collections;
using UnityEngine;

namespace FruitGame.Fruit
{
    /// <summary>
    /// 水果生成器 - 负责在屏幕底部随机生成水果
    /// </summary>
    public class FruitSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private GameObject[] fruitPrefabs;     // 水果预制体数组
        [SerializeField] private float spawnIntervalMin = 0.5f; // 最小生成间隔
        [SerializeField] private float spawnIntervalMax = 1.5f; // 最大生成间隔
        [SerializeField] private int maxFruitsOnScreen = 10;    // 屏幕上最大水果数量
        [SerializeField] private int fruitsPerSpawn = 1;        // 每次生成几个水果

        [Header("Spawn Position")]
        [SerializeField] private float spawnXMin = -2.5f;       // 生成X轴最小
        [SerializeField] private float spawnXMax = 2.5f;        // 生成X轴最大
        [SerializeField] private float spawnY = -5.5f;          // 生成Y轴位置（屏幕底部）

        private Camera mainCamera;
        private int currentFruitCount = 0;

        private void Start()
        {
            mainCamera = Camera.main;
            StartCoroutine(SpawnRoutine());
        }

        /// <summary>
        /// 协程：持续生成水果
        /// </summary>
        private IEnumerator SpawnRoutine()
        {
            while (true)
            {
                // 如果游戏结束，停止生成
                if (Game.GameManager.Instance != null)
                {
                    // 可以在这里检查游戏状态
                }

                // 如果屏幕上水果数量未达上限，生成新水果
                if (currentFruitCount < maxFruitsOnScreen && fruitPrefabs.Length > 0)
                {
                    for (int i = 0; i < fruitsPerSpawn; i++)
                    {
                        SpawnFruit();
                    }
                }

                // 等待随机间隔
                float waitTime = Random.Range(spawnIntervalMin, spawnIntervalMax);
                yield return new WaitForSeconds(waitTime);
            }
        }

        /// <summary>
        /// 生成单个水果
        /// </summary>
        private void SpawnFruit()
        {
            if (fruitPrefabs.Length == 0) return;

            // 随机选择水果类型
            int randomIndex = Random.Range(0, fruitPrefabs.Length);
            GameObject fruitPrefab = fruitPrefabs[randomIndex];

            // 随机生成位置
            float randomX = Random.Range(spawnXMin, spawnXMax);
            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

            // 实例化水果
            GameObject fruitObj = Instantiate(fruitPrefab, spawnPosition, Quaternion.identity);

            // 增加计数
            currentFruitCount++;

            // 监听水果销毁事件
            Fruit fruitComponent = fruitObj.GetComponent<Fruit>();
            if (fruitComponent != null)
            {
                StartCoroutine(WaitForFruitDestroy(fruitObj));
            }
        }

        /// <summary>
        /// 等待水果销毁并更新计数
        /// </summary>
        private IEnumerator WaitForFruitDestroy(GameObject fruitObj)
        {
            yield return new WaitUntil(() => fruitObj == null);
            currentFruitCount = Mathf.Max(0, currentFruitCount - 1);
        }

        /// <summary>
        /// 获取屏幕边界的世界坐标
        /// </summary>
        private Vector2 GetScreenBounds()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            float screenAspect = (float)Screen.width / (float)Screen.height;
            float cameraHeight = mainCamera.orthographicSize;
            float cameraWidth = cameraHeight * screenAspect;

            return new Vector2(cameraWidth, cameraHeight);
        }

        private void OnDrawGizmosSelected()
        {
            // 在Scene视图中绘制生成范围
            Gizmos.color = Color.green;
            Vector3 center = new Vector3(
                (spawnXMin + spawnXMax) / 2f,
                spawnY,
                0f
            );
            Vector3 size = new Vector3(
                spawnXMax - spawnXMin,
                0.5f,
                0f
            );
            Gizmos.DrawWireCube(center, size);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace FruitGame.Player
{
    /// <summary>
    /// 刀刃 - 负责鼠标拖拽切割检测，使用射线检测判断是否切到水果
    /// </summary>
    public class Blade : MonoBehaviour
    {
        [Header("Blade Settings")]
        [SerializeField] private float minSliceDistance = 0.5f;    // 最小切割距离（防止点击误判）
        [SerializeField] private LayerMask fruitLayer;             // 水果层级
        [SerializeField] private GameObject trailPrefab;           // 拖尾特效预制体

        [Header("Trail Settings")]
        [SerializeField] private float trailActiveTime = 0.2f;     // 拖尾持续显示时间

        private Camera mainCamera;
        private Vector2 previousMousePosition;
        private bool isMouseDown = false;
        private GameObject trailInstance;
        private TrailRenderer trailRenderer;

        // 存储已经切割过的水果，防止重复切割
        private HashSet<Fruit.Fruit> slicedFruits = new HashSet<Fruit.Fruit>();

        private void Start()
        {
            mainCamera = Camera.main;

            // 创建拖尾对象
            if (trailPrefab != null)
            {
                trailInstance = Instantiate(trailPrefab, Vector3.zero, Quaternion.identity);
                trailRenderer = trailInstance.GetComponent<TrailRenderer>();
                if (trailRenderer != null)
                {
                    trailRenderer.enabled = false;
                }
            }
        }

        private void Update()
        {
            // 鼠标按下
            if (Input.GetMouseButtonDown(0))
            {
                isMouseDown = true;
                previousMousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                slicedFruits.Clear();

                // 启用拖尾
                if (trailRenderer != null)
                {
                    trailRenderer.enabled = true;
                }

                // 更新拖尾位置
                UpdateTrailPosition();
            }

            // 鼠标按住拖拽
            if (isMouseDown && Input.GetMouseButton(0))
            {
                Vector2 currentMousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                float distance = Vector2.Distance(currentMousePosition, previousMousePosition);

                // 如果移动距离足够大，执行切割检测
                if (distance >= minSliceDistance)
                {
                    PerformSliceCheck(previousMousePosition, currentMousePosition);
                    previousMousePosition = currentMousePosition;
                }

                // 更新拖尾位置
                UpdateTrailPosition();
            }

            // 鼠标抬起
            if (Input.GetMouseButtonUp(0))
            {
                isMouseDown = false;

                // 禁用拖尾
                if (trailRenderer != null)
                {
                    trailRenderer.enabled = false;
                }
            }
        }

        /// <summary>
        /// 执行切割检测 - 从上一帧鼠标位置到当前帧位置做射线检测
        /// </summary>
        private void PerformSliceCheck(Vector2 start, Vector2 end)
        {
            Vector2 direction = end - start;
            float distance = direction.magnitude;

            // 使用Linecast检测路径上的碰撞体
            RaycastHit2D[] hits = Physics2D.LinecastAll(start, end, fruitLayer);

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider != null)
                {
                    // 获取水果组件
                    Fruit.Fruit fruit = hit.collider.GetComponent<Fruit.Fruit>();
                    if (fruit != null && !slicedFruits.Contains(fruit))
                    {
                        // 切割水果
                        fruit.Slice();
                        slicedFruits.Add(fruit);
                    }
                }
            }

            // 可选：在Scene视图中绘制切割线（调试用）
            Debug.DrawLine(start, end, Color.red, 0.5f);
        }

        /// <summary>
        /// 更新拖尾位置到鼠标位置
        /// </summary>
        private void UpdateTrailPosition()
        {
            if (trailInstance != null)
            {
                Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                mouseWorldPos.z = 0f;
                trailInstance.transform.position = mouseWorldPos;
            }
        }

        private void OnDestroy()
        {
            // 清理拖尾对象
            if (trailInstance != null)
            {
                Destroy(trailInstance);
            }
        }
    }
}

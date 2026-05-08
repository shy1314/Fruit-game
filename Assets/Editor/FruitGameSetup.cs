using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

namespace FruitGame.EditorTools
{
    /// <summary>
    /// 切水果游戏一键搭建工具
    /// 使用方法: Unity顶部菜单 → Fruit Game → Setup Scene
    /// </summary>
    public class FruitGameSetup : EditorWindow
    {
        [MenuItem("Fruit Game/Setup Scene", false, 1)]
        private static void SetupScene()
        {
            // 1. 生成水果占位图
            GenerateFruitSprites();

            // 2. 创建场景对象
            CreateSceneObjects();

            Debug.Log("✅ 切水果游戏场景搭建完成！请检查 Hierarchy 并配置引用。");
        }

        [MenuItem("Fruit Game/Generate Fruit Sprites", false, 2)]
        private static void GenerateFruitSprites()
        {
            string spritesPath = "Assets/Sprites";
            if (!AssetDatabase.IsValidFolder(spritesPath))
            {
                AssetDatabase.CreateFolder("Assets", "Sprites");
            }

            // 水果配置：名称 + 颜色
            var fruits = new (string name, Color color)[]
            {
                ("Apple",      new Color(1f, 0.2f, 0.2f)),     // 红色 - 苹果
                ("Orange",     new Color(1f, 0.6f, 0.1f)),     // 橙色 - 橙子
                ("Watermelon", new Color(0.2f, 0.8f, 0.2f)),   // 绿色 - 西瓜
                ("Lemon",      new Color(1f, 1f, 0.2f)),       // 黄色 - 柠檬
                ("Grape",      new Color(0.6f, 0.2f, 0.8f)),   // 紫色 - 葡萄
                ("Cherry",     new Color(0.9f, 0.1f, 0.3f)),   // 深红 - 樱桃
            };

            foreach (var (name, color) in fruits)
            {
                // 生成完整水果纹理
                Texture2D texture = CreateCircleTexture(128, color, Color.white);
                string path = $"{spritesPath}/{name}.png";
                SaveTextureAsSprite(texture, path);

                // 生成左半纹理
                Texture2D leftHalf = CreateHalfCircleTexture(128, color, Color.white, true);
                string leftPath = $"{spritesPath}/{name}_Left.png";
                SaveTextureAsSprite(leftHalf, leftPath);

                // 生成右半纹理
                Texture2D rightHalf = CreateHalfCircleTexture(128, color, Color.white, false);
                string rightPath = $"{spritesPath}/{name}_Right.png";
                SaveTextureAsSprite(rightHalf, rightPath);
            }

            AssetDatabase.Refresh();
            Debug.Log($"✅ 已生成 {fruits.Length} 种水果占位图（含左右两半）");
        }

        private static void CreateSceneObjects()
        {
            // 获取或创建 GameManager
            GameObject gmObj = CreateOrGetGameObject("_GameManager");
            var gameManager = gmObj.GetComponent<GameManager>();
            if (gameManager == null) gameManager = gmObj.AddComponent<GameManager>();

            // 获取或创建 FruitSpawner
            GameObject spawnerObj = CreateOrGetGameObject("_FruitSpawner");
            var spawner = spawnerObj.GetComponent<FruitSpawner>();
            if (spawner == null) spawner = spawnerObj.AddComponent<FruitSpawner>();

            // 获取或创建 Blade
            GameObject bladeObj = CreateOrGetGameObject("_Blade");
            var blade = bladeObj.GetComponent<Blade>();
            if (blade == null) blade = bladeObj.AddComponent<Blade>();

            // 设置相机
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 5f;
                cam.backgroundColor = new Color(0.8f, 0.9f, 1f); // 浅蓝色天空
            }

            // 创建 Canvas 和 UI
            CreateUI();

            // 创建 Layer
            CreateFruitLayer();

            // 创建水果预制体
            CreateFruitPrefabs();

            Debug.Log("✅ 场景对象创建完成！");
        }

        private static GameObject CreateOrGetGameObject(string name)
        {
            GameObject obj = GameObject.Find(name);
            if (obj == null)
            {
                obj = new GameObject(name);
            }
            return obj;
        }

        private static void CreateUI()
        {
            // 查找或创建 Canvas
            Canvas canvas = GameObject.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建 Score Text
            Text scoreText = CreateUIText(canvas.transform, "ScoreText", "Score: 0",
                new Vector2(0, 0), new Vector2(0, 1), new Vector2(100, 50));

            // 创建 GameOver Text
            Text gameOverText = CreateUIText(canvas.transform, "GameOverText", "Game Over!",
                new Vector2(0, 0), new Vector2(0.5f, 0.5f), new Vector2(300, 80));
            gameOverText.fontSize = 48;
            gameOverText.color = Color.red;
            gameOverText.gameObject.SetActive(false);

            // 创建 Restart Text
            Text restartText = CreateUIText(canvas.transform, "RestartText", "Click to Restart",
                new Vector2(0, -60), new Vector2(0.5f, 0.5f), new Vector2(300, 50));
            restartText.fontSize = 24;
            restartText.color = Color.white;
            restartText.gameObject.SetActive(false);

            // 自动连接到 GameManager
            GameManager gm = GameObject.FindObjectOfType<GameManager>();
            if (gm != null)
            {
                SerializedObject so = new SerializedObject(gm);
                so.FindProperty("scoreText").objectReferenceValue = scoreText;
                so.FindProperty("gameOverText").objectReferenceValue = gameOverText;
                so.FindProperty("restartText").objectReferenceValue = restartText;
                so.ApplyModifiedProperties();
            }
        }

        private static Text CreateUIText(Transform parent, string name, string text,
            Vector2 anchoredPos, Vector2 anchorMin, Vector2 sizeDelta)
        {
            GameObject textObj = new GameObject(name, typeof(Text));
            textObj.transform.SetParent(parent, false);

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMin;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            Text uiText = textObj.GetComponent<Text>();
            uiText.text = text;
            uiText.fontSize = 32;
            uiText.alignment = TextAnchor.MiddleCenter;
            uiText.color = Color.white;

            // 尝试加载默认字体
            Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font != null) uiText.font = font;

            return uiText;
        }

        private static void CreateFruitLayer()
        {
            // 通过 TagManager 添加 "Fruit" Layer
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            bool layerExists = false;
            for (int i = 0; i < layers.arraySize; i++)
            {
                SerializedProperty layer = layers.GetArrayElementAtIndex(i);
                if (layer.stringValue == "Fruit")
                {
                    layerExists = true;
                    break;
                }
            }

            if (!layerExists)
            {
                // 放在 User Layer 8 (索引6是第一个用户层)
                for (int i = 6; i < layers.arraySize; i++)
                {
                    SerializedProperty layer = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(layer.stringValue))
                    {
                        layer.stringValue = "Fruit";
                        tagManager.ApplyModifiedProperties();
                        Debug.Log("✅ 已创建 'Fruit' Layer (索引 " + i + ")");
                        break;
                    }
                }
            }
        }

        private static void CreateFruitPrefabs()
        {
            string spritesPath = "Assets/Sprites";
            string prefabsPath = "Assets/Resources/Prefabs";
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(prefabsPath))
                AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");

            // 水果名称列表
            string[] fruitNames = { "Apple", "Orange", "Watermelon", "Lemon", "Grape", "Cherry" };

            foreach (string name in fruitNames)
            {
                // 加载完整水果图片
                Sprite wholeSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesPath}/{name}.png");
                Sprite leftSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesPath}/{name}_Left.png");
                Sprite rightSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesPath}/{name}_Right.png");

                if (wholeSprite == null) continue;

                // --- 创建完整水果预制体 ---
                GameObject fruitObj = new GameObject(name, typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(CircleCollider2D));
                fruitObj.GetComponent<SpriteRenderer>().sprite = wholeSprite;
                fruitObj.GetComponent<Rigidbody2D>().gravityScale = 2f;
                fruitObj.GetComponent<CircleCollider2D>().radius = 0.4f;

                // 添加 Fruit 脚本
                Fruit fruitScript = fruitObj.AddComponent<Fruit>();

                // --- 创建切片预制体 ---
                GameObject sliceObj = new GameObject($"{name}_Sliced");
                sliceObj.transform.position = Vector3.zero;

                // 左半
                GameObject leftObj = new GameObject("LeftHalf", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(PolygonCollider2D));
                leftObj.transform.SetParent(sliceObj.transform);
                leftObj.GetComponent<SpriteRenderer>().sprite = leftSprite;
                leftObj.GetComponent<Rigidbody2D>().gravityScale = 2f;

                // 右半
                GameObject rightObj = new GameObject("RightHalf", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(PolygonCollider2D));
                rightObj.transform.SetParent(sliceObj.transform);
                rightObj.GetComponent<SpriteRenderer>().sprite = rightSprite;
                rightObj.GetComponent<Rigidbody2D>().gravityScale = 2f;

                // 添加 FruitSlice 脚本
                FruitSlice sliceScript = sliceObj.AddComponent<FruitSlice>();
                SerializedObject so = new SerializedObject(sliceScript);
                so.FindProperty("leftHalf").objectReferenceValue = leftObj.transform;
                so.FindProperty("rightHalf").objectReferenceValue = rightObj.transform;
                so.ApplyModifiedProperties();

                // 保存预制体
                string fruitPrefabPath = $"{prefabsPath}/{name}.prefab";
                string slicePrefabPath = $"{prefabsPath}/{name}_Sliced.prefab";

                PrefabUtility.SaveAsPrefabAsset(fruitObj, fruitPrefabPath);
                PrefabUtility.SaveAsPrefabAsset(sliceObj, slicePrefabPath);

                // 关联切片预制体到水果
                GameObject savedFruitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(fruitPrefabPath);
                GameObject savedSlicePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(slicePrefabPath);
                SerializedObject fruitSo = new SerializedObject(savedFruitPrefab.GetComponent<Fruit>());
                fruitSo.FindProperty("slicedPrefab").objectReferenceValue = savedSlicePrefab;
                fruitSo.ApplyModifiedProperties();

                // 清理场景中的临时对象
                Object.DestroyImmediate(fruitObj);
                Object.DestroyImmediate(sliceObj);

                // 添加到 Spawner 的预制体数组
                FruitSpawner spawner = GameObject.FindObjectOfType<FruitSpawner>();
                if (spawner != null)
                {
                    SerializedObject spawnerSo = new SerializedObject(spawner);
                    SerializedProperty prefabsProp = spawnerSo.FindProperty("fruitPrefabs");
                    prefabsProp.arraySize++;
                    prefabsProp.GetArrayElementAtIndex(prefabsProp.arraySize - 1).objectReferenceValue = savedFruitPrefab;
                    spawnerSo.ApplyModifiedProperties();
                }
            }

            Debug.Log($"✅ 已创建 {fruitNames.Length} 种水果预制体");
        }

        /// <summary>
        /// 创建圆形纹理
        /// </summary>
        private static Texture2D CreateCircleTexture(int size, Color fillColor, Color borderColor)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = size / 2f;
            float radius = center - 2f;
            float radiusSq = radius * radius;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distSq = dx * dx + dy * dy;

                    if (distSq <= radiusSq)
                    {
                        // 内部：填充色
                        // 添加简单的高光效果
                        float highlight = 1f - (distSq / radiusSq) * 0.3f;
                        Color c = new Color(
                            fillColor.r * highlight,
                            fillColor.g * highlight,
                            fillColor.b * highlight,
                            1f
                        );
                        texture.SetPixel(x, y, c);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return texture;
        }

        /// <summary>
        /// 创建半圆纹理
        /// </summary>
        private static Texture2D CreateHalfCircleTexture(int size, Color fillColor, Color borderColor, bool isLeft)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = size / 2f;
            float radius = center - 2f;
            float radiusSq = radius * radius;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distSq = dx * dx + dy * dy;

                    bool inCircle = distSq <= radiusSq;

                    // 左半：x < center；右半：x >= center
                    bool inHalf = isLeft ? (x < center) : (x >= center);

                    if (inCircle && inHalf)
                    {
                        float highlight = 1f - (distSq / radiusSq) * 0.3f;
                        Color c = new Color(
                            fillColor.r * highlight,
                            fillColor.g * highlight,
                            fillColor.b * highlight,
                            1f
                        );
                        texture.SetPixel(x, y, c);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return texture;
        }

        /// <summary>
        /// 保存纹理为Sprite
        /// </summary>
        private static void SaveTextureAsSprite(Texture2D texture, string path)
        {
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
        }
    }
}

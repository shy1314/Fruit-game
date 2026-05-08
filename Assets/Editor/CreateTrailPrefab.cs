using UnityEngine;
using UnityEditor;

namespace FruitGame.EditorTools
{
    /// <summary>
    /// 创建 Blade 拖尾预制体
    /// </summary>
    public class CreateTrailPrefab
    {
        [MenuItem("Fruit Game/Create Trail Prefab", false, 3)]
        private static void CreateTrail()
        {
            string prefabsPath = "Assets/Resources/Prefabs";
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(prefabsPath))
                AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");

            // 创建拖尾对象
            GameObject trailObj = new GameObject("BladeTrail");
            TrailRenderer trail = trailObj.AddComponent<TrailRenderer>();

            // 配置 TrailRenderer
            trail.time = 0.2f;
            trail.startWidth = 0.1f;
            trail.endWidth = 0.01f;
            trail.minVertexDistance = 0.02f;
            trail.autodestruct = false;
            trail.emitting = false;

            // 创建渐变颜色
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(Color.white, 0.0f),
                    new GradientColorKey(new Color(0.8f, 0.9f, 1f), 1.0f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(0.8f, 0.0f),
                    new GradientAlphaKey(0f, 1.0f)
                }
            );
            trail.colorGradient = gradient;

            // 保存预制体
            string path = $"{prefabsPath}/BladeTrail.prefab";
            PrefabUtility.SaveAsPrefabAsset(trailObj, path);
            Object.DestroyImmediate(trailObj);

            // 自动关联到 Blade
            Blade blade = GameObject.FindObjectOfType<Blade>();
            if (blade != null)
            {
                GameObject trailPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                SerializedObject so = new SerializedObject(blade);
                so.FindProperty("trailPrefab").objectReferenceValue = trailPrefab;
                so.ApplyModifiedProperties();
                Debug.Log("✅ 已自动关联 BladeTrail 到 Blade 组件");
            }

            AssetDatabase.Refresh();
            Debug.Log($"✅ BladeTrail 预制体已创建: {path}");
        }
    }
}

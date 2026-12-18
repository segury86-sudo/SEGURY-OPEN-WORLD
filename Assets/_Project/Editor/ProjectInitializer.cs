using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using SeguryOpenWorld;

namespace SeguryOpenWorld.EditorTools
{
    public static class ProjectInitializer
    {
        [MenuItem("SEGURY SYSTEMS/Initialize SEGURY OPEN WORLD")]
        public static void Initialize()
        {
            Configure();

            EditorUtility.DisplayDialog(
                "SEGURY SYSTEMS",
                "Proyecto inicializado correctamente.",
                "Aceptar"
            );
        }

        public static void Configure()
        {
            Debug.Log("SEGURY: INITIALIZING PROJECT");

            PlayerSettings.companyName = "SEGURY SYSTEMS";
            PlayerSettings.productName = "SEGURY OPEN WORLD";

            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android,
                "com.segury.systems.openworld"
            );

            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel23;

            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;

            Debug.Log("SEGURY: GENERATING STORE CATALOG");
            ItemCatalogGenerator.EnsureCatalog();

            Debug.Log("SEGURY: GENERATING MAIN SCENE");
            MainSceneGenerator.GenerateScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string scenePath =
                "Assets/_Project/Scenes/MainScene.unity";

            string catalogPath =
                "Assets/_Project/Resources/SEGURY/ItemCatalog.asset";

            if (!System.IO.File.Exists(scenePath))
                throw new System.IO.FileNotFoundException(
                    "MAIN SCENE WAS NOT GENERATED", scenePath
                );

            if (AssetDatabase.LoadAssetAtPath<ItemCatalog>(
                catalogPath) == null)
                throw new System.InvalidOperationException(
                    "ITEM CATALOG WAS NOT GENERATED"
                );

            Debug.Log(
                "SEGURY OPEN WORLD: INITIALIZATION COMPLETED"
            );
        }
    }
}

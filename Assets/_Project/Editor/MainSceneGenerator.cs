using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using SeguryOpenWorld;

namespace SeguryOpenWorld.EditorTools
{
    public static class MainSceneGenerator
    {
        private const string ScenePath =
            "Assets/_Project/Scenes/MainScene.unity";

        [MenuItem("SEGURY SYSTEMS/Generate Main Scene")]
        public static void Generate()
        {
            GenerateScene();

            EditorUtility.DisplayDialog(
                "SEGURY SYSTEMS",
                "MainScene generada correctamente.",
                "Aceptar"
            );
        }

        public static void GenerateScene()
        {
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            scene.name = "MainScene";

            GameObject ground =
                GameObject.CreatePrimitive(PrimitiveType.Plane);

            ground.name = "World_Ground";
            ground.transform.localScale =
                new Vector3(20, 1, 20);

            Material grass =
                new Material(Shader.Find("Standard"));

            grass.color = new Color(0.20f, 0.38f, 0.18f);

            ground.GetComponent<Renderer>().sharedMaterial = grass;

            GameObject player =
                GameObject.CreatePrimitive(PrimitiveType.Capsule);

            player.name = "Player";
            player.transform.position = new Vector3(0, 1, 0);

            Object.DestroyImmediate(
                player.GetComponent<CapsuleCollider>()
            );

            CharacterController controller =
                player.AddComponent<CharacterController>();

            controller.height = 2f;
            controller.radius = 0.5f;

            player.AddComponent<PlayerController>();

            GameObject cameraObject =
                new GameObject("Main Camera");

            cameraObject.tag = "MainCamera";

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;

            cameraObject.transform.position =
                new Vector3(0, 4, -7);

            cameraObject.transform.LookAt(
                player.transform.position + Vector3.up * 1.5f
            );

            ThirdPersonCamera follow =
                cameraObject.AddComponent<ThirdPersonCamera>();

            SerializedObject serializedCamera =
                new SerializedObject(follow);

            serializedCamera.FindProperty("target")
                .objectReferenceValue = player.transform;

            serializedCamera.ApplyModifiedProperties();

            GameObject sun =
                new GameObject("Directional Light");

            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;

            sun.transform.rotation =
                Quaternion.Euler(50, -30, 0);

            GameObject core =
                new GameObject("SEGURY CORE");

            core.AddComponent<GameBootstrap>();
            core.AddComponent<MobileHUD>();
            core.AddComponent<StoreSecurityUI>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes =
                new EditorBuildSettingsScene[]
                {
                    new EditorBuildSettingsScene(ScenePath, true)
                };

            Debug.Log(
                "SEGURY OPEN WORLD: MAIN SCENE GENERATED"
            );
        }
    }
}

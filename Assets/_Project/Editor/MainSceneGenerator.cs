using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using SeguryOpenWorld;

namespace SeguryOpenWorld.EditorTools
{
    public static class MainSceneGenerator
    {
        [MenuItem("SEGURY SYSTEMS/Generate Main Scene")]
        public static void Generate()
        {
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            scene.name = "MainScene";

            // TERRENO
            GameObject ground = GameObject.CreatePrimitive(
                PrimitiveType.Plane
            );

            ground.name = "World_Ground";
            ground.transform.localScale = new Vector3(20, 1, 20);

            Material grass = new Material(Shader.Find("Standard"));
            grass.color = new Color(0.20f, 0.38f, 0.18f);
            ground.GetComponent<Renderer>().sharedMaterial = grass;

            // JUGADOR
            GameObject player = GameObject.CreatePrimitive(
                PrimitiveType.Capsule
            );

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

            // CÁMARA
            GameObject cameraObject = new GameObject("Main Camera");

            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            camera.fieldOfView = 65f;

            ThirdPersonCamera follow =
                cameraObject.AddComponent<ThirdPersonCamera>();

            SerializedObject serializedCamera =
                new SerializedObject(follow);

            serializedCamera.FindProperty("target").objectReferenceValue =
                player.transform;

            serializedCamera.ApplyModifiedProperties();

            // ILUMINACIÓN
            GameObject sun = new GameObject("Directional Light");

            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;

            sun.transform.rotation = Quaternion.Euler(50, -30, 0);

            // SISTEMA CENTRAL
            GameObject core = new GameObject("SEGURY CORE");
            core.AddComponent<GameBootstrap>();

            // GUARDAR ESCENA
            const string scenePath =
                "Assets/_Project/Scenes/MainScene.unity";

            EditorSceneManager.SaveScene(scene, scenePath);

            EditorBuildSettings.scenes =
                new EditorBuildSettingsScene[]
                {
                    new EditorBuildSettingsScene(scenePath, true)
                };

            Debug.Log(
                "SEGURY OPEN WORLD: MAIN SCENE GENERATED"
            );

            EditorUtility.DisplayDialog(
                "SEGURY SYSTEMS",
                "MainScene generada correctamente.",
                "Aceptar"
            );
        }
    }
}

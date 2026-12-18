using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SeguryOpenWorld
{
    public class MobileHUD : MonoBehaviour
    {
        private PlayerController player;
        private MobileJoystick joystick;
        private ThirdPersonCamera cameraController;

        private Font font;
        private Text moneyText;

        private void Start()
        {
            player = FindObjectOfType<PlayerController>();
            cameraController = FindObjectOfType<ThirdPersonCamera>();

            if (player == null)
            {
                Debug.LogError("SEGURY HUD: PLAYER NOT FOUND");
                return;
            }

            if (cameraController != null)
                player.SetCameraTransform(cameraController.transform);
            else
                Debug.LogWarning("SEGURY HUD: CAMERA NOT FOUND");

            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            CreateEventSystem();
            CreateInterface();

            RefreshMoneyDisplay();

            if (GameEconomy.Instance != null)
                GameEconomy.Instance.OnEconomyChanged += RefreshMoneyDisplay;

            Debug.Log("SEGURY MOBILE HUD ONLINE");
        }

        private void OnDestroy()
        {
            if (GameEconomy.Instance != null)
                GameEconomy.Instance.OnEconomyChanged -= RefreshMoneyDisplay;
        }

        private void RefreshMoneyDisplay()
        {
            if (moneyText == null)
                return;

            GameEconomy economy = GameEconomy.Instance;

            if (economy == null)
            {
                moneyText.text = "DINERO --";
                return;
            }

            moneyText.text = economy.IsUnlimited
                ? "DINERO  ∞"
                : "DINERO  " + economy.Balance.ToString("N0");
        }

        private void Update()
        {
            if (player != null && joystick != null)
                player.SetMobileInput(joystick.Input);
        }

        private void CreateEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
                return;

            GameObject eventObject = new GameObject("SEGURY EVENT SYSTEM");

            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }

        private void CreateInterface()
        {
            GameObject canvasObject = new GameObject("SEGURY MOBILE HUD");

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            CreateStatusPanel(canvas.transform);
            CreateCameraTouchArea(canvas.transform);
            CreateJoystick(canvas.transform);
            CreateActionButton(
                canvas.transform,
                "JUMP",
                new Vector2(1, 0),
                new Vector2(-145, 145),
                Jump
            );

            CreateActionButton(
                canvas.transform,
                "USE",
                new Vector2(1, 0),
                new Vector2(-300, 115),
                Interact
            );
        }

        private void CreateStatusPanel(Transform parent)
        {
            GameObject panel = CreateImage(
                "SEGURY STATUS",
                parent,
                new Vector2(0, 1),
                new Vector2(25, -25),
                new Vector2(330, 145),
                new Color(0.02f, 0.02f, 0.02f, 0.85f)
            );

            CreateText(
                "SEGURY SYSTEMS  |  S.S.C.",
                panel.transform,
                new Vector2(0, 1),
                new Vector2(12, -10),
                new Vector2(300, 30),
                22,
                Color.green
            );

            CreateText(
                "HP  100     ENERGY  100",
                panel.transform,
                new Vector2(0, 1),
                new Vector2(12, -48),
                new Vector2(300, 30),
                19,
                Color.white
            );

            moneyText = CreateText(
                "DINERO  ∞",
                panel.transform,
                new Vector2(0, 1),
                new Vector2(12, -83),
                new Vector2(300, 30),
                21,
                Color.green
            );
        }

        private void CreateCameraTouchArea(Transform parent)
        {
            if (cameraController == null)
            {
                Debug.LogWarning("SEGURY HUD: CAMERA NOT FOUND");
                return;
            }

            GameObject area = new GameObject("CAMERA LOOK AREA");
            area.transform.SetParent(parent, false);

            RectTransform rect = area.AddComponent<RectTransform>();
            // Zona central-derecha: deja libres los botones inferiores
            // y el acceso superior a STORE SECURITY.
            rect.anchorMin = new Vector2(0.52f, 0.25f);
            rect.anchorMax = new Vector2(0.98f, 0.78f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);

            Image image = area.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.001f);
            image.raycastTarget = true;

            MobileTouchLook touch = area.AddComponent<MobileTouchLook>();
            touch.Setup(cameraController);

            Debug.Log("SEGURY HUD: CAMERA TOUCH ONLINE");
        }

        private void CreateJoystick(Transform parent)
        {
            GameObject background = CreateImage(
                "JOYSTICK BACKGROUND",
                parent,
                Vector2.zero,
                new Vector2(150, 150),
                new Vector2(170, 170),
                new Color(0.02f, 0.02f, 0.02f, 0.7f)
            );

            GameObject handle = CreateImage(
                "JOYSTICK HANDLE",
                background.transform,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(65, 65),
                new Color(0.1f, 0.85f, 0.25f, 0.9f)
            );

            joystick = background.AddComponent<MobileJoystick>();

            joystick.Setup(
                background.GetComponent<RectTransform>(),
                handle.GetComponent<RectTransform>()
            );
        }

        private void CreateActionButton(
            Transform parent,
            string label,
            Vector2 anchor,
            Vector2 position,
            UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = CreateImage(
                label + " BUTTON",
                parent,
                anchor,
                position,
                new Vector2(115, 115),
                new Color(0.55f, 0.04f, 0.04f, 0.9f)
            );

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            button.onClick.AddListener(action);

            CreateText(
                label,
                buttonObject.transform,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(105, 60),
                22,
                Color.white
            );
        }

        private GameObject CreateImage(
            string objectName,
            Transform parent,
            Vector2 anchor,
            Vector2 position,
            Vector2 size,
            Color color)
        {
            GameObject obj = new GameObject(objectName);

            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = obj.AddComponent<Image>();
            image.color = color;

            return obj;
        }

        private Text CreateText(
            string content,
            Transform parent,
            Vector2 anchor,
            Vector2 position,
            Vector2 size,
            int fontSize,
            Color color)
        {
            GameObject obj = new GameObject(content);

            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = obj.AddComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.raycastTarget = false;

            return text;
        }

        private void Jump()
        {
            if (player != null)
                player.Jump();
        }

        private void Interact()
        {
            Debug.Log("SEGURY: INTERACTION REQUESTED");
        }
    }
}

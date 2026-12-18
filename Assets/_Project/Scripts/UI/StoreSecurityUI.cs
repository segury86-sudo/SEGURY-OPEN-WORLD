using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SeguryOpenWorld
{
    public class StoreSecurityUI : MonoBehaviour
    {
        private enum ViewMode { Shop, Inventory, Garage }

        private GameEconomy economy;
        private ItemCatalog catalog;
        private Font font;

        private GameObject panel;
        private Transform itemContent;
        private Text statusText;

        private ViewMode view = ViewMode.Shop;
        private ItemCategory category = ItemCategory.Weapon;

        private readonly Color black =
            new Color(0.025f, 0.025f, 0.025f, 0.97f);

        private readonly Color dark =
            new Color(0.10f, 0.10f, 0.10f, 1f);

        private readonly Color red =
            new Color(0.65f, 0.035f, 0.035f, 1f);

        private readonly Color green =
            new Color(0.05f, 0.60f, 0.16f, 1f);

        private void Start()
        {
            economy = GameEconomy.Instance;
            catalog = Resources.Load<ItemCatalog>(
                "SEGURY/ItemCatalog"
            );

            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            CreateInterface();

            if (economy != null)
                economy.OnEconomyChanged += Refresh;

            if (catalog == null)
                Debug.LogError(
                    "STORE SECURITY: CATALOG NOT FOUND"
                );

            Refresh();
        }

        private void OnDestroy()
        {
            if (economy != null)
                economy.OnEconomyChanged -= Refresh;
        }

        private void CreateInterface()
        {
            GameObject canvasObject =
                new GameObject("STORE SECURITY CANVAS");

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler =
                canvasObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;

            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            Button launcher = MakeButton(
                "STORE SECURITY",
                canvasObject.transform,
                red,
                Open
            );

            RectTransform launchRect =
                launcher.GetComponent<RectTransform>();

            launchRect.anchorMin = new Vector2(1, 1);
            launchRect.anchorMax = new Vector2(1, 1);
            launchRect.pivot = new Vector2(1, 1);
            launchRect.anchoredPosition = new Vector2(-25, -190);
            launchRect.sizeDelta = new Vector2(270, 75);

            panel = MakePanel(canvasObject.transform);
            panel.SetActive(false);
        }

        private GameObject MakePanel(Transform parent)
        {
            GameObject root = new GameObject("STORE PANEL");
            root.transform.SetParent(parent, false);

            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.035f, 0.04f);
            rect.anchorMax = new Vector2(0.965f, 0.96f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = root.AddComponent<Image>();
            image.color = black;

            VerticalLayoutGroup layout =
                root.AddComponent<VerticalLayoutGroup>();

            layout.padding = new RectOffset(18, 18, 18, 18);
            layout.spacing = 10;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            MakeButton("CERRAR", root.transform, red, Close);

            MakeLabel(
                "SEGURY SYSTEMS  |  STORE SECURITY",
                root.transform, 27, green, 55
            );

            CreateNavigation(root.transform);
            CreateCategories(root.transform);
            CreateItemList(root.transform);

            statusText = MakeLabel(
                "DINERO: ∞",
                root.transform, 20, green, 45
            );

            return root;
        }

        private void CreateNavigation(Transform parent)
        {
            MakeButton("TIENDA", parent, green,
                () => ChangeView(ViewMode.Shop));

            MakeButton("INVENTARIO", parent, dark,
                () => ChangeView(ViewMode.Inventory));

            MakeButton("GARAJE", parent, dark,
                () => ChangeView(ViewMode.Garage));
        }

        private void CreateCategories(Transform parent)
        {
            MakeButton("ARMAS", parent, dark,
                () => SelectCategory(ItemCategory.Weapon));

            MakeButton("MUNICIÓN", parent, dark,
                () => SelectCategory(ItemCategory.Ammunition));

            MakeButton("AUTOS", parent, dark,
                () => SelectCategory(ItemCategory.GroundVehicle));

            MakeButton("AVIONES", parent, dark,
                () => SelectCategory(ItemCategory.Aircraft));

            MakeButton("HELICÓPTEROS", parent, dark,
                () => SelectCategory(ItemCategory.Helicopter));

            MakeButton("BLINDADOS", parent, dark,
                () => SelectCategory(ItemCategory.ArmoredVehicle));
        }

        private void CreateItemList(Transform parent)
        {
            GameObject scrollObject = new GameObject("ITEM SCROLL");
            scrollObject.transform.SetParent(parent, false);

            RectTransform rect =
                scrollObject.AddComponent<RectTransform>();

            rect.sizeDelta = new Vector2(0, 450);

            LayoutElement element =
                scrollObject.AddComponent<LayoutElement>();

            element.flexibleHeight = 1;
            element.minHeight = 180;

            Image image = scrollObject.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.25f);

            ScrollRect scroll =
                scrollObject.AddComponent<ScrollRect>();

            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            GameObject viewport = new GameObject("VIEWPORT");
            viewport.transform.SetParent(scrollObject.transform, false);

            RectTransform viewRect =
                viewport.AddComponent<RectTransform>();

            viewRect.anchorMin = Vector2.zero;
            viewRect.anchorMax = Vector2.one;
            viewRect.offsetMin = Vector2.zero;
            viewRect.offsetMax = Vector2.zero;

            viewport.AddComponent<RectMask2D>();

            GameObject content = new GameObject("CONTENT");
            content.transform.SetParent(viewport.transform, false);

            RectTransform contentRect =
                content.AddComponent<RectTransform>();

            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentLayout =
                content.AddComponent<VerticalLayoutGroup>();

            contentLayout.padding = new RectOffset(10, 10, 10, 10);
            contentLayout.spacing = 10;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = false;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            ContentSizeFitter fitter =
                content.AddComponent<ContentSizeFitter>();

            fitter.verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewRect;
            scroll.content = contentRect;

            itemContent = content.transform;
        }

        private void SelectCategory(ItemCategory selected)
        {
            category = selected;
            view = ViewMode.Shop;
            Refresh();
        }

        private void ChangeView(ViewMode selected)
        {
            view = selected;
            Refresh();
        }

        private void Open()
        {
            if (panel != null)
            {
                panel.SetActive(true);
                Refresh();
            }
        }

        private void Close()
        {
            if (panel != null)
                panel.SetActive(false);
        }

        private void Refresh()
        {
            if (itemContent == null)
                return;

            foreach (Transform child in itemContent)
                Destroy(child.gameObject);

            if (economy == null || catalog == null)
            {
                AddMessage("ECONOMÍA O CATÁLOGO NO DISPONIBLE.");
                UpdateStatus();
                return;
            }

            if (view == ViewMode.Shop)
                ShowShop();
            else if (view == ViewMode.Inventory)
                ShowInventory();
            else
                ShowGarage();

            UpdateStatus();
        }

        private void ShowShop()
        {
            List<ItemDefinition> items =
                catalog.GetByCategory(category);

            if (items.Count == 0)
            {
                AddMessage("NO HAY ARTÍCULOS EN ESTA CATEGORÍA.");
                return;
            }

            foreach (ItemDefinition item in items)
            {
                GameObject card = MakeCard();

                MakeLabel(
                    item.DisplayName,
                    card.transform, 24, green, 45
                );

                MakeLabel(
                    item.Description,
                    card.transform, 18, Color.white, 45
                );

                MakeLabel(
                    "PRECIO: " + item.Price.ToString("N0") +
                    " MONEDAS | UNIDADES: " +
                    item.UnitsPerPurchase,
                    card.transform, 18, Color.yellow, 40
                );

                if (item.IsUnique && economy.IsUnlocked(item.Id))
                {
                    MakeButton(
                        "ADQUIRIDO",
                        card.transform,
                        dark,
                        null
                    );
                }
                else
                {
                    string itemId = item.Id;

                    MakeButton(
                        "COMPRAR",
                        card.transform,
                        green,
                        () => Purchase(itemId)
                    );
                }
            }
        }

        private void Purchase(string itemId)
        {
            if (economy == null || catalog == null)
                return;

            bool success =
                economy.TryPurchase(catalog, itemId);

            if (success)
                Debug.Log("SEGURY STORE: PURCHASE SUCCESS");
            else
                Debug.LogWarning("SEGURY STORE: PURCHASE FAILED");

            Refresh();
        }

        private void ShowInventory()
        {
            IReadOnlyList<GameEconomy.InventoryEntry> inventory =
                economy.GetInventory();

            if (inventory.Count == 0)
            {
                AddMessage("INVENTARIO VACÍO.");
                return;
            }

            foreach (GameEconomy.InventoryEntry entry in inventory)
            {
                ItemDefinition item = catalog.Find(entry.itemId);

                string itemName = item != null
                    ? item.DisplayName
                    : entry.itemId;

                GameObject card = MakeCard();

                MakeLabel(
                    itemName,
                    card.transform, 23, green, 40
                );

                MakeLabel(
                    "CANTIDAD: " + entry.quantity,
                    card.transform, 19, Color.white, 35
                );
            }
        }

        private void ShowGarage()
        {
            List<ItemDefinition> vehicles =
                economy.GetGarageItems(catalog);

            if (vehicles.Count == 0)
            {
                AddMessage("TU GARAJE ESTÁ VACÍO.");
                return;
            }

            foreach (ItemDefinition vehicle in vehicles)
            {
                GameObject card = MakeCard();

                MakeLabel(
                    vehicle.DisplayName,
                    card.transform, 23, green, 40
                );

                MakeLabel(
                    "VEHÍCULO DESBLOQUEADO",
                    card.transform, 18, Color.white, 35
                );
            }
        }

        private void AddMessage(string message)
        {
            MakeLabel(
                message,
                itemContent, 22, Color.white, 70
            );
        }

        private void UpdateStatus()
        {
            if (statusText == null || economy == null)
                return;

            string money = economy.IsUnlimited
                ? "∞"
                : economy.Balance.ToString("N0");

            statusText.text =
                "DINERO: " + money +
                "     |     ARTÍCULOS: " +
                economy.UnlockedCount +
                "     |     S.S.C.";
        }

        private GameObject MakeCard()
        {
            GameObject card = new GameObject("ITEM CARD");
            card.transform.SetParent(itemContent, false);

            Image image = card.AddComponent<Image>();
            image.color = dark;

            VerticalLayoutGroup layout =
                card.AddComponent<VerticalLayoutGroup>();

            layout.padding = new RectOffset(12, 12, 10, 10);
            layout.spacing = 5;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            LayoutElement element =
                card.AddComponent<LayoutElement>();

            element.minHeight = 120;

            return card;
        }

        private Text MakeLabel(
            string value,
            Transform parent,
            int size,
            Color color,
            float height)
        {
            GameObject obj = new GameObject("LABEL");
            obj.transform.SetParent(parent, false);

            Text text = obj.AddComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;

            LayoutElement element =
                obj.AddComponent<LayoutElement>();

            element.minHeight = height;
            element.preferredHeight = height;
            element.flexibleWidth = 1;

            return text;
        }

        private Button MakeButton(
            string label,
            Transform parent,
            Color color,
            Action action)
        {
            GameObject obj = new GameObject(label);
            obj.transform.SetParent(parent, false);

            Image image = obj.AddComponent<Image>();
            image.color = color;

            Button button = obj.AddComponent<Button>();
            button.targetGraphic = image;

            if (action != null)
                button.onClick.AddListener(() => action());

            LayoutElement element =
                obj.AddComponent<LayoutElement>();

            element.minHeight = 55;
            element.preferredHeight = 55;
            element.flexibleWidth = 1;

            GameObject textObject = new GameObject("BUTTON TEXT");
            textObject.transform.SetParent(obj.transform, false);

            RectTransform rect =
                textObject.AddComponent<RectTransform>();

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Text text = textObject.AddComponent<Text>();
            text.text = label;
            text.font = font;
            text.fontSize = 19;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;

            return button;
        }
    }
}

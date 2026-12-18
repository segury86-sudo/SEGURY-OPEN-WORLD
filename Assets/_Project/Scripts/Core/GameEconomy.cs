using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeguryOpenWorld
{
    public class GameEconomy : MonoBehaviour
    {
        public static GameEconomy Instance { get; private set; }

        private const string SaveKey = "SEGURY_ECONOMY_DATA";
        private const int MaxTransactions = 50;

        [Serializable]
        public class Transaction
        {
            public string itemId;
            public long price;
            public string operation;
            public string date;
        }

        [Serializable]
        public class InventoryEntry
        {
            public string itemId;
            public int quantity;
        }

        [Serializable]
        private class EconomyData
        {
            public bool unlimitedMoney = true;
            public long balance = 0;
            public List<string> unlockedItems = new List<string>();
            public List<InventoryEntry> inventory =
                new List<InventoryEntry>();
            public List<Transaction> transactions =
                new List<Transaction>();
        }

        [Header("SEGURY ECONOMY")]
        [SerializeField] private bool unlimitedMoney = true;
        [SerializeField] private long initialBalance = 0;

        private EconomyData data = new EconomyData();
        private HashSet<string> unlocked = new HashSet<string>();

        public event Action OnEconomyChanged;
        public event Action<Transaction> OnTransaction;

        public bool IsUnlimited => data.unlimitedMoney;
        public long Balance => data.balance;
        public int UnlockedCount => unlocked.Count;
        public int TransactionCount => data.transactions.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            LoadData();
            Debug.Log("SEGURY ECONOMY AND INVENTORY ONLINE");
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void LoadData()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string savedJson = PlayerPrefs.GetString(SaveKey);

                try
                {
                    EconomyData loaded =
                        JsonUtility.FromJson<EconomyData>(savedJson);

                    if (loaded == null)
                        throw new FormatException(
                            "Saved economy data is invalid.");

                    data = loaded;
                }
                catch (Exception exception)
                {
                    const string backupKey =
                        SaveKey + "_CORRUPT_BACKUP";

                    if (!PlayerPrefs.HasKey(backupKey))
                    {
                        PlayerPrefs.SetString(backupKey, savedJson);
                        PlayerPrefs.Save();
                    }

                    Debug.LogError(
                        "SEGURY: ECONOMY DATA RECOVERY: " +
                        exception.Message);

                    data = new EconomyData();
                    data.unlimitedMoney = unlimitedMoney;
                    data.balance = Math.Max(0, initialBalance);
                }
            }
            else
            {
                data.unlimitedMoney = unlimitedMoney;
                data.balance = Math.Max(0, initialBalance);
            }

            if (data.unlockedItems == null)
                data.unlockedItems = new List<string>();

            if (data.inventory == null)
                data.inventory = new List<InventoryEntry>();

            if (data.transactions == null)
                data.transactions = new List<Transaction>();

            data.balance = Math.Max(0L, data.balance);

            data.transactions.RemoveAll(
                entry => entry == null);

            while (data.transactions.Count > MaxTransactions)
                data.transactions.RemoveAt(0);

            // Normalizar inventario y consolidar entradas duplicadas.
            Dictionary<string, InventoryEntry> normalized =
                new Dictionary<string, InventoryEntry>();

            List<InventoryEntry> cleanInventory =
                new List<InventoryEntry>();

            foreach (InventoryEntry entry in data.inventory)
            {
                if (entry == null ||
                    string.IsNullOrWhiteSpace(entry.itemId) ||
                    entry.quantity <= 0)
                    continue;

                if (normalized.TryGetValue(
                    entry.itemId, out InventoryEntry existing))
                {
                    existing.quantity =
                        existing.quantity > int.MaxValue - entry.quantity
                        ? int.MaxValue
                        : existing.quantity + entry.quantity;
                }
                else
                {
                    InventoryEntry copy = new InventoryEntry
                    {
                        itemId = entry.itemId,
                        quantity = entry.quantity
                    };

                    normalized.Add(copy.itemId, copy);
                    cleanInventory.Add(copy);
                }
            }

            data.inventory = cleanInventory;
            unlocked = new HashSet<string>();

            foreach (InventoryEntry entry in data.inventory)
                unlocked.Add(entry.itemId);

            // Migrar artículos antiguos solo si aún no existen
            // en el inventario, evitando duplicarlos al iniciar.
            foreach (string id in data.unlockedItems)
            {
                if (string.IsNullOrWhiteSpace(id))
                    continue;

                unlocked.Add(id);

                if (!data.inventory.Exists(
                    item => item != null && item.itemId == id))
                {
                    data.inventory.Add(new InventoryEntry
                    {
                        itemId = id,
                        quantity = 1
                    });
                }
            }

            data.inventory.RemoveAll(item =>
                item == null ||
                string.IsNullOrWhiteSpace(item.itemId) ||
                item.quantity <= 0);

            SaveData();
        }

        private void SaveData()
        {
            data.unlockedItems = new List<string>(unlocked);
            PlayerPrefs.SetString(
                SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public bool CanAfford(long price)
        {
            return price >= 0 &&
                (data.unlimitedMoney || data.balance >= price);
        }

        public bool TryPurchase(
            ItemCatalog catalog, string itemId)
        {
            if (catalog == null ||
                string.IsNullOrWhiteSpace(itemId))
                return false;

            ItemDefinition item = catalog.Find(itemId);

            if (item == null || !item.IsValid)
                return false;

            if (item.IsUnique && IsUnlocked(itemId))
                return false;

            if (!CanAfford(item.Price))
                return false;

            if (!data.unlimitedMoney)
                data.balance -= item.Price;

            AddInventoryUnits(item.Id, item.UnitsPerPurchase);

            RecordTransaction(item.Id, item.Price, "PURCHASE");
            SaveData();
            OnEconomyChanged?.Invoke();

            Debug.Log("SEGURY PURCHASE SUCCESS: " + item.DisplayName);
            return true;
        }

        private void AddInventoryUnits(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
                return;

            InventoryEntry entry = data.inventory.Find(
                item => item != null && item.itemId == itemId);

            if (entry == null)
            {
                entry = new InventoryEntry
                {
                    itemId = itemId,
                    quantity = 0
                };
                data.inventory.Add(entry);
            }

            entry.quantity = entry.quantity > int.MaxValue - amount
                ? int.MaxValue
                : entry.quantity + amount;

            unlocked.Add(itemId);
        }

        public int GetQuantity(string itemId)
        {
            InventoryEntry entry = data.inventory.Find(
                item => item != null && item.itemId == itemId);

            return entry != null ? entry.quantity : 0;
        }

        public bool IsUnlocked(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) &&
                unlocked.Contains(itemId);
        }

        public bool TryUnlockFree(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) ||
                IsUnlocked(itemId))
                return false;

            AddInventoryUnits(itemId, 1);
            RecordTransaction(itemId, 0, "FREE UNLOCK");
            SaveData();
            OnEconomyChanged?.Invoke();
            return true;
        }

        public IReadOnlyList<InventoryEntry> GetInventory()
        {
            List<InventoryEntry> snapshot =
                new List<InventoryEntry>();

            foreach (InventoryEntry entry in data.inventory)
            {
                if (entry == null)
                    continue;

                snapshot.Add(new InventoryEntry
                {
                    itemId = entry.itemId,
                    quantity = entry.quantity
                });
            }

            return snapshot.AsReadOnly();
        }

        public List<ItemDefinition> GetGarageItems(ItemCatalog catalog)
        {
            List<ItemDefinition> garage =
                new List<ItemDefinition>();

            if (catalog == null)
                return garage;

            foreach (ItemDefinition item in catalog.Items)
            {
                if (item == null || !item.IsValid)
                    continue;

                bool vehicle =
                    item.Category == ItemCategory.GroundVehicle ||
                    item.Category == ItemCategory.Aircraft ||
                    item.Category == ItemCategory.Helicopter ||
                    item.Category == ItemCategory.ArmoredVehicle;

                if (vehicle && IsUnlocked(item.Id))
                    garage.Add(item);
            }

            return garage;
        }

        public void AddFunds(long amount)
        {
            if (amount <= 0 || data.unlimitedMoney)
                return;

            data.balance = data.balance > long.MaxValue - amount
                ? long.MaxValue
                : data.balance + amount;

            RecordTransaction("CURRENCY", amount, "ADD FUNDS");
            SaveData();
            OnEconomyChanged?.Invoke();
        }

        public void SetUnlimitedMoney(bool enabled)
        {
            data.unlimitedMoney = enabled;
            SaveData();
            OnEconomyChanged?.Invoke();
        }

        public IReadOnlyList<Transaction> GetHistory()
        {
            List<Transaction> snapshot =
                new List<Transaction>();

            foreach (Transaction entry in data.transactions)
            {
                if (entry == null)
                    continue;

                snapshot.Add(new Transaction
                {
                    itemId = entry.itemId,
                    price = entry.price,
                    operation = entry.operation,
                    date = entry.date
                });
            }

            return snapshot.AsReadOnly();
        }

        private void RecordTransaction(
            string itemId, long price, string operation)
        {
            Transaction transaction = new Transaction
            {
                itemId = itemId,
                price = price,
                operation = operation,
                date = DateTime.UtcNow.ToString("o")
            };

            data.transactions.Add(transaction);

            while (data.transactions.Count > MaxTransactions)
                data.transactions.RemoveAt(0);

            OnTransaction?.Invoke(new Transaction
            {
                itemId = transaction.itemId,
                price = transaction.price,
                operation = transaction.operation,
                date = transaction.date
            });
        }
    }
}

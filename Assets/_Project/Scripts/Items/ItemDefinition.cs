using System;
using UnityEngine;

namespace SeguryOpenWorld
{
    public enum ItemCategory
    {
        Weapon,
        Ammunition,
        GroundVehicle,
        Aircraft,
        Helicopter,
        ArmoredVehicle,
        Consumable,
        Equipment,
        Cosmetic,
        Upgrade,
        Property
    }

    [Serializable]
    public sealed class ItemDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private string description;
        [SerializeField] private ItemCategory category;
        [SerializeField] private long price;
        [SerializeField] private bool unique = true;
        [SerializeField] private int unitsPerPurchase = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public ItemCategory Category => category;
        public long Price => price;
        public bool IsUnique => unique;
        public int UnitsPerPurchase => Mathf.Max(1, unitsPerPurchase);

        public bool IsValid =>
            !string.IsNullOrWhiteSpace(id) &&
            !string.IsNullOrWhiteSpace(displayName) &&
            price >= 0 &&
            unitsPerPurchase > 0;

        public ItemDefinition(
            string itemId,
            string name,
            string details,
            ItemCategory itemCategory,
            long itemPrice,
            bool isUnique,
            int quantity = 1)
        {
            id = itemId;
            displayName = name;
            description = details;
            category = itemCategory;
            price = Math.Max(0, itemPrice);
            unique = isUnique;
            unitsPerPurchase = Math.Max(1, quantity);
        }
    }
}

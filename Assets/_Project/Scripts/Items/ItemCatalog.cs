using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeguryOpenWorld
{
    [CreateAssetMenu(
        fileName = "ItemCatalog",
        menuName = "SEGURY SYSTEMS/Store Security"
    )]
    public sealed class ItemCatalog : ScriptableObject
    {
        public const string StoreName = "Store security";

        [SerializeField] private int catalogVersion = 1;
        [SerializeField] private List<ItemDefinition> items =
            new List<ItemDefinition>();

        public string Name => StoreName;
        public int Version => catalogVersion;
        private List<ItemDefinition> GetItems()
        {
            if (items == null)
                items = new List<ItemDefinition>();

            return items;
        }

        public IReadOnlyList<ItemDefinition> Items => GetItems();
        public int Count => GetItems().Count;

        public ItemDefinition Find(string id)
        {
            return GetItems().Find(item =>
                item != null &&
                string.Equals(item.Id, id, StringComparison.Ordinal));
        }

        public List<ItemDefinition> GetByCategory(
            ItemCategory category)
        {
            return GetItems().FindAll(item =>
                item != null &&
                item.IsValid &&
                item.Category == category);
        }

        public List<ItemDefinition> GetShopItems()
        {
            return GetItems().FindAll(item =>
                item != null && item.IsValid);
        }

#if UNITY_EDITOR
        public void PopulateDefaults()
        {
            items = new List<ItemDefinition>();

            // ARMAS FICTICIAS
            Add("weapon_pistol", "Pistola urbana",
                ItemCategory.Weapon, 500);

            Add("weapon_revolver", "Revólver clásico",
                ItemCategory.Weapon, 750);

            Add("weapon_shotgun", "Escopeta urbana",
                ItemCategory.Weapon, 1200);

            Add("weapon_smg", "Subfusil compacto",
                ItemCategory.Weapon, 1800);

            Add("weapon_carbine", "Carabina táctica ficticia",
                ItemCategory.Weapon, 2100);

            Add("weapon_rifle", "Rifle de videojuego",
                ItemCategory.Weapon, 2500);

            Add("weapon_sniper", "Rifle de precisión ficticio",
                ItemCategory.Weapon, 3200);

            Add("weapon_heavy", "Lanzador pesado ficticio",
                ItemCategory.Weapon, 5000);

            Add("weapon_energy", "Emisor de energía",
                ItemCategory.Weapon, 6000);

            Add("weapon_katana", "Katana de fantasía",
                ItemCategory.Weapon, 1500);

            Add("weapon_barrett", "Rifle Barrett ficticio",
                ItemCategory.Weapon, 7000);

            Add("weapon_bazooka", "Lanzador de fantasía",
                ItemCategory.Weapon, 5500);

            // MUNICIONES VIRTUALES
            Add("ammo_light", "Paquete ligero x30",
                ItemCategory.Ammunition, 100, false, 30);

            Add("ammo_shells", "Paquete de cartuchos x12",
                ItemCategory.Ammunition, 150, false, 12);

            Add("ammo_precision", "Paquete de precisión x10",
                ItemCategory.Ammunition, 200, false, 10);

            Add("ammo_heavy", "Paquete pesado x5",
                ItemCategory.Ammunition, 350, false, 5);

            Add("ammo_energy", "Celdas de energía x20",
                ItemCategory.Ammunition, 180, false, 20);

            Add("ammo_universal", "Suministro universal x25",
                ItemCategory.Ammunition, 450, false, 25);

            // AUTOMOVILES
            Add("car_compact", "S-01 Compact",
                ItemCategory.GroundVehicle, 2500);

            Add("car_hatchback", "S-02 Hatch",
                ItemCategory.GroundVehicle, 3200);

            Add("car_sedan", "S-03 Sedan",
                ItemCategory.GroundVehicle, 4500);

            Add("car_coupe", "S-04 Coupe",
                ItemCategory.GroundVehicle, 6500);

            Add("car_sport", "S-05 Sport",
                ItemCategory.GroundVehicle, 12000);

            Add("car_hyper", "S-06 Hyper",
                ItemCategory.GroundVehicle, 35000);

            Add("car_muscle", "S-07 Muscle",
                ItemCategory.GroundVehicle, 14000);

            Add("car_luxury", "S-08 Executive",
                ItemCategory.GroundVehicle, 24000);

            Add("car_electric", "S-09 Electric",
                ItemCategory.GroundVehicle, 18000);

            Add("car_suv", "S-10 SUV",
                ItemCategory.GroundVehicle, 11000);

            Add("car_offroad", "S-11 Trail",
                ItemCategory.GroundVehicle, 13500);

            Add("car_pickup", "S-12 Pickup",
                ItemCategory.GroundVehicle, 9000);

            Add("car_van", "S-13 Van",
                ItemCategory.GroundVehicle, 8000);

            Add("car_rally", "S-14 Rally",
                ItemCategory.GroundVehicle, 19000);

            Add("car_motorcycle", "S-15 Moto",
                ItemCategory.GroundVehicle, 5500);

            Add("car_truck", "S-16 Cargo Truck",
                ItemCategory.GroundVehicle, 30000);

            // AVIONES
            Add("aircraft_tourist", "A-01 Tourist",
                ItemCategory.Aircraft, 50000);

            Add("aircraft_cargo", "A-02 Cargo",
                ItemCategory.Aircraft, 85000);

            Add("aircraft_passenger", "A-03 Passenger",
                ItemCategory.Aircraft, 120000);

            Add("aircraft_aero", "A-04 Aero",
                ItemCategory.Aircraft, 70000);

            // HELICOPTEROS
            Add("heli_light", "H-01 Light",
                ItemCategory.Helicopter, 65000);

            Add("heli_rescue", "H-02 Rescue",
                ItemCategory.Helicopter, 90000);

            Add("heli_transport", "H-03 Transport",
                ItemCategory.Helicopter, 110000);

            // BLINDADOS FICTICIOS
            Add("armor_scout", "B-01 Scout",
                ItemCategory.ArmoredVehicle, 150000);

            Add("armor_tank", "B-02 Sentinel",
                ItemCategory.ArmoredVehicle, 250000);

            Add("armor_transport", "B-03 Guardian",
                ItemCategory.ArmoredVehicle, 180000);

            catalogVersion = 1;
        }

        private void Add(
            string id,
            string displayName,
            ItemCategory category,
            long price,
            bool unique = true,
            int quantity = 1)
        {
            items.Add(new ItemDefinition(
                id,
                displayName,
                "Artículo del universo SEGURY OPEN WORLD.",
                category,
                price,
                unique,
                quantity
            ));
        }
#endif
    }
}

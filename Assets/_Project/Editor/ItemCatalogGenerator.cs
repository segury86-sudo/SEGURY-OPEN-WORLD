using System.IO;
using UnityEditor;
using UnityEngine;
using SeguryOpenWorld;

namespace SeguryOpenWorld.EditorTools
{
    public static class ItemCatalogGenerator
    {
        private const string CatalogPath =
            "Assets/_Project/Resources/SEGURY/ItemCatalog.asset";

        [MenuItem("SEGURY SYSTEMS/Generate Store Security")]
        public static void GenerateFromMenu()
        {
            ItemCatalog catalog = EnsureCatalog();

            Selection.activeObject = catalog;
            EditorGUIUtility.PingObject(catalog);

            Debug.Log(
                "STORE SECURITY READY: " + catalog.Count + " ITEMS"
            );
        }

        public static ItemCatalog EnsureCatalog()
        {
            ItemCatalog catalog =
                AssetDatabase.LoadAssetAtPath<ItemCatalog>(
                    CatalogPath
                );

            if (catalog != null)
            {
                if (catalog.Count == 0)
                {
                    catalog.PopulateDefaults();
                    EditorUtility.SetDirty(catalog);
                    AssetDatabase.SaveAssets();
                }

                return catalog;
            }

            string directory = Path.GetDirectoryName(CatalogPath);
            Directory.CreateDirectory(directory);

            catalog = ScriptableObject.CreateInstance<ItemCatalog>();
            catalog.PopulateDefaults();

            AssetDatabase.CreateAsset(catalog, CatalogPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("STORE SECURITY CREATED: " + CatalogPath);

            return catalog;
        }
    }
}

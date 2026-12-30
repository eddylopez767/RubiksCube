using RubiksCube.Core.Net;
using RubiksCube.Data;
using UnityEditor;
using UnityEngine;

namespace RubiksCube.Editor
{
    public static class CatalogValidator
    {
        [MenuItem("RubiksCube/Validate Bundled Catalog")]
        public static void ValidateBundled()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AlgorithmCatalogAsset>(
                "Assets/_Project/ScriptableObjects/Catalog/AlgorithmCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("Catalog asset missing. Run Import Algorithm Catalog first.");
                return;
            }

            if (catalog.CatalogVersion <= 0)
            {
                Debug.LogError("catalog_version must be > 0");
                return;
            }

            foreach (var entry in catalog.Entries)
            {
                if (entry == null) continue;
                if (!string.IsNullOrWhiteSpace(entry.AttributionUrl) &&
                    !AllowedUrlPolicy.TryValidate(entry.AttributionUrl, out _, out var reason))
                {
                    Debug.LogError($"URL rejected for {entry.Id}: {reason}");
                }
            }

            Debug.Log($"Catalog valid: version={catalog.CatalogVersion}, entries={catalog.Entries.Count}");
        }
    }
}
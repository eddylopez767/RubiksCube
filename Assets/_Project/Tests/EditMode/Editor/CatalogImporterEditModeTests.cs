#if UNITY_EDITOR
using NUnit.Framework;
using RubiksCube.Core.Net;
using RubiksCube.Data;
using RubiksCube.Editor;
using UnityEditor;
using UnityEngine;

namespace RubiksCube.Editor.Tests
{
    public sealed class CatalogImporterEditModeTests
    {
        [Test]
        public void Import_Assigns_CatalogVersion()
        {
            var catalog = AlgorithmJsonImporter.ImportFromJson(
                "Assets/_Project/Data/Algorithms/catalog.bundle.json",
                "Assets/_Project/ScriptableObjects/Catalog/AlgorithmCatalog.asset");
            Assert.IsNotNull(catalog);
            Assert.Greater(catalog.CatalogVersion, 0);
        }

        [Test]
        public void Bundled_AttributionUrls_AreAllowlisted()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AlgorithmCatalogAsset>(
                "Assets/_Project/ScriptableObjects/Catalog/AlgorithmCatalog.asset");
            Assert.IsNotNull(catalog);
            foreach (var entry in catalog.Entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.AttributionUrl)) continue;
                Assert.IsTrue(AllowedUrlPolicy.TryValidate(entry.AttributionUrl, out _, out _),
                    entry.Id);
            }
        }
    }
}
#endif
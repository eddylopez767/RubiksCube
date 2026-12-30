using System.IO;
using RubiksCube.Core;
using RubiksCube.Core.Catalog;
using RubiksCube.Core.Net;
using RubiksCube.Data;
using UnityEditor;
using UnityEngine;

namespace RubiksCube.Editor
{
    public static class AlgorithmJsonImporter
    {
        private const string DefaultJsonPath = "Assets/_Project/Data/Algorithms/catalog.bundle.json";
        private const string CatalogOutputPath = "Assets/_Project/ScriptableObjects/Catalog/AlgorithmCatalog.asset";

        [MenuItem("RubiksCube/Import Algorithm Catalog")]
        public static void ImportDefault()
        {
            ImportFromJson(DefaultJsonPath, CatalogOutputPath);
        }

        public static AlgorithmCatalogAsset ImportFromJson(string jsonAssetPath, string catalogAssetPath)
        {
            var jsonText = File.ReadAllText(jsonAssetPath);
            var dto = JsonUtility.FromJson<AlgorithmCatalogDto>(jsonText);
            var catalog = AssetDatabase.LoadAssetAtPath<AlgorithmCatalogAsset>(catalogAssetPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<AlgorithmCatalogAsset>();
                AssetDatabase.CreateAsset(catalog, catalogAssetPath);
            }

            catalog.Meta = dto.meta ?? new CatalogBundleMeta { catalog_version = 1, schema_version = 1 };
            catalog.Entries.Clear();

            var parser = WcaMoveParser.Instance;
            foreach (var entry in dto.entries)
            {
                ValidateEntry(entry, parser);
                var asset = ScriptableObject.CreateInstance<AlgorithmEntryAsset>();
                asset.Id = entry.id;
                asset.Title = entry.title;
                asset.Description = entry.description;
                asset.Category = ParseCategory(entry.category);
                asset.PhaseLabel = entry.phaseLabel;
                asset.AttributionUrl = entry.attributionUrl;
                asset.Steps = new System.Collections.Generic.List<AlgorithmStepAsset>();
                foreach (var step in entry.steps)
                {
                    asset.Steps.Add(new AlgorithmStepAsset
                    {
                        Instruction = step.instruction,
                        ExpectedNotation = step.expectedNotation,
                        SetupFromSolved = step.setupFromSolved,
                        HintNotation = step.hintNotation
                    });
                }

                var entryPath = $"Assets/_Project/ScriptableObjects/Catalog/Entries/{entry.id}.asset";
                var dir = Path.GetDirectoryName(entryPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                AssetDatabase.CreateAsset(asset, entryPath);
                catalog.Entries.Add(asset);
            }

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return catalog;
        }

        private static AlgorithmCategory ParseCategory(string category)
        {
            return category switch
            {
                "lbl_beginner" => AlgorithmCategory.LblBeginner,
                "lbl_phase" => AlgorithmCategory.LblPhase,
                "oll" => AlgorithmCategory.Oll,
                "pll" => AlgorithmCategory.Pll,
                _ => AlgorithmCategory.NamedAlgorithm
            };
        }

        private static void ValidateEntry(AlgorithmEntryDto entry, IMoveParser parser)
        {
            if (!string.IsNullOrWhiteSpace(entry.attributionUrl) &&
                !AllowedUrlPolicy.TryValidate(entry.attributionUrl, out _, out var reason))
            {
                throw new System.InvalidOperationException($"Entry {entry.id}: {reason}");
            }

            foreach (var step in entry.steps)
            {
                if (!string.IsNullOrWhiteSpace(step.expectedNotation) &&
                    !parser.TryParseSequence(step.expectedNotation, out _, out var err))
                {
                    throw new System.InvalidOperationException($"Entry {entry.id}: {err}");
                }

                if (!string.IsNullOrWhiteSpace(step.setupFromSolved) &&
                    !parser.TryParseSequence(step.setupFromSolved, out _, out err))
                {
                    throw new System.InvalidOperationException($"Entry {entry.id} setup: {err}");
                }
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace RubiksCube.Data
{
    [CreateAssetMenu(fileName = "AlgorithmCatalog", menuName = "3x3 Cube Trainer/Algorithm Catalog")]
    public sealed class AlgorithmCatalogAsset : ScriptableObject
    {
        public CatalogBundleMeta Meta = new CatalogBundleMeta { catalog_version = 1, schema_version = 1 };
        public List<AlgorithmEntryAsset> Entries = new List<AlgorithmEntryAsset>();

        public int CatalogVersion => Meta?.catalog_version ?? 0;
    }
}
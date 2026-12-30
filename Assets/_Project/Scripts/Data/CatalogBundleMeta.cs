using System;

namespace RubiksCube.Data
{
    [Serializable]
    public sealed class CatalogBundleMeta
    {
        public int catalog_version;
        public int schema_version = 1;
    }
}
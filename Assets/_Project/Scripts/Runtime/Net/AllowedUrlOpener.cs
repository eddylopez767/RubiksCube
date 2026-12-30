using System;
using RubiksCube.Core.Net;
using UnityEngine;

namespace RubiksCube.Runtime.Net
{
    public sealed class AllowedUrlOpener : IAllowedUrlOpener
    {
        public bool TryOpenLearnMore(Uri uri)
        {
            if (!AllowedUrlPolicy.IsAllowed(uri))
            {
                Debug.LogWarning($"Blocked URL open (not allowlisted): {uri}");
                return false;
            }

            Application.OpenURL(uri.ToString());
            return true;
        }
    }
}
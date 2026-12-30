using System;

namespace RubiksCube.Core.Net
{
    /// <summary>
    /// Single source of truth for HTTPS learn-more / attribution URLs (R1, X3).
    /// </summary>
    public static class AllowedUrlPolicy
    {
        public static readonly string[] AllowedHostSuffixes =
        {
            "github.com",
            "raw.githubusercontent.com",
            "www.w3.org",
            "creativecommons.org",
            "opensource.org",
            "unity.com",
            "docs.unity3d.com"
        };

        public static readonly string PrivacyPolicyUrl = "https://www.w3.org/Consortium/Legal/ipr-notice";

        public static bool IsAllowed(Uri uri)
        {
            if (uri == null) return false;
            if (!uri.IsAbsoluteUri) return false;
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) return false;

            var host = uri.Host;
            foreach (var suffix in AllowedHostSuffixes)
            {
                if (host.Equals(suffix, StringComparison.OrdinalIgnoreCase)) return true;
                if (host.EndsWith("." + suffix, StringComparison.OrdinalIgnoreCase)) return true;
            }

            return false;
        }

        public static bool TryValidate(string url, out Uri uri, out string reason)
        {
            reason = null;
            uri = null;
            if (string.IsNullOrWhiteSpace(url))
            {
                reason = "URL is empty.";
                return false;
            }

            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri))
            {
                reason = "URL is not absolute.";
                return false;
            }

            if (!IsAllowed(uri))
            {
                reason = $"Host not allowlisted: {uri.Host}";
                return false;
            }

            return true;
        }
    }
}
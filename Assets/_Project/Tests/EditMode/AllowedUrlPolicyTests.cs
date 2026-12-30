using NUnit.Framework;
using RubiksCube.Core.Net;

namespace RubiksCube.Core.Tests
{
    public sealed class AllowedUrlPolicyTests
    {
        [TestCase("https://github.com/org/repo")]
        [TestCase("https://raw.githubusercontent.com/org/repo/main/README.md")]
        [TestCase("https://www.w3.org/Consortium/Legal/ipr-notice")]
        public void IsAllowed_AcceptsAllowlistedHttps(string url)
        {
            Assert.IsTrue(AllowedUrlPolicy.TryValidate(url, out _, out _));
        }

        [TestCase("http://github.com/org/repo")]
        [TestCase("https://evil.example/phish")]
        [TestCase("javascript:alert(1)")]
        public void IsAllowed_RejectsNonAllowlisted(string url)
        {
            Assert.IsFalse(AllowedUrlPolicy.TryValidate(url, out _, out var reason));
            Assert.IsNotNull(reason);
        }

        [Test]
        public void PrivacyPolicyUrl_IsAllowlisted()
        {
            Assert.IsTrue(AllowedUrlPolicy.TryValidate(AllowedUrlPolicy.PrivacyPolicyUrl, out _, out _));
        }
    }
}
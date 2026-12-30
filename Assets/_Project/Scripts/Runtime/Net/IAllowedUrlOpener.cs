using System;

namespace RubiksCube.Runtime.Net
{
    public interface IAllowedUrlOpener
    {
        bool TryOpenLearnMore(Uri uri);
    }
}
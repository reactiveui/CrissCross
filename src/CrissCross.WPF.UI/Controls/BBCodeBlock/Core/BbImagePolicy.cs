// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Decides where an image tag may load its picture from.</summary>
internal static class BbImagePolicy
{
    /// <summary>Classifies an image address.</summary>
    /// <param name="value">The address written in the tag.</param>
    /// <param name="allowRemote">Whether the app has turned on loading from the web.</param>
    /// <param name="uri">The parsed address when the image may be loaded.</param>
    /// <returns>How to load it. A relative or pack address is one of the app's own resources.</returns>
    internal static BbImageOrigin Classify(string value, bool allowRemote, out Uri? uri)
    {
        // A pack address parses only once WPF has registered its scheme, which nothing may have done yet.
        _ = System.IO.Packaging.PackUriHelper.UriSchemePack;
        if (!Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out uri))
        {
            return BbImageOrigin.Refused;
        }

        if (!uri.IsAbsoluteUri || uri.Scheme == "pack")
        {
            return BbImageOrigin.Resource;
        }

        if (allowRemote && uri.Scheme is "http" or "https")
        {
            return BbImageOrigin.Remote;
        }

        uri = null;
        return BbImageOrigin.Refused;
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Decides whether the picture of an image tag may be loaded.</summary>
internal static class BbImagePolicy
{
    /// <summary>Classifies the address of a picture.</summary>
    /// <param name="address">The absolute address, or null when the tag names none that can be used.</param>
    /// <param name="allowRemote">Whether pictures may be downloaded from the web.</param>
    /// <returns>Where the picture comes from, or <see cref="BbImageOrigin.Refused"/>.</returns>
    internal static BbImageOrigin Classify(Uri? address, bool allowRemote) => address?.Scheme switch
    {
        "ms-appx" => BbImageOrigin.Resource,
        "http" or "https" when allowRemote => BbImageOrigin.Remote,
        _ => BbImageOrigin.Refused,
    };
}

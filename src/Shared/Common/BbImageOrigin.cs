// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.BBCode;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Where an image tag loads its picture from.</summary>
internal enum BbImageOrigin
{
    /// <summary>The picture is not loaded.</summary>
    Refused = 0,

    /// <summary>One of the app's own resources.</summary>
    Resource = 1,

    /// <summary>A web address.</summary>
    Remote = 2,
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="FluentWindow"/> that change.</summary>
internal readonly record struct FluentWindowState
{
    /// <summary>Gets a value indicating whether the content is shown, so that the window can take its corners and material.</summary>
    internal bool IsLoaded { get; init; }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="ListView"/> that change.</summary>
internal readonly record struct ListViewState
{
    /// <summary>Gets the scroll viewer of the current template.</summary>
    internal ScrollViewer? ScrollViewer { get; init; }

    /// <summary>Gets the header row of the current template.</summary>
    internal GridViewHeaderRowPresenter? HeaderRow { get; init; }

    /// <summary>Gets the token of the callback that follows horizontal scrolling.</summary>
    internal long OffsetToken { get; init; }
}

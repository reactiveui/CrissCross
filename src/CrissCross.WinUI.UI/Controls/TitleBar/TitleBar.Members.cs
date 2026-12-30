// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
#else
using CrissCross.WinUI.UI.Designer;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class TitleBar
{
    /// <summary>The default and the change callback of <see cref="ShowMinimize"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata ShowMinimizeMetadata() =>
        ShowMaximizeMetadata();

    /// <summary>The default and the change callback of <see cref="ShowHelp"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata ShowHelpMetadata() =>
        IsMaximizedMetadata();

    /// <summary>The default and the change callback of <see cref="ShowClose"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata ShowCloseMetadata() =>
        ShowMinimizeMetadata();

    /// <summary>The default and the change callback of <see cref="Icon"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata IconMetadata() =>
        TitleContentMetadata();
}

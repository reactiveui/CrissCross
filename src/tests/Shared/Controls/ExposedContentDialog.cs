// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A content dialog that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedContentDialog: {Title}")]
public sealed class ExposedContentDialog : ContentDialog
{
    /// <summary>Initializes a new instance of the <see cref="ExposedContentDialog"/> class.</summary>
    public ExposedContentDialog()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ExposedContentDialog"/> class.</summary>
    /// <param name="presenter">The presenter that shows the dialog.</param>
    public ExposedContentDialog(ContentPresenter presenter)
        : base(presenter)
    {
    }

    /// <summary>Gets the completion of the current display.</summary>
    internal TaskCompletionSource<ContentDialogResult>? ExposedTcs => Tcs;

    /// <summary>Sets the completion source of the result.</summary>
    /// <param name="completion">The source.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedSetCompletion(TaskCompletionSource<ContentDialogResult> completion) => Tcs = completion;

    /// <summary>Measures the dialog.</summary>
    /// <param name="constraint">The available size.</param>
    /// <returns>The desired size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedMeasureOverride(Size constraint) => MeasureOverride(constraint);

    /// <summary>Handles a button.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnButtonClick(ContentDialogButton button) => OnButtonClick(button);

    /// <summary>Reports the dialog closed.</summary>
    /// <param name="result">The result.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnClosed(ContentDialogResult result) => OnClosed(result);

    /// <summary>Handles the dialog loading.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnLoaded() => OnLoaded();
}

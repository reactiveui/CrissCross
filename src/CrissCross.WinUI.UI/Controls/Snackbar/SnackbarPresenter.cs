// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>How WinUI hosts and shows the snackbars.</content>
/// <seealso cref="Microsoft.UI.Xaml.Controls.ContentControl" />
public partial class SnackbarPresenter : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Provides the duration of the snackbar hide transition.</summary>
    private const int HideTransitionDurationMilliseconds = 320;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter()
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        Unloaded += UnloadedEvents.Create<SnackbarPresenter>(static element => element.OnUnloaded());
    }

    /// <summary>Shows or hides a snackbar.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <param name="isShown">Whether it is on screen.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetShown(Snackbar snackbar, bool isShown) => snackbar.SetValue(Snackbar.IsShownProperty, BooleanBoxes.Of(isShown));
}

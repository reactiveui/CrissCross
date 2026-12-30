// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>How WPF hosts and shows the snackbars.</content>
/// <seealso cref="System.Windows.Controls.ContentPresenter" />
public partial class SnackbarPresenter : System.Windows.Controls.ContentPresenter
{
    /// <summary>Provides the duration of the snackbar hide transition.</summary>
    private const int HideTransitionDurationMilliseconds = SnackbarQueue.HideAnimationMilliseconds;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter() =>
        Unloaded += static (sender, _) => ((SnackbarPresenter)sender).OnUnloaded();

    /// <summary>Shows or hides a snackbar.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <param name="isShown">Whether it is on screen.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetShown(Snackbar snackbar, bool isShown) => snackbar.SetShownByPresenter(isShown);
}

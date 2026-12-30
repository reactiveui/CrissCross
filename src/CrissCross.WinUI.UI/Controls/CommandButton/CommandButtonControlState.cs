// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CommandButton"/> that change.</summary>
internal readonly record struct CommandButtonControlState
{
    /// <summary>Gets the presenter that shows the content of the current state.</summary>
    internal Microsoft.UI.Xaml.Controls.ContentPresenter? Presenter { get; init; }

    /// <summary>Gets the bar that shows the progress.</summary>
    internal Microsoft.UI.Xaml.Controls.ProgressBar? ProgressBar { get; init; }
}

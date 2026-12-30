// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A control that shows the state of the command it runs.</summary>
public interface ICommandStateControl
{
    /// <summary>Gets or sets the state the control shows.</summary>
    CommandButtonState State { get; set; }

    /// <summary>Gets or sets a value indicating whether the command is running.</summary>
    bool IsExecuting { get; set; }

    /// <summary>Gets or sets the progress from zero to one, or <see langword="null"/> for unknown progress.</summary>
    double? Progress { get; set; }

    /// <summary>Gets or sets the content shown while the command runs.</summary>
    object? ExecutingContent { get; set; }

    /// <summary>Gets or sets the content shown after the command failed.</summary>
    object? ErrorContent { get; set; }
}

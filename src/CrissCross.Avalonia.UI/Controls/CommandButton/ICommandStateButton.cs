// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A button that shows the state of the command it runs.</summary>
public interface ICommandStateButton
{
    /// <summary>Gets or sets the state of the command.</summary>
    CommandButtonState State { get; set; }

    /// <summary>Gets or sets a value indicating whether the command is running.</summary>
    bool IsExecuting { get; set; }

    /// <summary>Gets or sets the progress of the running command, or null when it is not known.</summary>
    double? Progress { get; set; }

    /// <summary>Gets or sets the content shown while the command runs.</summary>
    object? ExecutingContent { get; set; }

    /// <summary>Gets or sets the content shown when the command fails.</summary>
    object? ErrorContent { get; set; }
}

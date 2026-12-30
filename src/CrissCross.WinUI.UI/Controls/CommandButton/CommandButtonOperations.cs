// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The rules that the command buttons share.</summary>
internal static class CommandButtonOperations
{
    /// <summary>Selects the content of a state.</summary>
    /// <param name="state">The state.</param>
    /// <param name="content">The normal content.</param>
    /// <param name="executingContent">The content for a running command.</param>
    /// <param name="errorContent">The content for a failed command.</param>
    /// <returns>The content of the state, or the normal content when the state has none.</returns>
    internal static object? SelectContent(CommandButtonState state, object? content, object? executingContent, object? errorContent) =>
        state switch
        {
            CommandButtonState.Executing => executingContent ?? content,
            CommandButtonState.Failed => errorContent ?? content,
            _ => content,
        };

    /// <summary>Shows the content and the progress of a state in the template parts.</summary>
    /// <param name="parts">The parts of the template.</param>
    /// <param name="state">The state.</param>
    /// <param name="progress">The progress, or <see langword="null"/> when it is unknown.</param>
    /// <param name="content">The normal content.</param>
    /// <param name="executingContent">The content for a running command.</param>
    /// <param name="errorContent">The content for a failed command.</param>
    internal static void Show(
        in CommandButtonControlState parts,
        CommandButtonState state,
        double? progress,
        object? content,
        object? executingContent,
        object? errorContent)
    {
        parts.Presenter?.Content = SelectContent(state, content, executingContent, errorContent);
        if (parts.ProgressBar is not { } bar)
        {
            return;
        }

        var isExecuting = state == CommandButtonState.Executing;
        bar.Visibility = isExecuting ? Visibility.Visible : Visibility.Collapsed;
        bar.IsIndeterminate = isExecuting && progress is null;
        bar.Value = progress ?? 0D;
    }
}

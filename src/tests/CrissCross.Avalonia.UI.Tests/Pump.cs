// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Runs the dispatcher from inside a property until a task it started has finished.</summary>
internal static class Pump
{
    /// <summary>The longest wait.</summary>
    private static readonly TimeSpan Longest = TimeSpan.FromSeconds(10);

    /// <summary>Runs dispatcher jobs until the task finishes or the wait is over.</summary>
    /// <param name="task">The task.</param>
    /// <returns><see langword="true"/> when it finished.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Until(Task task) => SpinWait.SpinUntil(
        () =>
        {
            Dispatcher.UIThread.RunJobs();
            return task.IsCompleted;
        },
        Longest);

    /// <summary>Deletes a folder, and runs dispatcher jobs for as long as a reader still holds one of its files.</summary>
    /// <param name="folder">The folder.</param>
    /// <remarks>Windows keeps a file while it is open, and a read that a control started ends on the dispatcher.</remarks>
    internal static void DeleteFolder(string folder)
    {
        if (SpinWait.SpinUntil(
            () =>
            {
                Dispatcher.UIThread.RunJobs();
                return TryDeleteFolder(folder);
            },
            Longest))
        {
            return;
        }

        // The wait is over, so this reports which file is still held.
        Directory.Delete(folder, true);
    }

    /// <summary>Deletes a folder unless one of its files is still held.</summary>
    /// <param name="folder">The folder.</param>
    /// <returns><see langword="true"/> when the folder is gone.</returns>
    private static bool TryDeleteFolder(string folder)
    {
        try
        {
            Directory.Delete(folder, true);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}

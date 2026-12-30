// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Joins the many checks of one property into one answer.</summary>
internal static class Every
{
    /// <summary>Determines whether every check held.</summary>
    /// <param name="checks">The result of each check.</param>
    /// <returns><see langword="true"/> when none failed.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool One(params ReadOnlySpan<bool> checks) => !checks.Contains(false);

    /// <summary>Runs an action between two checks of one property.</summary>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> once it has run.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Ran(Action action)
    {
        action();
        return true;
    }
}

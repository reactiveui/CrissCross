// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Keeps one generated window alive at a time.</summary>
/// <remarks>
/// A property test builds hundreds of subjects, and a window holds native resources until it is closed. A window that
/// draws into its title bar keeps about 70 handles even after it is closed, so a test of one gives all its inputs the
/// same window. Call this on the WinUI thread only.
/// </remarks>
internal static class SubjectWindows
{
    /// <summary>The window of the previous input.</summary>
    private static Microsoft.UI.Xaml.Window? _previous;

    /// <summary>Closes a window as WinUI does. A message box refuses the close of its own type.</summary>
    /// <param name="window">The window.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Close(Microsoft.UI.Xaml.Window window) => window.Close();

    /// <summary>Closes the window of the previous input and takes on the next one.</summary>
    /// <typeparam name="T">The type of the window.</typeparam>
    /// <param name="next">The window of the next input.</param>
    /// <returns>The next window.</returns>
    internal static T Replace<T>(T next)
        where T : Microsoft.UI.Xaml.Window
    {
        _previous?.Close();
        _previous = next;
        return next;
    }
}

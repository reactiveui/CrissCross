// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Holds the windows that the running test made, so that <see cref="WinUiTestExecutor"/> closes those left open.</summary>
/// <remarks>The executor runs one test at a time and empties the list after each. WinUI has no list of its windows.</remarks>
internal static class OpenedWindows
{
    /// <summary>The windows of the running test that have not closed.</summary>
    private static readonly List<Window> Open = [];

    /// <summary>Records a window that the running test made.</summary>
    /// <typeparam name="T">The type of the window.</typeparam>
    /// <param name="window">The window.</param>
    /// <returns>The same window.</returns>
    internal static T Track<T>(T window)
        where T : Window
    {
        Open.Add(window);
        window.Closed += static (sender, _) => Open.Remove((Window)sender);

        // A destroyed window raises no Closed event, and closing it afterwards ends the process.
        window.AppWindow.Destroying += (_, _) => Open.Remove(window);
        return window;
    }

    /// <summary>Closes the popups and then the windows that the test left open, the newest first.</summary>
    internal static void CloseAll()
    {
        while (Open.Count > 0)
        {
            var window = Open[^1];
            Open.RemoveAt(Open.Count - 1);
            if (window.Content?.XamlRoot is { } root)
            {
                foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(root))
                {
                    popup.IsOpen = false;
                }
            }

            window.Close();
        }
    }
}

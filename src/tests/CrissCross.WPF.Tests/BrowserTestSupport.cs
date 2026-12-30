// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Helpers for tests that drive a browser control.</summary>
internal static class BrowserTestSupport
{
    /// <summary>The width of a window hosting a browser.</summary>
    private const int WindowWidth = 400;

    /// <summary>The height of a window hosting a browser.</summary>
    private const int WindowHeight = 300;

    /// <summary>The profile folder for this test run.</summary>
    private static readonly string UserDataFolder = Path.Combine(Path.GetTempPath(), "crisscross-wpf-tests", Guid.NewGuid().ToString("N"));

    /// <summary>Lets one test at a time create the shared page.</summary>
    private static readonly Lock _pageGate = new();

    /// <summary>Creates a browser environment with its own profile folder.</summary>
    /// <returns>The environment.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static CoreWebView2Environment CreateEnvironment() =>
        WpfTestPump.Run(static () => CoreWebView2Environment.CreateAsync(null, UserDataFolder));

    /// <summary>Gets the address of a page on a local site. The browser reports no address for a data page.</summary>
    /// <param name="core">The browser core that will load the page.</param>
    /// <param name="page">The number that tells addresses apart.</param>
    /// <returns>The address.</returns>
    internal static string PageAddress(CoreWebView2 core, int page)
    {
        const string Host = "crisscross.test";
        var folder = Path.Combine(UserDataFolder, "site");
        _ = Directory.CreateDirectory(folder);

        // The page shows its own query, so a script can tell which address is on screen.
        // It is written once, because a browser that is still loading it keeps the file open, and tests share the folder.
        var file = Path.Combine(folder, "page.html");
        lock (_pageGate)
        {
            if (!File.Exists(file))
            {
                File.WriteAllText(
                    file,
                    "<script>addEventListener('DOMContentLoaded', () => document.body.textContent = location.search)</script><body></body>");
            }
        }

        core.SetVirtualHostNameToFolderMapping(Host, folder, CoreWebView2HostResourceAccessKind.Allow);
        return $"https://{Host}/page.html?n={page}";
    }

    /// <summary>Shows a control in a window.</summary>
    /// <param name="content">The control.</param>
    /// <returns>The shown window.</returns>
    internal static Window Show(object content)
    {
        var window = new Window { Content = content, Width = WindowWidth, Height = WindowHeight };
        window.Show();
        WpfTestPump.Drain();
        return window;
    }

    /// <summary>Reports how a call ends.</summary>
    /// <param name="call">The call.</param>
    /// <returns>The type of the exception thrown, or null.</returns>
    internal static Type? Outcome(Action call)
    {
        try
        {
            call();
            return null;
        }
        catch (InvalidOperationException exception)
        {
            return exception.GetType();
        }
    }

    /// <summary>Reports how a task-returning call ends, when it ends at once.</summary>
    /// <param name="call">The call.</param>
    /// <returns>The type of the exception, null for success, or <see cref="Task"/> when still running.</returns>
    internal static Type? Outcome(Func<Task> call)
    {
        try
        {
            var task = call();
            return task.IsCompleted ? task.Exception?.InnerException?.GetType() : typeof(Task);
        }
        catch (InvalidOperationException exception)
        {
            return exception.GetType();
        }
    }

    /// <summary>Gives the browser's members that wrappers forward new values.</summary>
    /// <param name="browser">The browser.</param>
    /// <param name="opacity">The opacity.</param>
    internal static void Assign(WebView2 browser, double opacity)
    {
        // The browser declares these read only, so set them through the base element.
        browser.SetValue(UIElement.OpacityProperty, opacity);
        browser.SetValue(UIElement.OpacityMaskProperty, new SolidColorBrush(Colors.Black) { Opacity = opacity });
        browser.SetValue(UIElement.EffectProperty, new BlurEffect { Radius = opacity });
        browser.SetValue(FrameworkElement.ContextMenuProperty, new ContextMenu());
        browser.SetValue(FrameworkElement.FocusVisualStyleProperty, new Style());
        browser.SetValue(FrameworkElement.InputScopeProperty, new InputScope());
    }

    /// <summary>Runs an action that navigates and waits for the navigation to finish.</summary>
    /// <param name="browser">The browser.</param>
    /// <param name="action">The action.</param>
    internal static void Navigate(WebView2 browser, Action action)
    {
        var completed = false;
        EventHandler<CoreWebView2NavigationCompletedEventArgs> handler = (_, _) => completed = true;
        browser.NavigationCompleted += handler;
        action();
        WpfTestPump.Until(() => completed);
        browser.NavigationCompleted -= handler;
    }

    /// <summary>Builds a script that evaluates to a text.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The script.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Literal(string value) => $"\"{JsonEncodedText.Encode(value)}\"";

    /// <summary>Reads a text from a script result.</summary>
    /// <param name="json">The result.</param>
    /// <returns>The text.</returns>
    internal static string? Text(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetString();
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.Foundation;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Serves numbered pages to a browser from local files, so navigation needs no network.</summary>
internal static class BrowserPages
{
    /// <summary>The number of pages.</summary>
    internal const int Count = 4;

    /// <summary>The number of pages other than the current one.</summary>
    internal const int OtherPageCount = Count - 1;

    /// <summary>The times to ask for a browser process before a test fails.</summary>
    private const int StartAttempts = 3;

    /// <summary>The host name mapped to the page folder.</summary>
    private const string HostName = "pages.example";

    /// <summary>The folder holding the pages.</summary>
    private static readonly Lazy<string> Folder = new(CreateFolder);

    /// <summary>Gets the address of a page.</summary>
    /// <param name="page">The page number.</param>
    /// <returns>A new address instance.</returns>
    internal static Uri Address(int page) => new($"https://{HostName}/page{page}.html");

    /// <summary>Initializes the browser and maps the pages into it.</summary>
    /// <param name="browser">A loaded browser control.</param>
    /// <returns>The asynchronous initialization.</returns>
    internal static async Task Attach(NavigationWebView browser)
    {
        await Start(browser);
        browser.CoreWebView2!.SetVirtualHostNameToFolderMapping(HostName, Folder.Value, CoreWebView2HostResourceAccessKind.Allow);
    }

    /// <summary>Starts the native browser of a control.</summary>
    /// <param name="browser">A loaded browser control.</param>
    /// <returns>The asynchronous start.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task Start(NavigationWebView browser) => Start(browser, browser.EnsureCoreWebView2Async);

    /// <summary>Starts the native browser of a control with a given call.</summary>
    /// <param name="browser">A loaded browser control.</param>
    /// <param name="start">The call that starts the browser.</param>
    /// <returns>The asynchronous start.</returns>
    /// <exception cref="InvalidOperationException">No attempt gave a browser process.</exception>
    internal static async Task Start(NavigationWebView browser, Func<Task> start)
    {
        // WinUI completes the call when the browser process did not come up, and gives the reason only to this event.
        Exception? reason = null;
        TypedEventHandler<WebView2, CoreWebView2InitializedEventArgs> handler = (_, args) => reason = args.Exception;
        browser.WebBrowser.CoreWebView2Initialized += handler;
        try
        {
            var attempts = 0;
            do
            {
                await start().WaitAsync(NativeWait.Timeout);
                attempts++;
            }
            while (browser.CoreWebView2 is null && attempts < StartAttempts);
        }
        finally
        {
            browser.WebBrowser.CoreWebView2Initialized -= handler;
        }

        if (browser.CoreWebView2 is null)
        {
            throw new InvalidOperationException("The browser process did not start.", reason);
        }
    }

    /// <summary>Runs an action that navigates, and waits for the navigation to complete.</summary>
    /// <param name="browser">The browser control.</param>
    /// <param name="action">The action that starts the navigation.</param>
    /// <returns>The asynchronous navigation.</returns>
    internal static async Task Navigate(NavigationWebView browser, Action action)
    {
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        TypedEventHandler<WebView2, CoreWebView2NavigationCompletedEventArgs> handler = (_, _) => completed.TrySetResult();
        browser.WebBrowser.NavigationCompleted += handler;
        try
        {
            action();
            await completed.Task.WaitAsync(NativeWait.Timeout);
        }
        finally
        {
            browser.WebBrowser.NavigationCompleted -= handler;
        }
    }

    /// <summary>Writes the pages to a fresh temporary folder.</summary>
    /// <returns>The folder.</returns>
    private static string CreateFolder()
    {
        var folder = Directory.CreateTempSubdirectory("crisscross-pages-").FullName;
        for (var page = 0; page < Count; page++)
        {
            File.WriteAllText(Path.Combine(folder, $"page{page}.html"), $"<html><body>page{page}</body></html>");
        }

        return folder;
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows stale provider tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsStaleProviderPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 100;

    /// <summary>The identifier of the grid item pattern.</summary>
    internal const int GridItemPatternId = 10_007;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The number of changes a test can make.</summary>
    internal const int Changes = 6;

    /// <summary>A document with a table of two headers and a cell.</summary>
    internal const string Table = "<table><tr><th>a</th><th>b</th></tr><tr><td>c</td></tr></table>";

    /// <summary>A change made under a held provider.</summary>
    internal enum Change
    {
        /// <summary>The table leaves the document.</summary>
        RemoveTable = 0,

        /// <summary>The document is given a table again.</summary>
        NewTable = 1,

        /// <summary>The editor leaves the window.</summary>
        RemoveEditor = 2,

        /// <summary>The editor returns to the window.</summary>
        RestoreEditor = 3,

        /// <summary>The peers' children are read again.</summary>
        ReadChildren = 4,

        /// <summary>The window is laid out.</summary>
        Layout = 5,
    }

    /// <summary>Gets whether a call is refused.</summary>
    /// <param name="call">The call.</param>
    /// <returns><see langword="true"/> when it throws <see cref="InvalidOperationException"/>.</returns>
    internal static bool Refuses(Func<object> call)
    {
        try
        {
            _ = call();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Changes the document, the window or the peers under a held provider.</summary>
    /// <param name="change">Which change.</param>
    /// <param name="window">The window.</param>
    /// <param name="editor">The editor.</param>
    /// <param name="peer">The editor's peer.</param>
    /// <param name="table">The table's peer.</param>
    internal static void Apply(int change, Window window, RichTextBox editor, AutomationPeer peer, AutomationPeer table)
    {
        switch ((Change)change)
        {
            case Change.RemoveTable:
            {
                editor.Text = "<p>plain</p>";
                break;
            }

            case Change.NewTable:
            {
                editor.Text = Table;
                break;
            }

            case Change.RemoveEditor:
            {
                window.Content = null;
                break;
            }

            case Change.RestoreEditor:
            {
                window.Content = editor;
                break;
            }

            case Change.ReadChildren:
            {
                _ = peer.GetChildren().Count;
                _ = table.GetChildren().Count;
                break;
            }

            default:
            {
                window.UpdateLayout();
                break;
            }
        }
    }
}

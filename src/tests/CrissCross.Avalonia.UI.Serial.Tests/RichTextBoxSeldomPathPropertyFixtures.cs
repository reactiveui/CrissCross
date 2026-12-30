// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.TextInput;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box seldom path tests share.</summary>
internal static class RichTextBoxSeldomPathPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>The width and height of a window.</summary>
    internal const int Side = 400;

    /// <summary>The distance between clicks.</summary>
    internal const int Step = 20;

    /// <summary>What an exponent of one multiplies by.</summary>
    internal const int Tens = 10;

    /// <summary>The number of percent in a whole.</summary>
    internal const int Percent = 100;

    /// <summary>A nesting limit which plain words are within and the deep markup is over.</summary>
    internal const int Shallow = 4;

    /// <summary>A narrow window, in which words wrap.</summary>
    internal const int Narrow = 80;

    /// <summary>A document with a link, a list and a table.</summary>
    internal const string Mixed = "<p>a <a href='https://example.com/'>a long link which wraps over lines</a> b</p><ul><li>x</li></ul>"
        + "<table><tr><td><a href='https://example.com/'>cell</a></td></tr></table><img src='a.png' alt='picture'>"
        + "<template data-page-region='header'><p><a href='https://example.com/'>a header link which wraps over more lines than one, "
        + "because it goes on and on across the whole width of the paper sheet and then on to the next line, where it is still the same link "
        + "and then on to yet another line after that</a></p></template>"
        + "<template data-page-region='footer'><p></p></template>";

    /// <summary>Gets the channel value which is a percentage of the greatest.</summary>
    /// <param name="percentage">The percentage.</param>
    /// <returns>The channel value.</returns>
    internal static byte Share(int percentage) => (byte)Math.Round(percentage * (byte.MaxValue / (double)Percent));

    /// <summary>Finds a menu item by its header.</summary>
    /// <param name="items">The items to search.</param>
    /// <param name="header">The header.</param>
    /// <returns>The item, or <see langword="null"/>.</returns>
    internal static MenuItem? FindMenuItem(System.Collections.IEnumerable items, string header)
    {
        foreach (var item in items)
        {
            if (item is not MenuItem menuItem)
            {
                continue;
            }

            if (header.Equals(menuItem.Header))
            {
                return menuItem;
            }

            if (FindMenuItem(menuItem.ItemsSource ?? menuItem.Items, header) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Drags an item over an editor and drops it.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="item">The item.</param>
    internal static void Drop(RichTextBox editor, DataTransferItem item)
    {
        var transfer = new DataTransfer();
        transfer.Add(item);
        foreach (var routed in new[] { DragDrop.DragOverEvent, DragDrop.DropEvent })
        {
            editor.RaiseEvent(new DragEventArgs(routed, transfer, editor, new(1, 1), KeyModifiers.None) { RoutedEvent = routed });
        }

        Dispatcher.UIThread.RunJobs();
    }
}

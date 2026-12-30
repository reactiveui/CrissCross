// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Text;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Peer = CrissCross.Avalonia.UI.Tests.WindowsPatternForwardingFixtures.EveryPatternPeer;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows automation provider tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsAutomationProviderPropertyFixtures
{
    /// <summary>The most rows or columns of a table.</summary>
    internal const int LargestTable = 4;

    /// <summary>The number of samples of the slower properties.</summary>
    internal const int Samples = 30;

    /// <summary>The identifier of the invoke pattern.</summary>
    internal const int InvokePatternId = 10_000;

    /// <summary>The identifier of the selection pattern.</summary>
    internal const int SelectionPatternId = 10_001;

    /// <summary>The identifier of the value pattern.</summary>
    internal const int ValuePatternId = 10_002;

    /// <summary>The identifier of the range value pattern.</summary>
    internal const int RangeValuePatternId = 10_003;

    /// <summary>The identifier of the scroll pattern.</summary>
    internal const int ScrollPatternId = 10_004;

    /// <summary>The identifier of the expand and collapse pattern.</summary>
    internal const int ExpandCollapsePatternId = 10_005;

    /// <summary>The identifier of the grid pattern.</summary>
    internal const int GridPatternId = 10_006;

    /// <summary>The identifier of the grid item pattern.</summary>
    internal const int GridItemPatternId = 10_007;

    /// <summary>The identifier of the selection item pattern.</summary>
    internal const int SelectionItemPatternId = 10_010;

    /// <summary>The identifier of the table pattern.</summary>
    internal const int TablePatternId = 10_012;

    /// <summary>The identifier of the table item pattern.</summary>
    internal const int TableItemPatternId = 10_013;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The identifier of the toggle pattern.</summary>
    internal const int TogglePatternId = 10_015;

    /// <summary>The identifier of the scroll item pattern.</summary>
    internal const int ScrollItemPatternId = 10_017;

    /// <summary>The identifier of the control type property.</summary>
    internal const int ControlTypeProperty = 30_003;

    /// <summary>The numbers in a runtime identifier.</summary>
    internal const int RuntimeIdLength = 2;

    /// <summary>The provider option of a provider living in the application.</summary>
    internal const int ServerSideProvider = 2;

    /// <summary>The identifier of the window pattern.</summary>
    internal const int WindowPatternId = 10_009;

    /// <summary>The visual state of a minimized window.</summary>
    internal const int Minimized = 2;

    /// <summary>The interaction state of a window ready for input.</summary>
    internal const int ReadyForInput = 2;

    /// <summary>The interaction state of a window that cannot take input.</summary>
    internal const int BlockedByModal = 3;

    /// <summary>Halfway across.</summary>
    internal const double Middle = 0.5;

    /// <summary>Shows a window and compares what its pattern says with what it was set to.</summary>
    /// <param name="canResize">Whether it can be resized.</param>
    /// <param name="isTopmost">Whether it stays on top.</param>
    /// <param name="isEnabled">Whether it takes input.</param>
    /// <param name="canMinimize">Whether it can be minimized.</param>
    /// <param name="state">The visual state to set.</param>
    /// <returns><see langword="true"/> when each agrees.</returns>
    internal static bool DescribesWindow(bool canResize, bool isTopmost, bool isEnabled, bool canMinimize, int state)
    {
        var window = new Window { CanResize = canResize, Topmost = isTopmost, IsEnabled = isEnabled, CanMinimize = canMinimize };
        window.Show();
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;
        using var context = SilentAutomationCalls.Context(window);
        var provider = Pattern<IWindowsWindowProvider>(context.RootNode, WindowPatternId);
        provider.SetVisualState(state);
        var isDescribed = Every.One(
            provider.GetWindowVisualState() == state,
            provider.ReadCanMaximize() == window.CanMaximize,
            provider.ReadCanMinimize() == window.CanMinimize,
            provider.ReadIsModal() is false,
            provider.ReadIsTopmost() == isTopmost,
            provider.GetWindowInteractionState() == (isEnabled ? ReadyForInput : BlockedByModal),
            WaitsOnlyWithAGraphicalProcess(provider));
        var isAsked = Every.Ran(provider.Close);
        return isDescribed && isAsked && isClosed;
    }

    /// <summary>Waits for the process to be idle, which only a Windows process with a message loop can do.</summary>
    /// <param name="provider">The window pattern.</param>
    /// <returns><see langword="true"/> when it answered on Windows or refused elsewhere.</returns>
    internal static bool WaitsOnlyWithAGraphicalProcess(IWindowsWindowProvider provider)
    {
        try
        {
            var isIdle = provider.WaitForInputIdle(0);
            return isIdle || OperatingSystem.IsWindows();
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Gets a pattern of a node.</summary>
    /// <typeparam name="T">The provider type.</typeparam>
    /// <param name="node">The node.</param>
    /// <param name="pattern">The pattern identifier.</param>
    /// <returns>The provider.</returns>
    internal static T Pattern<T>(IWindowsRawElementProviderSimple node, int pattern)
        where T : class => (T)node.GetPatternProvider(pattern)!;

    /// <summary>Writes and reads the value patterns.</summary>
    /// <param name="node">The node.</param>
    /// <param name="peer">The peer.</param>
    /// <param name="text">The text to write.</param>
    /// <param name="number">The number to write.</param>
    /// <returns><see langword="true"/> when both sides agree.</returns>
    internal static bool ReadsValues(WindowsAutomationNode node, Peer peer, string text, double number)
    {
        var value = Pattern<IWindowsValueProvider>(node, ValuePatternId);
        var range = Pattern<IWindowsRangeValueProvider>(node, RangeValuePatternId);
        value.SetValue(text);
        range.SetValue(number);
        return value.ReadValue() == text
            && peer.ValueText == text
            && value.ReadIsReadOnly()
            && range.ReadIsReadOnly()
            && IsSame(range.ReadValue(), number)
            && IsSame(range.GetMinimum(), Peer.Low)
            && IsSame(range.GetMaximum(), Peer.High)
            && IsSame(range.GetSmallChange(), Peer.Small)
            && IsSame(range.GetLargeChange(), Peer.Large);
    }

    /// <summary>Scrolls and reads the scroll patterns.</summary>
    /// <param name="node">The node.</param>
    /// <param name="peer">The peer.</param>
    /// <param name="amount">How far to scroll.</param>
    /// <param name="across">The horizontal percentage.</param>
    /// <param name="down">The vertical percentage.</param>
    /// <returns><see langword="true"/> when both sides agree.</returns>
    internal static bool Scrolls(WindowsAutomationNode node, Peer peer, int amount, double across, double down)
    {
        var scroll = Pattern<IWindowsScrollProvider>(node, ScrollPatternId);
        scroll.Scroll(amount, 0);
        scroll.SetScrollPercent(across, down);
        var isShown = Every.Ran(Pattern<IWindowsScrollItemProvider>(node, ScrollItemPatternId).ScrollIntoView);
        return isShown
            && peer.Scrolled == Drawn.Of((ScrollAmount)amount, ScrollAmount.LargeDecrement)
            && IsSame(scroll.GetHorizontalScrollPercent(), across)
            && IsSame(scroll.GetVerticalScrollPercent(), down)
            && IsSame(scroll.GetHorizontalViewSize(), Peer.Low)
            && IsSame(scroll.GetVerticalViewSize(), Peer.High)
            && scroll.ReadHorizontallyScrollable()
            && scroll.ReadVerticallyScrollable() is false;
    }

    /// <summary>Determines whether two numbers are bit for bit the same.</summary>
    /// <param name="found">The number found.</param>
    /// <param name="expected">The number expected.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsSame(double found, double expected) => BitConverter.DoubleToInt64Bits(found) == BitConverter.DoubleToInt64Bits(expected);

    /// <summary>Invokes, expands, toggles and selects.</summary>
    /// <param name="node">The node.</param>
    /// <param name="peer">The peer.</param>
    /// <param name="expands">Whether to expand or collapse.</param>
    /// <returns><see langword="true"/> when the peer was asked and its state read.</returns>
    internal static bool Acts(WindowsAutomationNode node, Peer peer, bool expands)
    {
        var isInvoked = Every.Ran(Pattern<IWindowsInvokeProvider>(node, InvokePatternId).Invoke);
        var expand = Pattern<IWindowsExpandCollapseProvider>(node, ExpandCollapsePatternId);
        var isChanged = Every.Ran(expands ? expand.Expand : expand.Collapse);
        var toggle = Pattern<IWindowsToggleProvider>(node, TogglePatternId);
        toggle.Toggle();
        var item = Pattern<IWindowsSelectionItemProvider>(node, SelectionItemPatternId);
        item.Select();
        item.AddToSelection();
        item.RemoveFromSelection();
        var selection = Pattern<IWindowsSelectionProvider>(node, SelectionPatternId);
        var expected = $"Invoke,{(expands ? "Expand" : "Collapse")},Toggle,Select,AddToSelection,RemoveFromSelection";
        var selected = selection.GetSelection();
        return Every.One(
            isInvoked,
            isChanged,
            string.Join(',', peer.Calls) == expected,
            expand.GetExpandCollapseState() == (int)(expands ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed),
            toggle.GetToggleState() == (int)ToggleState.On,
            item.ReadIsSelected(),
            item.GetSelectionContainer() is null,
            selection.ReadCanSelectMultiple(),
            selection.ReadIsSelectionRequired(),
            selected.Length == 1 && ReferenceEquals(selected[0], node));
    }

    /// <summary>Writes a table with a header row and column, and checks what is read from it.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns><see langword="true"/> when it is read as written.</returns>
    internal static bool Reads(int rows, int columns)
    {
        var editor = new RichTextBox { Text = Html(rows, columns), IsDocumentEnabled = true };
        var window = new Window { Content = editor };
        window.Show();
        try
        {
            window.UpdateLayout();
            using var context = SilentAutomationCalls.Context(window);
            var root = context.Node(ControlAutomationPeer.CreatePeerForElement(editor));
            var table = (WindowsAutomationNode)root.Navigate(WindowsNavigateDirection.FirstChild)!;
            var provider = Pattern<IWindowsTextProvider>(root, TextPatternId);
            return IsWellLinked(context, table, [])
                && ReferenceEquals(root.Navigate(WindowsNavigateDirection.LastChild), table)
                && ReferenceEquals(table.Navigate(WindowsNavigateDirection.Parent), root)
                && HasCells(table, provider, rows, columns)
                && HasPlaces(context, window, table);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Writes a table whose cells name their place.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>The markup.</returns>
    internal static string Html(int rows, int columns)
    {
        var html = new StringBuilder("<table>");
        for (var row = 0; row < rows; row++)
        {
            _ = html.Append("<tr>");
            for (var column = 0; column < columns; column++)
            {
                var tag = row == 0 || column == 0 ? "th" : "td";
                _ = html.Append('<').Append(tag).Append('>').Append(Name(row, column)).Append("</").Append(tag).Append('>');
            }

            _ = html.Append("</tr>");
        }

        return html.Append("</table>").ToString();
    }

    /// <summary>Names a cell.</summary>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns>The text of the cell.</returns>
    internal static string Name(int row, int column) => $"r{row}c{column}";

    /// <summary>Walks a node's children and checks each points back to it and to its neighbours.</summary>
    /// <param name="context">The registration.</param>
    /// <param name="node">The node.</param>
    /// <param name="seen">The runtime identifiers met.</param>
    /// <returns><see langword="true"/> when every link holds.</returns>
    internal static bool IsWellLinked(WindowsAutomationContext context, WindowsAutomationNode node, HashSet<int> seen)
    {
        if (!IsRegistered(context, node, seen))
        {
            return false;
        }

        IWindowsRawElementProviderFragment? previous = null;
        var child = node.Navigate(WindowsNavigateDirection.FirstChild);
        while (child is WindowsAutomationNode found)
        {
            if (!ReferenceEquals(found.Navigate(WindowsNavigateDirection.Parent), node)
                || !ReferenceEquals(found.Navigate(WindowsNavigateDirection.PreviousSibling), previous)
                || !IsWellLinked(context, found, seen))
            {
                return false;
            }

            previous = found;
            child = found.Navigate(WindowsNavigateDirection.NextSibling);
        }

        return ReferenceEquals(node.Navigate(WindowsNavigateDirection.LastChild), previous);
    }

    /// <summary>Checks what a node says about its registration.</summary>
    /// <param name="context">The registration.</param>
    /// <param name="node">The node.</param>
    /// <param name="seen">The runtime identifiers met.</param>
    /// <returns><see langword="true"/> when it is as registered.</returns>
    internal static bool IsRegistered(WindowsAutomationContext context, WindowsAutomationNode node, HashSet<int> seen)
    {
        var id = node.GetRuntimeId();
        return Every.One(
            id.Length == RuntimeIdLength,
            seen.Add(id[^1]),
            node.GetProviderOptions() == ServerSideProvider,
            node.GetEmbeddedFragmentRoots().Length == 0,
            ReferenceEquals(node.GetFragmentRoot(), context.RootNode),
            node.GetHostRawElementProvider() is null);
    }

    /// <summary>Checks the grid and table patterns address each cell, and each cell its text.</summary>
    /// <param name="table">The table.</param>
    /// <param name="text">The document.</param>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    internal static bool HasCells(WindowsAutomationNode table, IWindowsTextProvider text, int rows, int columns)
    {
        var grid = Pattern<IWindowsGridProvider>(table, GridPatternId);
        var headings = Pattern<IWindowsTableProvider>(table, TablePatternId);
        var isSized = Every.One(
            grid.GetRowCount() == rows,
            grid.GetColumnCount() == columns,
            headings.GetRowOrColumnMajor() == 0,
            headings.GetRowHeaders().Length == rows,
            headings.GetColumnHeaders().Length == columns);
        for (var cell = 0; cell < rows * columns && isSized; cell++)
        {
            isSized = HasCell(table, text, cell / columns, cell % columns);
        }

        return isSized;
    }

    /// <summary>Checks one cell's place, headers and text.</summary>
    /// <param name="table">The table.</param>
    /// <param name="text">The document.</param>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns><see langword="true"/> when each is as written.</returns>
    internal static bool HasCell(WindowsAutomationNode table, IWindowsTextProvider text, int row, int column)
    {
        var grid = Pattern<IWindowsGridProvider>(table, GridPatternId);
        var cell = grid.GetItem(row, column);
        var place = Pattern<IWindowsGridItemProvider>(cell, GridItemPatternId);
        return Every.One(
            place.GetRow() == row,
            place.GetColumn() == column,
            place.GetRowSpan() == 1,
            place.GetColumnSpan() == 1,
            row == 0 || column == 0 || IsHeaded(grid, cell, row, column),
            ReferenceEquals(place.GetContainingGrid(), table),
            text.RangeFromChild(cell).GetText(-1).Trim() == Name(row, column));
    }

    /// <summary>Checks a cell is headed by the first cell of its row and of its column.</summary>
    /// <param name="grid">The table.</param>
    /// <param name="cell">The cell.</param>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsHeaded(IWindowsGridProvider grid, IWindowsRawElementProviderSimple cell, int row, int column)
    {
        var headers = Pattern<IWindowsTableItemProvider>(cell, TableItemPatternId);
        var beside = headers.GetRowHeaderItems();
        var above = headers.GetColumnHeaderItems();
        return Every.One(
            beside.Length == 1 && ReferenceEquals(beside[0], grid.GetItem(row, 0)),
            above.Length == 1 && ReferenceEquals(above[0], grid.GetItem(0, column)));
    }

    /// <summary>Checks a node on screen is found at its own middle, can take focus and reports its kind.</summary>
    /// <param name="context">The registration.</param>
    /// <param name="window">The window.</param>
    /// <param name="table">The table.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool HasPlaces(WindowsAutomationContext context, Window window, WindowsAutomationNode table)
    {
        var bounds = table.GetBoundingRectangle();
        var found = context.RootNode.ElementProviderFromPoint(bounds.Left + (bounds.Width * Middle), bounds.Top + (bounds.Height * Middle));
        table.Navigate(WindowsNavigateDirection.Parent)!.SetFocus();
        var focused = context.RootNode.GetFocus() as WindowsAutomationNode;
        return Every.One(
            bounds.Width > 0,
            bounds.Height > 0,
            bounds.Width <= window.Bounds.Width,
            found is not null,
            focused is not null,
            table.GetPropertyValue(ControlTypeProperty) is int);
    }
}

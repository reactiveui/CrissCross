// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Adapts public Avalonia patterns to native UI Automation.</summary>
internal static partial class WindowsPatternAdapters
{
    /// <summary>The native grid pattern identifier.</summary>
    private const int GridPatternId = 10_006;

    /// <summary>The native grid item pattern identifier.</summary>
    private const int GridItemPatternId = 10_007;

    /// <summary>The native table pattern identifier.</summary>
    private const int TablePatternId = 10_012;

    /// <summary>The native table item pattern identifier.</summary>
    private const int TableItemPatternId = 10_013;

    /// <summary>The native scroll item pattern identifier.</summary>
    private const int ScrollItemPatternId = 10_017;

    /// <summary>The native window pattern identifier.</summary>
    private const int WindowPatternId = 10_009;

    /// <summary>Gets the native patterns represented by rich document semantics.</summary>
    /// <param name="node">The node argument.</param>
    /// <param name="patternId">The patternId argument.</param>
    /// <returns>The native pattern result.</returns>
    private static object? GetDocumentProvider(WindowsAutomationNode node, int patternId)
    {
        if (patternId == WindowPatternId && node.Peer is global::Avalonia.Automation.Peers.ControlAutomationPeer { Owner: global::Avalonia.Controls.Window window })
        {
            return Adapt(node, patternId, window, static (n, w) => new WindowAdapter(n, w));
        }

        if (patternId == ScrollItemPatternId)
        {
            return Adapt(node, patternId, node, static (n, _) => new ScrollItemAdapter(n));
        }

        return node.Peer is RichTextSemanticAutomationPeer peer ? GetDocumentProvider(node, peer, patternId) : null;
    }

    /// <summary>Gets the table pattern of a document element.</summary>
    /// <param name="node">The associated node.</param>
    /// <param name="peer">The document element.</param>
    /// <param name="patternId">The pattern identifier.</param>
    /// <returns>The adapter, or <see langword="null"/> when the element has no such pattern.</returns>
    [SupportedOSPlatform("windows")]
    private static object? GetDocumentProvider(WindowsAutomationNode node, RichTextSemanticAutomationPeer peer, int patternId)
    {
        // A cell keeps its table's segment, so only a peer with no cell is the table itself.
        if (patternId is GridPatternId or TablePatternId)
        {
            // Grid and table are one object, so both are kept under the grid's number.
            return peer.CellModel is null && peer.TableModel is { } table
                ? Adapt(node, GridPatternId, table, static (n, _) => new TableAdapter(n))
                : null;
        }

        return patternId is GridItemPatternId or TableItemPatternId && peer.CellModel is { } cell
            ? Adapt(node, GridItemPatternId, cell, static (n, _) => new CellAdapter(n))
            : null;
    }

    /// <summary>Brings an Avalonia peer into view through its public contract.</summary>
    /// <param name="node">The associated node.</param>
    [SupportedOSPlatform("windows")]
    [GeneratedComClass]
    private sealed partial class ScrollItemAdapter(WindowsAutomationNode node) : IWindowsScrollItemProvider
    {
        /// <summary>The associated node.</summary>
        private readonly WindowsAutomationNode _node = node;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ScrollIntoView() => _node.Context.Invoke(_node.Peer.BringIntoView);
    }

    /// <summary>Exposes the logical rows, columns and headers of a rich table.</summary>
    /// <param name="node">The associated node.</param>
    [SupportedOSPlatform("windows")]
    [GeneratedComClass]
    private sealed partial class TableAdapter(WindowsAutomationNode node) : IWindowsGridProvider, IWindowsTableProvider
    {
        /// <summary>The associated table node.</summary>
        private readonly WindowsAutomationNode _node = node;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetRowCount() => _node.Context.Invoke(() => GetModel().RowCount);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetColumnCount() => _node.Context.Invoke(() => GetModel().ColumnCount);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetRowOrColumnMajor() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple GetItem(int row, int column) => _node.Context.Invoke(() => FindItem(row, column));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple[] GetRowHeaders() => _node.Context.Invoke(() => Headers(false));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple[] GetColumnHeaders() => _node.Context.Invoke(() => Headers(true));

        /// <summary>Gets the associated table model.</summary>
        /// <returns>The table model.</returns>
        /// <exception cref="InvalidOperationException">Thrown when <c>((RichTextSemanticAutomationPeer)_node.Peer).TableModel</c> is <see langword="null"/>.</exception>
        private RichTextTable GetModel() => ((RichTextSemanticAutomationPeer)_node.Peer).TableModel!;

        /// <summary>Gets the cell covering the specified logical grid coordinate.</summary>
        /// <param name="row">The logical row.</param>
        /// <param name="column">The logical column.</param>
        /// <returns>The cell node.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
        /// <exception cref="InvalidOperationException">The operation is not valid in the current state.</exception>
        private WindowsAutomationNode FindItem(int row, int column)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(row);
            ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(column);
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(row, GetModel().RowCount);
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(column, GetModel().ColumnCount);
            var children = _node.Peer.GetChildren();
            for (var index = 0; index < children.Count; index++)
            {
                var child = children[index];
                if (child is RichTextSemanticAutomationPeer { CellModel: { } cell }
                    && row >= cell.Row && row < cell.Row + cell.RowSpan
                    && column >= cell.Column && column < cell.Column + cell.ColumnSpan)
                {
                    return _node.Context.Node(child);
                }
            }

            throw new InvalidOperationException("The specified grid position has no cell.");
        }

        /// <summary>Gets explicitly marked header cells at the leading grid boundary.</summary>
        /// <param name="columns">Whether to get column headers.</param>
        /// <returns>The header nodes.</returns>
        private IWindowsRawElementProviderSimple[] Headers(bool columns)
        {
            var result = new List<IWindowsRawElementProviderSimple>();
            var children = _node.Peer.GetChildren();
            for (var index = 0; index < children.Count; index++)
            {
                var child = children[index];
                if (child is RichTextSemanticAutomationPeer { CellModel: { IsHeader: true } cell }
                    && (columns ? cell.Row == 0 : cell.Column == 0))
                {
                    result.Add(_node.Context.Node(child));
                }
            }

            return [.. result];
        }
    }

    /// <summary>Exposes a cell's logical position, spans and header relationships.</summary>
    /// <param name="node">The associated node.</param>
    [SupportedOSPlatform("windows")]
    [GeneratedComClass]
    private sealed partial class CellAdapter(WindowsAutomationNode node) : IWindowsGridItemProvider, IWindowsTableItemProvider
    {
        /// <summary>The associated cell node.</summary>
        private readonly WindowsAutomationNode _node = node;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetRow() => _node.Context.Invoke(() => GetModel().Row);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetColumn() => _node.Context.Invoke(() => GetModel().Column);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetRowSpan() => _node.Context.Invoke(() => GetModel().RowSpan);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetColumnSpan() => _node.Context.Invoke(() => GetModel().ColumnSpan);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple GetContainingGrid() => _node.Context.Invoke(() => _node.Context.Node(
            _node.Peer.GetParent() ?? throw new InvalidOperationException("The table cell has no parent.")));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple[] GetRowHeaderItems() => _node.Context.Invoke(() => Headers(false));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple[] GetColumnHeaderItems() => _node.Context.Invoke(() => Headers(true));

        /// <summary>Gets the associated cell model.</summary>
        /// <returns>The cell model.</returns>
        /// <exception cref="InvalidOperationException">Thrown when <c>((RichTextSemanticAutomationPeer)_node.Peer).CellModel</c> is <see langword="null"/>.</exception>
        private RichTextTableCell GetModel() => ((RichTextSemanticAutomationPeer)_node.Peer).CellModel!;

        /// <summary>Gets the headers whose spans overlap this cell's row or column.</summary>
        /// <param name="columns">Whether to get column headers.</param>
        /// <returns>The header nodes.</returns>
        /// <exception cref="InvalidOperationException">Thrown when <c>_node.Peer.GetParent()</c> is <see langword="null"/>.</exception>
        private IWindowsRawElementProviderSimple[] Headers(bool columns)
        {
            var result = new List<IWindowsRawElementProviderSimple>();

            // A screen reader can hold a cell after the editor has left its window, which takes the cell's parent away.
            var parent = _node.Peer.GetParent() ?? throw new InvalidOperationException("The table cell has no parent.");
            var children = parent.GetChildren();
            for (var index = 0; index < children.Count; index++)
            {
                var child = children[index];
                if (child is not RichTextSemanticAutomationPeer { CellModel: { IsHeader: true } header })
                {
                    continue;
                }

                var overlaps = columns
                    ? header.Row == 0 && header.Column < GetModel().Column + GetModel().ColumnSpan && GetModel().Column < header.Column + header.ColumnSpan
                    : header.Column == 0 && header.Row < GetModel().Row + GetModel().RowSpan && GetModel().Row < header.Row + header.RowSpan;
                if (overlaps)
                {
                    result.Add(_node.Context.Node(child));
                }
            }

            return [.. result];
        }
    }
}

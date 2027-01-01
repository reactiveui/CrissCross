// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Net;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Buffers native RTF table rows until their merge and nested row properties are known.</summary>
internal sealed class RtfTableReader
{
    /// <summary>The number of twips in one CSS pixel.</summary>
    private const double TwipsPerPixel = 15D;

    /// <summary>The CSS name of a cell's right border.</summary>
    private const string RightSide = "right";

    /// <summary>The CSS name of a cell's bottom border.</summary>
    private const string BottomSide = "bottom";

    /// <summary>The default border width in twips.</summary>
    private const int DefaultBorderWidth = 15;

    /// <summary>The place of a merge origin that does not exist.</summary>
    private const int None = -1;

    /// <summary>The active tables ordered by nesting depth.</summary>
    private readonly List<Table> _tables = [];

    /// <summary>The style of the cell being written.</summary>
    private readonly StringBuilder _style = new();

    /// <summary>The values that change while the object is in use.</summary>
    private RtfTableReaderState _state = new() { Depth = 1 };

    /// <summary>Gets whether a row is currently receiving content.</summary>
    internal bool InRow => _tables.Count >= _state.Depth && _tables[_state.Depth - 1].IsRowOpen;

    /// <summary>Gets whether any table is buffered.</summary>
    internal bool HasTable => _tables.Count > 0;

    /// <summary>Gets the color table used by cell shading and borders.</summary>
    internal List<string> Colors { get; } = [];

    /// <summary>Returns the output buffer for the current cell or document.</summary>
    /// <param name="document">The document output.</param>
    /// <returns>The appropriate output buffer.</returns>
    internal StringBuilder Output(StringBuilder document) => InRow ? OpenCell(_state.Depth - 1) : document;

    /// <summary>Begins a row definition, including Word's trailing nested table destination.</summary>
    internal void BeginDefinition()
    {
        var isOpenRow = InRow;
        var definition = isOpenRow ? _tables[_state.Depth - 1].Rows[^1] : Row.Create();
        definition.Cells.Clear();
        _state = _state with { Definition = definition, DefinesOpenRow = isOpenRow, CellDefinition = default, BorderSide = null };
    }

    /// <summary>Changes table nesting, completing nested tables before returning to their parent.</summary>
    /// <param name="depth">The requested nesting level.</param>
    /// <param name="maximumDepth">The deepest table nesting that is accepted.</param>
    /// <param name="document">The document output.</param>
    /// <exception cref="FormatException">The level is negative or over the limit.</exception>
    internal void SetDepth(int depth, int maximumDepth, StringBuilder document)
    {
        if (depth < 0 || depth > maximumDepth)
        {
            throw new FormatException("The RTF table nesting level is invalid.");
        }

        var target = Math.Max(1, depth);
        while (_tables.Count > target)
        {
            CloseLast(document);
        }

        _state = _state with { Depth = target };
        if (depth <= 1)
        {
            return;
        }

        EnsureRow();
    }

    /// <summary>Starts receiving cells at the current table depth.</summary>
    /// <exception cref="FormatException">Thrown when <c>_tables.Count + 1 &lt; _depth</c>.</exception>
    internal void EnsureRow()
    {
        if (_tables.Count + 1 < _state.Depth)
        {
            throw new FormatException("An RTF nested table has no parent cell.");
        }

        if (_tables.Count < _state.Depth)
        {
            _tables.Add(new([], false));
        }

        var table = _tables[_state.Depth - 1];
        if (table.IsRowOpen)
        {
            return;
        }

        // A definition that changed the open row of the parent is not the definition of a nested row.
        var row = _state is { Definition: { } definition, DefinesOpenRow: false } ? definition : InheritRow(table.Rows);
        _state = _state with { Definition = null, DefinesOpenRow = false };
        table.Rows.Add(row);
        _tables[_state.Depth - 1] = table with { IsRowOpen = true };
    }

    /// <summary>Ensures a content buffer exists for the active physical cell.</summary>
    internal void EnsureContent() => _ = OpenCell(_state.Depth - 1);

    /// <summary>Finishes the current physical cell.</summary>
    internal void EndCell()
    {
        EnsureRow();
        _ = OpenCell(_state.Depth - 1);
        var rows = _tables[_state.Depth - 1].Rows;
        rows[^1] = rows[^1] with { Index = rows[^1].Index + 1 };
    }

    /// <summary>Finishes a row after validating the cell definitions.</summary>
    /// <exception cref="FormatException">Thrown when <c>!InRow</c>.</exception>
    internal void EndRow()
    {
        if (!InRow)
        {
            throw new FormatException("An RTF row terminator has no row.");
        }

        var table = _tables[_state.Depth - 1];
        var row = table.Rows[^1];
        if (row.Cells.Count > 0 && row.Cells.Count != row.Contents.Count)
        {
            throw new FormatException("RTF cell contents do not match the row's cell definitions.");
        }

        _tables[_state.Depth - 1] = table with { IsRowOpen = false };
        _state = _state with { Definition = null, DefinesOpenRow = false };
    }

    /// <summary>Completes every buffered table.</summary>
    /// <param name="document">The document output.</param>
    internal void Close(StringBuilder document)
    {
        while (_tables.Count > 0)
        {
            CloseLast(document);
        }

        _state = _state with { Depth = 1 };
    }

    /// <summary>Reads row geometry and physical cell properties.</summary>
    /// <param name="word">The control name.</param>
    /// <param name="number">The optional control value.</param>
    /// <returns>Whether the control belongs to a table definition.</returns>
    internal bool ApplyProperty(string? word, int? number)
    {
        if (_state.Definition is null || word is null)
        {
            return false;
        }

        if (word == "cellx")
        {
            AddDefinition(number ?? 0);
            return true;
        }

        if (word == "trleft")
        {
            SetRowLeft(number ?? 0);
            return true;
        }

        return ApplyCellProperty(word, number) || ApplyBorderProperty(word, number);
    }

    /// <summary>Makes a row with the physical geometry of the row before it.</summary>
    /// <param name="rows">The preceding rows of the table.</param>
    /// <returns>The new row, which has none of the content.</returns>
    private static Row InheritRow(List<Row> rows)
    {
        var row = Row.Create();
        if (rows.Count == 0)
        {
            return row;
        }

        var previous = rows[^1];
        foreach (var definition in previous.Cells)
        {
            // Merging changes the borders of a cell, so each row has its own.
            row.Cells.Add(definition.Borders is { } borders ? definition with { Borders = new(borders, StringComparer.Ordinal) } : definition);
        }

        return row with { Left = previous.Left };
    }

    /// <summary>Resolves horizontal and vertical continuations without emitting duplicate cells.</summary>
    /// <param name="row">The physical row, whose cells take over its content.</param>
    /// <param name="previous">The previous row's active vertical origins.</param>
    /// <returns>The origins available to the next row.</returns>
    private static Dictionary<RtfCellBoundaries, CellPlace> MergeRow(in Row row, Dictionary<RtfCellBoundaries, CellPlace> previous)
    {
        var current = new Dictionary<RtfCellBoundaries, CellPlace>();
        var cells = row.Cells;
        var origin = None;
        for (var index = 0; index < row.Contents.Count; index++)
        {
            // A finished row has a definition for every cell, or none at all.
            if (index == cells.Count)
            {
                cells.Add(default);
            }

            cells[index] = cells[index] with { Content = row.Contents[index], PhysicalRight = cells[index].Right };
            origin = MergeHorizontal(cells, index, origin);
        }

        origin = None;
        for (var index = 0; index < cells.Count; index++)
        {
            if (!cells[index].HorizontalContinue)
            {
                origin = cells[index].HorizontalStart ? index : None;
            }

            MergeVertical(cells, index, origin, previous, current);
        }

        return current;
    }

    /// <summary>Combines a physical horizontal continuation with its origin.</summary>
    /// <param name="cells">The cells of the row.</param>
    /// <param name="index">The place of the physical cell.</param>
    /// <param name="origin">The place of the preceding merge origin, or <see cref="None"/>.</param>
    /// <returns>The place of the active horizontal origin, or <see cref="None"/>.</returns>
    /// <exception cref="FormatException">Thrown when <c>origin == None</c>.</exception>
    private static int MergeHorizontal(List<Cell> cells, int index, int origin)
    {
        var cell = cells[index];
        if (!cell.HorizontalContinue)
        {
            return cell.HorizontalStart ? index : None;
        }

        if (origin == None)
        {
            throw new FormatException("An RTF horizontal merge continuation has no origin.");
        }

        var first = cells[origin];
        _ = first.Content!.Append(cell.Content);
        first = first with { AddedColumns = first.AddedColumns + 1, Right = cell.Right, Width = first.Width + cell.Width };
        cells[origin] = TakeBorder(first, cell, RightSide);
        cells[index] = cell with { Hidden = true };
        return origin;
    }

    /// <summary>Extends a vertical origin using physical cell boundaries.</summary>
    /// <param name="cells">The cells of the row.</param>
    /// <param name="index">The place of the physical cell.</param>
    /// <param name="horizontal">The place of the active horizontal origin, or <see cref="None"/>.</param>
    /// <param name="previous">The previous row's origins.</param>
    /// <param name="current">The next row's origins.</param>
    /// <exception cref="FormatException">Thrown when <c>!previous.TryGetValue(key, out var origin)</c>.</exception>
    private static void MergeVertical(
        List<Cell> cells,
        int index,
        int horizontal,
        Dictionary<RtfCellBoundaries, CellPlace> previous,
        Dictionary<RtfCellBoundaries, CellPlace> current)
    {
        var cell = cells[index];
        var key = new RtfCellBoundaries(cell.Left, cell.PhysicalRight);
        if (cell.VerticalContinue)
        {
            if (!previous.TryGetValue(key, out var origin))
            {
                throw new FormatException("An RTF vertical merge continuation has no matching origin.");
            }

            var first = origin.Cells[origin.Index];
            if (!cell.HorizontalContinue)
            {
                _ = first.Content!.Append(cell.Content);
                first = first with { AddedRows = first.AddedRows + 1 };
            }

            origin.Cells[origin.Index] = TakeBorder(first, cell, BottomSide);
            cells[index] = cell with { Hidden = true };
            current[key] = origin;
        }
        else if (cell.VerticalStart)
        {
            current[key] = new(cells, horizontal == None ? index : horizontal);
        }
    }

    /// <summary>Gives a merge origin the outer border of a cell it covers, if that cell has one.</summary>
    /// <param name="origin">The origin.</param>
    /// <param name="covered">The covered cell.</param>
    /// <param name="side">The CSS border side.</param>
    /// <returns>The origin with the border.</returns>
    private static Cell TakeBorder(in Cell origin, in Cell covered, string side) =>
        covered.Borders is { } borders && borders.TryGetValue(side, out var border) ? origin.WithBorder(side, border) : origin;

    /// <summary>Normalizes the merged cells of a table.</summary>
    /// <param name="rows">The rows of the complete table.</param>
    private static void MergeRows(List<Row> rows)
    {
        var previous = new Dictionary<RtfCellBoundaries, CellPlace>();
        foreach (var row in rows)
        {
            previous = MergeRow(row, previous);
        }
    }

    /// <summary>Writes an HTML span only when more than one cell is covered.</summary>
    /// <param name="html">The markup buffer.</param>
    /// <param name="attribute">The span attribute.</param>
    /// <param name="count">The physical cell count.</param>
    private static void AppendSpan(StringBuilder html, string attribute, int count)
    {
        if (count <= 1)
        {
            return;
        }

        _ = html.Append(' ').Append(attribute).Append("=\"").Append(count.ToString(CultureInfo.InvariantCulture)).Append('"');
    }

    /// <summary>Returns or creates the content buffer of the cell that is open in a table.</summary>
    /// <param name="table">The place of the table, whose last row is open.</param>
    /// <returns>The buffer of the current physical cell.</returns>
    private StringBuilder OpenCell(int table)
    {
        var row = _tables[table].Rows[^1];
        if (row.Contents.Count == row.Index)
        {
            row.Contents.Add(new());
        }

        return row.Contents[row.Index];
    }

    /// <summary>Sets the left edge of the row definition, and of the open row when that is what it defines.</summary>
    /// <param name="left">The left row boundary.</param>
    private void SetRowLeft(int left)
    {
        var definition = _state.Definition!.Value with { Left = left };
        _state = _state with { Definition = definition };
        if (!_state.DefinesOpenRow)
        {
            return;
        }

        var rows = _tables[_state.Depth - 1].Rows;
        rows[^1] = rows[^1] with { Left = left };
    }

    /// <summary>Reads merge flags, widths, shading, and cell border selectors.</summary>
    /// <param name="word">The control name.</param>
    /// <param name="number">The optional control value.</param>
    /// <returns>Whether a cell property was recognized.</returns>
    private bool ApplyCellProperty(string word, int? number) =>
        ApplyMergeProperty(word) || ApplyCellDimensions(word, number) || ApplyCellDecoration(word, number);

    /// <summary>Reads the four native cell merge flags.</summary>
    /// <param name="word">The control name.</param>
    /// <returns>Whether a merge flag was recognized.</returns>
    private bool ApplyMergeProperty(string word)
    {
        var cell = _state.CellDefinition;
        switch (word)
        {
            case "clmgf":
                {
                    cell = cell with { HorizontalStart = true };
                    break;
                }

            case "clmrg":
                {
                    cell = cell with { HorizontalContinue = true };
                    break;
                }

            case "clvmgf":
                {
                    cell = cell with { VerticalStart = true };
                    break;
                }

            case "clvmrg":
                {
                    cell = cell with { VerticalContinue = true };
                    break;
                }

            default:
                {
                    return false;
                }
        }

        _state = _state with { CellDefinition = cell };
        return true;
    }

    /// <summary>Reads preferred cell widths and vertical alignment.</summary>
    /// <param name="word">The control name.</param>
    /// <param name="number">The optional control value.</param>
    /// <returns>Whether a geometry property was recognized.</returns>
    private bool ApplyCellDimensions(string word, int? number)
    {
        if (word is "clwWidth" or "clftsWidth")
        {
            SetCellWidth(word, number ?? 0);
            return true;
        }

        var alignment = word switch
        {
            "clvertalt" => "top",
            "clvertalc" => "middle",
            "clvertalb" => BottomSide,
            _ => string.Empty,
        };
        if (alignment.Length == 0)
        {
            return false;
        }

        _state = _state with { CellDefinition = _state.CellDefinition with { Alignment = alignment } };
        return true;
    }

    /// <summary>Updates a cell width value or unit selector.</summary>
    /// <param name="word">The width control name.</param>
    /// <param name="value">The width control value.</param>
    private void SetCellWidth(string word, int value)
    {
        var cell = _state.CellDefinition;
        _state = _state with { CellDefinition = word == "clwWidth" ? cell with { Width = value } : cell with { WidthType = value } };
    }

    /// <summary>Reads cell shading and border selectors.</summary>
    /// <param name="word">The control name.</param>
    /// <param name="number">The optional control value.</param>
    /// <returns>Whether a decoration property was recognized.</returns>
    private bool ApplyCellDecoration(string word, int? number)
    {
        if (word == "clcbpat")
        {
            _state = _state with { CellDefinition = _state.CellDefinition with { Background = number ?? 0 } };
            return true;
        }

        return word switch
        {
            "clbrdrt" => SelectBorder("top"),
            "clbrdrl" => SelectBorder("left"),
            "clbrdrb" => SelectBorder(BottomSide),
            "clbrdrr" => SelectBorder(RightSide),
            _ => false,
        };
    }

    /// <summary>Selects a side for subsequent border controls.</summary>
    /// <param name="side">The CSS border side.</param>
    /// <returns>A recognized control result.</returns>
    private bool SelectBorder(string side)
    {
        SetBorder(side, new("solid", DefaultBorderWidth, 0));
        return true;
    }

    /// <summary>Sets a border of the cell definition, and selects it for the controls that follow.</summary>
    /// <param name="side">The CSS border side.</param>
    /// <param name="border">The border.</param>
    private void SetBorder(string side, in Border border) =>
        _state = _state with { BorderSide = side, CellDefinition = _state.CellDefinition.WithBorder(side, border) };

    /// <summary>Reads the selected border's line style, width, and color.</summary>
    /// <param name="word">The control name.</param>
    /// <param name="number">The optional control value.</param>
    /// <returns>Whether a border control was recognized.</returns>
    private bool ApplyBorderProperty(string word, int? number)
    {
        if (_state.BorderSide is not { } side)
        {
            return false;
        }

        var border = _state.CellDefinition.Borders![side];
        if (word is "brdrw" or "brdrcf")
        {
            var value = number ?? 0;
            SetBorder(side, word == "brdrw" ? border with { Width = value } : border with { Color = value });
            return true;
        }

        var style = word switch
        {
            "brdrs" => "solid",
            "brdrdb" => "double",
            "brdrdash" => "dashed",
            "brdrdot" => "dotted",
            "brdrnil" or "brdrnone" => "none",
            _ => string.Empty,
        };
        if (style.Length == 0)
        {
            return false;
        }

        SetBorder(side, border with { Style = style });
        return true;
    }

    /// <summary>Adds a cell definition with an increasing right boundary.</summary>
    /// <param name="right">The right boundary in twips.</param>
    /// <exception cref="FormatException">Thrown when <c>right &lt;= left</c>.</exception>
    private void AddDefinition(int right)
    {
        var row = _state.Definition!.Value;
        var left = row.Cells.Count == 0 ? row.Left : row.Cells[^1].Right;
        if (right <= left)
        {
            throw new FormatException("RTF table cell boundaries must increase across a row.");
        }

        row.Cells.Add(_state.CellDefinition with { Left = left, Right = right });
        _state = _state with { CellDefinition = default, BorderSide = null };
    }

    /// <summary>Renders a complete table and attaches it to its parent cell or document.</summary>
    /// <param name="document">The document output.</param>
    /// <exception cref="FormatException">Thrown when <c>table.IsRowOpen</c>.</exception>
    private void CloseLast(StringBuilder document)
    {
        var table = _tables[^1];
        if (table.IsRowOpen)
        {
            throw new FormatException("An RTF table row is not terminated.");
        }

        MergeRows(table.Rows);
        _tables.RemoveAt(_tables.Count - 1);
        if (_tables.Count == 0)
        {
            AppendTable(document, table.Rows);
            return;
        }

        if (!_tables[^1].IsRowOpen)
        {
            throw new FormatException("A nested RTF table has no parent row.");
        }

        AppendTable(OpenCell(_tables.Count - 1), table.Rows);
    }

    /// <summary>Writes the HTML table straight to where it belongs.</summary>
    /// <param name="html">The markup of the document or of the parent cell.</param>
    /// <param name="rows">The rows of the table, with their merged cells normalized.</param>
    private void AppendTable(StringBuilder html, List<Row> rows)
    {
        _ = html.Append("<table style=\"border-collapse:collapse\">");
        foreach (var row in rows)
        {
            AppendRow(html, row.Cells);
        }

        _ = html.Append("</table>");
    }

    /// <summary>Writes the visible cells of one row.</summary>
    /// <param name="html">The markup buffer.</param>
    /// <param name="cells">The normalized cells of the row.</param>
    private void AppendRow(StringBuilder html, List<Cell> cells)
    {
        _ = html.Append("<tr>");
        foreach (var cell in cells)
        {
            if (!cell.Hidden)
            {
                AppendCell(html, cell);
            }
        }

        _ = html.Append("</tr>");
    }

    /// <summary>Writes one merged cell with its dimensions and decoration.</summary>
    /// <param name="html">The markup buffer.</param>
    /// <param name="cell">The normalized cell.</param>
    private void AppendCell(StringBuilder html, in Cell cell)
    {
        _ = html.Append("<td");
        AppendSpan(html, "colspan", cell.AddedColumns + 1);
        AppendSpan(html, "rowspan", cell.AddedRows + 1);
        var style = GetStyle(cell);
        if (style.Length > 0)
        {
            _ = html.Append(" style=\"");
            HtmlTextEncoder.Append(html, style);
            _ = html.Append('"');
        }

        _ = html.Append('>').Append(cell.Content).Append("</td>");
    }

    /// <summary>Produces CSS widths, alignment, shading, and per-side borders.</summary>
    /// <param name="cell">The cell definition.</param>
    /// <returns>The inline cell style, in a buffer that the next cell uses again.</returns>
    private StringBuilder GetStyle(in Cell cell)
    {
        const int TwipsWidthType = 3;
        var style = _style.Clear();
        var width = cell.WidthType == TwipsWidthType && cell.Width > 0 ? cell.Width : cell.Right - cell.Left;
        if (width > 0)
        {
            _ = style.Append(CultureInfo.InvariantCulture, $"width:{width / TwipsPerPixel}px;");
        }

        if (cell.Alignment is not null)
        {
            _ = style.Append("vertical-align:").Append(cell.Alignment).Append(';');
        }

        AppendColor(style, "background-color", cell.Background);
        if (cell.Borders is { } borders)
        {
            foreach (var border in borders)
            {
                AppendBorder(style, border.Key, border.Value);
            }
        }

        return style;
    }

    /// <summary>Writes one explicit cell border.</summary>
    /// <param name="style">The CSS buffer.</param>
    /// <param name="side">The cell side.</param>
    /// <param name="border">The border properties.</param>
    private void AppendBorder(StringBuilder style, string side, in Border border)
    {
        _ = style.Append(CultureInfo.InvariantCulture, $"border-{side}:{Math.Max(0, border.Width) / TwipsPerPixel}px {border.Style} ");
        _ = style.Append(border.Color > 0 && border.Color < Colors.Count ? Colors[border.Color] : "currentColor").Append(';');
    }

    /// <summary>Writes an explicit color-table entry.</summary>
    /// <param name="style">The CSS buffer.</param>
    /// <param name="property">The CSS property.</param>
    /// <param name="index">The color-table index.</param>
    private void AppendColor(StringBuilder style, string property, int index)
    {
        if (index <= 0 || index >= Colors.Count || Colors[index].Length == 0)
        {
            return;
        }

        _ = style.Append(property).Append(':').Append(Colors[index]).Append(';');
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RtfTableReaderState
    {
        /// <summary>Gets the row definition receiving property controls, which comes before the contents of its row.</summary>
        public Row? Definition { get; init; }

        /// <summary>Gets a value indicating whether the definition is that of the open row, whose lists it shares.</summary>
        public bool DefinesOpenRow { get; init; }

        /// <summary>Gets the cell definition receiving property controls.</summary>
        public Cell CellDefinition { get; init; }

        /// <summary>Gets the side of the border receiving property controls, or <see langword="null"/> when none is selected.</summary>
        public string? BorderSide { get; init; }

        /// <summary>Gets the current paragraph's table depth.</summary>
        public int Depth { get; init; }
    }

    /// <summary>The rows of one nested table.</summary>
    /// <param name="Rows">The buffered rows.</param>
    /// <param name="IsRowOpen">Whether the last row is receiving content.</param>
    private readonly record struct Table(List<Row> Rows, bool IsRowOpen);

    /// <summary>A row's physical definitions and contents.</summary>
    /// <param name="Cells">The physical cell definitions.</param>
    /// <param name="Contents">The markup of each physical cell.</param>
    /// <param name="Index">The current cell index.</param>
    /// <param name="Left">The left row boundary.</param>
    private readonly record struct Row(List<Cell> Cells, List<StringBuilder> Contents, int Index, int Left)
    {
        /// <summary>Creates a row without cells.</summary>
        /// <returns>The row.</returns>
        internal static Row Create() => new([], [], 0, 0);
    }

    /// <summary>The place of a cell that later rows can extend.</summary>
    /// <param name="Cells">The cells of its row.</param>
    /// <param name="Index">Its place in the row.</param>
    private readonly record struct CellPlace(List<Cell> Cells, int Index);

    /// <summary>One physical cell's content and properties.</summary>
    private readonly record struct Cell
    {
        /// <summary>Gets the cell content markup, which a definition has only after its row is complete.</summary>
        public StringBuilder? Content { get; init; }

        /// <summary>Gets the per-side borders, or <see langword="null"/> when no side has one.</summary>
        public Dictionary<string, Border>? Borders { get; init; }

        /// <summary>Gets the vertical alignment, or <see langword="null"/> when none is set.</summary>
        public string? Alignment { get; init; }

        /// <summary>Gets the left boundary.</summary>
        public int Left { get; init; }

        /// <summary>Gets the right boundary.</summary>
        public int Right { get; init; }

        /// <summary>Gets the original physical right boundary before horizontal merging.</summary>
        public int PhysicalRight { get; init; }

        /// <summary>Gets the requested width.</summary>
        public int Width { get; init; }

        /// <summary>Gets the width unit selector.</summary>
        public int WidthType { get; init; }

        /// <summary>Gets the shading color index.</summary>
        public int Background { get; init; }

        /// <summary>Gets the number of columns this covers beyond its own.</summary>
        public int AddedColumns { get; init; }

        /// <summary>Gets the number of rows this covers beyond its own.</summary>
        public int AddedRows { get; init; }

        /// <summary>Gets a value indicating whether this starts a horizontal merge.</summary>
        public bool HorizontalStart { get; init; }

        /// <summary>Gets a value indicating whether this continues a horizontal merge.</summary>
        public bool HorizontalContinue { get; init; }

        /// <summary>Gets a value indicating whether this starts a vertical merge.</summary>
        public bool VerticalStart { get; init; }

        /// <summary>Gets a value indicating whether this continues a vertical merge.</summary>
        public bool VerticalContinue { get; init; }

        /// <summary>Gets a value indicating whether this physical cell is represented by an origin.</summary>
        public bool Hidden { get; init; }

        /// <summary>Sets the border of one side.</summary>
        /// <param name="side">The CSS border side.</param>
        /// <param name="border">The border.</param>
        /// <returns>The cell with the border. It shares the borders of this cell, if there were any.</returns>
        internal Cell WithBorder(string side, in Border border)
        {
            var borders = Borders ?? [with(StringComparer.Ordinal)];
            borders[side] = border;
            return this with { Borders = borders };
        }
    }

    /// <summary>One cell border.</summary>
    /// <param name="Style">The CSS line style.</param>
    /// <param name="Width">The width in twips.</param>
    /// <param name="Color">The color-table index.</param>
    private readonly record struct Border(string Style, int Width, int Color);
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules inside tables. Each returns <see langword="false"/> to have the token handled again.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>Determines whether the end tag of an element is dropped inside a table.</summary>
    /// <param name="tag">The element.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsIgnoredInTable(HtmlTag tag) => tag is HtmlTag.Body or HtmlTag.Html || HtmlElementGroups.IsTablePart(tag);

    /// <summary>Closes elements until the current one can hold a part of a table.</summary>
    /// <param name="first">An element to stop at.</param>
    /// <param name="second">Another element to stop at.</param>
    /// <param name="third">A third element to stop at.</param>
    private void ClearStackTo(HtmlTag first, HtmlTag second, HtmlTag third)
    {
        while (_open.Count > 1
            && !(CurrentNode.Namespace == HtmlNamespaceKind.Html
                && (CurrentNode.Tag is HtmlTag.Template or HtmlTag.Html || CurrentNode.Tag == first || CurrentNode.Tag == second || CurrentNode.Tag == third)))
        {
            Pop();
        }
    }

    /// <summary>Clears back to a table.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ClearToTable() => ClearStackTo(HtmlTag.Table, HtmlTag.Table, HtmlTag.Table);

    /// <summary>Clears back to a table body.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ClearToTableBody() => ClearStackTo(HtmlTag.Tbody, HtmlTag.Tfoot, HtmlTag.Thead);

    /// <summary>Clears back to a row.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ClearToRow() => ClearStackTo(HtmlTag.Tr, HtmlTag.Tr, HtmlTag.Tr);

    /// <summary>Handles a token in a table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InTable(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag => TableStartTag(token),
        HtmlTokenKind.EndTag => TableEndTag(token),
        HtmlTokenKind.EndOfFile => InBody(token),
        _ => true,
    };

    /// <summary>Handles a token by the rules of the body, moving what it adds in front of the table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool FosterInBody(HtmlToken token)
    {
        _state = _state with { FosterParenting = true };
        var done = InBody(token);
        _state = _state with { FosterParenting = false };
        return done;
    }

    /// <summary>Handles a start tag in a table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool TableStartTag(HtmlToken token)
    {
        if (HtmlElementGroups.IsTablePart(token.Tag))
        {
            return StartTablePart(token);
        }

        switch (token.Tag)
        {
            case HtmlTag.Table:
                return !CloseTable();
            case HtmlTag.Style or HtmlTag.Script or HtmlTag.Template:
                return InHead(token);
            case HtmlTag.Input when string.Equals(token.GetAttribute("type"), "hidden", StringComparison.OrdinalIgnoreCase):
            {
                InsertVoid(token);
                return true;
            }

            case HtmlTag.Form:
            {
                StartFormInTable(token);
                return true;
            }

            default:
                return FosterInBody(token);
        }
    }

    /// <summary>Handles the start of a form in a table, which holds nothing.</summary>
    /// <param name="token">The token.</param>
    private void StartFormInTable(HtmlToken token)
    {
        if (_nodes.Form is not null || HasOpenTemplate())
        {
            return;
        }

        var nextForm = InsertElement(token);
        _nodes = _nodes with { Form = nextForm };
        Pop();
    }

    /// <summary>Handles the start of a part of a table, directly in the table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool StartTablePart(HtmlToken token)
    {
        ClearToTable();
        switch (token.Tag)
        {
            case HtmlTag.Caption:
            {
                _formatting.Add(null);
                _ = InsertElement(token);
                _state = _state with { Mode = HtmlInsertionMode.InCaption };
                return true;
            }

            case HtmlTag.Colgroup:
            {
                _ = InsertElement(token);
                _state = _state with { Mode = HtmlInsertionMode.InColumnGroup };
                return true;
            }

            case HtmlTag.Col:
            {
                _ = InsertElement(HtmlName.Get("colgroup"), null, -1);
                _state = _state with { Mode = HtmlInsertionMode.InColumnGroup };
                return false;
            }

            default:
            {
                var isSection = HtmlElementGroups.IsTableSection(token.Tag);
                _ = isSection ? InsertElement(token) : InsertElement(HtmlName.Get("tbody"), null, -1);
                _state = _state with { Mode = HtmlInsertionMode.InTableBody };
                return isSection;
            }
        }
    }

    /// <summary>Closes the current table.</summary>
    /// <returns><see langword="true"/> when one was in scope.</returns>
    private bool CloseTable()
    {
        if (!InScope(HtmlTag.Table, Scope.Table))
        {
            return false;
        }

        PopUntil(HtmlTag.Table);
        ResetInsertionMode();
        return true;
    }

    /// <summary>Handles an end tag in a table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool TableEndTag(HtmlToken token)
    {
        switch (token.Tag)
        {
            case HtmlTag.Table:
            {
                _ = CloseTable();
                return true;
            }

            case HtmlTag.Template:
                return InHead(token);
            case HtmlTag.Body or HtmlTag.Html:
                return true;
            default:
                return HtmlElementGroups.IsTablePart(token.Tag) || FosterInBody(token);
        }
    }

    /// <summary>Handles a token in a caption.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InCaption(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.EndTag)
        {
            return CaptionEndTag(token);
        }

        return token.Kind == HtmlTokenKind.StartTag && HtmlElementGroups.IsTablePart(token.Tag) ? !CloseCaption() : InBody(token);
    }

    /// <summary>Handles an end tag in a caption.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool CaptionEndTag(HtmlToken token) => token.Tag switch
    {
        HtmlTag.Caption => EndCaption(),
        HtmlTag.Table => !CloseCaption(),
        _ => IsIgnoredInTable(token.Tag) || InBody(token),
    };

    /// <summary>Handles the end tag of the caption.</summary>
    /// <returns><see langword="true"/>, because the tag is used up.</returns>
    private bool EndCaption()
    {
        _ = CloseCaption();
        return true;
    }

    /// <summary>Closes the caption.</summary>
    /// <returns><see langword="true"/> when one was in scope.</returns>
    private bool CloseCaption()
    {
        if (!InScope(HtmlTag.Caption, Scope.Table))
        {
            return false;
        }

        GenerateImpliedEndTags();
        PopUntil(HtmlTag.Caption);
        ClearFormattingToMarker();
        _state = _state with { Mode = HtmlInsertionMode.InTable };
        return true;
    }

    /// <summary>Handles a token in a column group.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InColumnGroup(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType)
        {
            return true;
        }

        var isStart = token.Kind == HtmlTokenKind.StartTag;
        if (token.Kind == HtmlTokenKind.EndOfFile || (isStart && token.Tag == HtmlTag.Html))
        {
            return InBody(token);
        }

        if (token.Tag == HtmlTag.Template)
        {
            return InHead(token);
        }

        if (token.Tag == HtmlTag.Col)
        {
            if (isStart)
            {
                InsertVoid(token);
            }

            return true;
        }

        if (!HtmlElementGroups.Is(CurrentNode, HtmlTag.Colgroup))
        {
            return true;
        }

        Pop();
        _state = _state with { Mode = HtmlInsertionMode.InTable };
        return !isStart && token.Tag == HtmlTag.Colgroup;
    }

    /// <summary>Handles a token in a table body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InTableBody(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag => TableBodyStartTag(token),
        HtmlTokenKind.EndTag => TableBodyEndTag(token),
        _ => InTable(token),
    };

    /// <summary>Handles a start tag in a table body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool TableBodyStartTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (tag is HtmlTag.Tr or HtmlTag.Td or HtmlTag.Th)
        {
            ClearToTableBody();
            _ = tag == HtmlTag.Tr ? InsertElement(token) : InsertElement(HtmlName.Get("tr"), null, -1);
            _state = _state with { Mode = HtmlInsertionMode.InRow };
            return tag == HtmlTag.Tr;
        }

        // Any other part of a table ends this body.
        return HtmlElementGroups.IsTablePart(tag) ? !CloseTableBody() : InTable(token);
    }

    /// <summary>Handles an end tag in a table body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool TableBodyEndTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (HtmlElementGroups.IsTableSection(tag))
        {
            if (InScope(tag, Scope.Table))
            {
                _ = CloseTableBody();
            }

            return true;
        }

        return tag == HtmlTag.Table ? !CloseTableBody() : IgnoresOrInTable(token);
    }

    /// <summary>Drops the end tag of the body or of a part of a table, and reads any other as in a table.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool IgnoresOrInTable(HtmlToken token) => IsIgnoredInTable(token.Tag) || InTable(token);

    /// <summary>Closes the current table body.</summary>
    /// <returns><see langword="true"/> when one was in scope.</returns>
    private bool CloseTableBody()
    {
        if (!InScope(HtmlTag.Tbody, Scope.Table) && !InScope(HtmlTag.Thead, Scope.Table) && !InScope(HtmlTag.Tfoot, Scope.Table))
        {
            return false;
        }

        ClearToTableBody();
        Pop();
        _state = _state with { Mode = HtmlInsertionMode.InTable };
        return true;
    }

    /// <summary>Handles a token in a row.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InRow(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag => RowStartTag(token),
        HtmlTokenKind.EndTag => RowEndTag(token),
        _ => InTable(token),
    };

    /// <summary>Handles a start tag in a row.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool RowStartTag(HtmlToken token)
    {
        if (token.Tag is HtmlTag.Th or HtmlTag.Td)
        {
            ClearToRow();
            _ = InsertElement(token);
            _state = _state with { Mode = HtmlInsertionMode.InCell };
            _formatting.Add(null);
            return true;
        }

        return HtmlElementGroups.IsTablePart(token.Tag) ? !CloseRow() : InTable(token);
    }

    /// <summary>Handles an end tag in a row.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool RowEndTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (tag == HtmlTag.Tr)
        {
            _ = CloseRow();
            return true;
        }

        if (tag == HtmlTag.Table)
        {
            return !CloseRow();
        }

        return HtmlElementGroups.IsTableSection(tag) ? !InScope(tag, Scope.Table) || !CloseRow() : IgnoresOrInTable(token);
    }

    /// <summary>Closes the current row.</summary>
    /// <returns><see langword="true"/> when one was in scope.</returns>
    private bool CloseRow()
    {
        if (!InScope(HtmlTag.Tr, Scope.Table))
        {
            return false;
        }

        ClearToRow();
        Pop();
        _state = _state with { Mode = HtmlInsertionMode.InTableBody };
        return true;
    }

    /// <summary>Handles a token in a cell.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InCell(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag when HtmlElementGroups.IsTablePart(token.Tag) => !CloseOpenCell(),
        HtmlTokenKind.EndTag => CellEndTag(token),
        _ => InBody(token),
    };

    /// <summary>Closes whichever cell is open.</summary>
    /// <returns><see langword="true"/> when one was in scope.</returns>
    private bool CloseOpenCell()
    {
        var isData = InScope(HtmlTag.Td, Scope.Table);
        if (!isData && !InScope(HtmlTag.Th, Scope.Table))
        {
            return false;
        }

        CloseCell(isData ? HtmlTag.Td : HtmlTag.Th);
        return true;
    }

    /// <summary>Handles an end tag in a cell.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool CellEndTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (tag is HtmlTag.Td or HtmlTag.Th)
        {
            if (InScope(tag, Scope.Table))
            {
                CloseCell(tag);
            }

            return true;
        }

        return tag is HtmlTag.Table or HtmlTag.Tr || HtmlElementGroups.IsTableSection(tag)
            ? !InScope(tag, Scope.Table) || !CloseOpenCell()
            : IsIgnoredInTable(tag) || InBody(token);
    }

    /// <summary>Closes the cell.</summary>
    /// <param name="tag">Which kind of cell is open.</param>
    private void CloseCell(HtmlTag tag)
    {
        GenerateImpliedEndTags();
        PopUntil(tag);
        ClearFormattingToMarker();
        _state = _state with { Mode = HtmlInsertionMode.InRow };
    }
}

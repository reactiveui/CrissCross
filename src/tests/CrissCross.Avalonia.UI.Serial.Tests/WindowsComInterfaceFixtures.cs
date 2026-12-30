// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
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
using Button = Avalonia.Controls.Button;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows com interface tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsComInterfaceFixtures
{
    /// <summary>The Invoke pattern.</summary>
    internal const int InvokePatternId = 10_000;

    /// <summary>The Toggle pattern.</summary>
    internal const int TogglePatternId = 10_015;

    /// <summary>The Text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The control type property.</summary>
    internal const int ControlTypeProperty = 30_003;

    /// <summary>The name property.</summary>
    internal const int NameProperty = 30_005;

    /// <summary>The enabled property.</summary>
    internal const int EnabledProperty = 30_010;

    /// <summary>The number of times a value is asked for when looking for a leak.</summary>
    internal const int Repeats = 2000;

    /// <summary>The number of texts tried.</summary>
    internal const int Texts = 12;

    /// <summary>The longest text, in words.</summary>
    internal const int Words = 6;

    /// <summary>Gets the error number a call ends with.</summary>
    /// <param name="call">The call.</param>
    /// <returns>The error number, or zero when the call succeeds.</returns>
    internal static int Error(Func<object?> call)
    {
        try
        {
            _ = call();
            return 0;
        }
        catch (Exception exception)
        {
            return exception.HResult;
        }
    }

    /// <summary>Checks the text pattern of an editor agrees with itself through COM.</summary>
    /// <param name="text">The text.</param>
    /// <param name="arrays">The array functions.</param>
    /// <returns>The parts that disagree, or nothing.</returns>
    internal static string Disagreements(string text, FakeSafeArrays arrays)
    {
        var editor = new RichTextBox { Text = text };
        var window = new Window { Content = editor };
        window.Show();
        try
        {
            window.UpdateLayout();

            // Windows gives its reserved values as COM objects, so a COM object stands in for "not supported".
            object reserved = string.Empty;
            using var context = SilentAutomationCalls.Context(window, () => reserved);
            reserved = NativeProxy.Of<INativeRawElementProviderSimple>(context.RootNode);
            var node = context.Node(new RichTextBoxAutomationPeer(editor));
            var provider = (IWindowsTextProvider)node.GetPatternProvider(TextPatternId)!;
            var native = NativeProxy.Of<INativeTextProvider>(provider);
            var all = NativeProxy.Of<INativeTextRangeProvider>(native.GetDocumentRange());
            var expected = provider.GetDocumentRange();
            Drawn<string, bool>[] parts =
            [
                new("provider", ProviderAgrees(native, provider, node, all.GetBoundingRectangles())),
                new("reads", RangeReads(all, expected, text)),
                new("reserved", ReferenceEquals(all.GetAttributeValue(0), context.RootNode)),
                new("searches", RangeSearches(all, expected)),
                new("edits", RangeEdits(all, expected, provider, text)),
                new("arrays", arrays.Live == 0 && arrays.Locks == 0),
            ];
            var disagreements = new System.Text.StringBuilder();
            foreach (var (name, agrees) in parts)
            {
                if (!agrees)
                {
                    _ = disagreements.Append(name).Append(' ');
                }
            }

            return disagreements.ToString();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the text pattern itself.</summary>
    /// <param name="native">The provider through COM.</param>
    /// <param name="provider">The provider.</param>
    /// <param name="node">The node of the editor.</param>
    /// <param name="rectangles">The rectangles of the text.</param>
    /// <returns><see langword="true"/> when the answers agree.</returns>
    internal static bool ProviderAgrees(
        INativeTextProvider native,
        IWindowsTextProvider provider,
        WindowsAutomationNode node,
        double[] rectangles)
    {
        var point = new WindowsAutomationPoint(rectangles[0] + 1, rectangles[1] + 1);
        return rectangles.AsSpan().SequenceEqual(provider.GetDocumentRange().GetBoundingRectangles())
            && native.GetSupportedTextSelection() == (int)provider.GetSupportedTextSelection()
            && native.GetSelection().Length == provider.GetSelection().Length
            && native.GetVisibleRanges().Length == provider.GetVisibleRanges().Length
            && native.RangeFromPoint(point).GetText(-1) == provider.RangeFromPoint(point).GetText(-1)
            && Error(() => native.RangeFromChild((INativeRawElementProviderSimple)node)) == Error(() => provider.RangeFromChild(node));
    }

    /// <summary>Checks what a range reports about itself.</summary>
    /// <param name="all">The range through COM.</param>
    /// <param name="expected">The range.</param>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> when the answers agree.</returns>
    internal static bool RangeReads(INativeTextRangeProvider all, IWindowsTextRangeProvider expected, string text) =>
        all.GetText(-1) == text
        && ReferenceEquals(all.GetEnclosingElement(), expected.GetEnclosingElement())
        && all.GetChildren().Length == expected.GetChildren().Length;

    /// <summary>Checks a range copies, compares and searches.</summary>
    /// <param name="all">The range through COM.</param>
    /// <param name="expected">The range.</param>
    /// <returns><see langword="true"/> when the answers agree.</returns>
    internal static bool RangeSearches(INativeTextRangeProvider all, IWindowsTextRangeProvider expected)
    {
        var copy = all.Clone();
        return all.Compare(copy)
            && all.CompareEndpoints(WindowsTextPatternRangeEndpoint.Start, copy, WindowsTextPatternRangeEndpoint.Start) == 0
            && all.FindText("a", false, true)?.GetText(-1) == expected.FindText("a", false, true)?.GetText(-1)
            && all.FindAttribute(0, "nothing has this", false) is null;
    }

    /// <summary>Checks a range moves and changes the selection.</summary>
    /// <param name="all">The range through COM.</param>
    /// <param name="expected">The range.</param>
    /// <param name="provider">The text pattern.</param>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> when the answers agree.</returns>
    internal static bool RangeEdits(INativeTextRangeProvider all, IWindowsTextRangeProvider expected, IWindowsTextProvider provider, string text)
    {
        // Behind a proxy too, so that the range handed to it is unwrapped by its COM stub, as from native code.
        var copy = NativeProxy.Of<INativeTextRangeProvider>(all.Clone());
        var moved = copy.Move(WindowsTextUnit.Character, 1) == expected.Clone().Move(WindowsTextUnit.Character, 1);
        copy.ExpandToEnclosingUnit(WindowsTextUnit.Document);
        moved &= copy.MoveEndpointByUnit(WindowsTextPatternRangeEndpoint.End, WindowsTextUnit.Character, -1) == -1;
        copy.MoveEndpointByRange(WindowsTextPatternRangeEndpoint.End, all, WindowsTextPatternRangeEndpoint.End);
        copy.Select();
        var selected = provider.GetSelection()[0].GetText(-1) == text;
        copy.ScrollIntoView(true);

        // The document holds one selection, so adding and removing are refused on both sides alike.
        var refused = Error(() =>
        {
            expected.AddToSelection();
            return null;
        });
        return moved
            && selected
            && refused != 0
            && Error(() =>
            {
                copy.AddToSelection();
                return null;
            }) == refused
            && Error(() =>
            {
                copy.RemoveFromSelection();
                return null;
            }) == refused;
    }
}

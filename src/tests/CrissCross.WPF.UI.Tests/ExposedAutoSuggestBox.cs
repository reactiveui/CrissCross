// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using StackPanel = System.Windows.Controls.StackPanel;
#if REACTIVELIST_REACTIVE
using ListView = CrissCross.Reactive.WPF.UI.Controls.ListView;
using TextBox = CrissCross.Reactive.WPF.UI.Controls.TextBox;
#else
using ListView = CrissCross.WPF.UI.Controls.ListView;
using TextBox = CrissCross.WPF.UI.Controls.TextBox;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A suggestion box that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedAutoSuggestBox: {Text}")]
public sealed class ExposedAutoSuggestBox : AutoSuggestBox
{
    /// <summary>Gets the text box of the applied template.</summary>
    internal TextBox Input => GetTemplateChild("PART_TextBox", default(TextBox));

    /// <summary>Gets the suggestion list of the applied template.</summary>
    internal ListView Choices => GetTemplateChild("PART_SuggestionsList", default(ListView));

    /// <summary>Creates a box with a template holding every part.</summary>
    /// <returns>The box.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ExposedAutoSuggestBox Templated() => Templated(true, true);

    /// <summary>Creates a box whose template may leave out the text box or the suggestion list.</summary>
    /// <param name="withInput">Whether the template has a text box.</param>
    /// <param name="withChoices">Whether the template has a suggestion list.</param>
    /// <returns>The templated box.</returns>
    internal static ExposedAutoSuggestBox Templated(bool withInput, bool withChoices)
    {
        var root = new FrameworkElementFactory(typeof(StackPanel));
        if (withInput)
        {
            root.AppendChild(new(typeof(TextBox)) { Name = "PART_TextBox" });
        }

        root.AppendChild(new(typeof(Popup)) { Name = "PART_SuggestionsPopup" });
        if (withChoices)
        {
            root.AppendChild(new(typeof(ListView)) { Name = "PART_SuggestionsList" });
        }

        var box = new ExposedAutoSuggestBox { Template = new(typeof(AutoSuggestBox)) { VisualTree = root } };
        _ = box.ApplyTemplate();
        return box;
    }

    /// <summary>Listens to the template parts.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedAcquire() => AcquireTemplateResources();

    /// <summary>Stops listening to the template parts.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedRelease() => ReleaseTemplateResources();

    /// <summary>Reports a submitted query.</summary>
    /// <param name="query">The query.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedQuery(string query) => OnQuerySubmitted(query);

    /// <summary>Reports a chosen suggestion.</summary>
    /// <param name="item">The suggestion.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedChoose(object item) => OnSuggestionChosen(item);

    /// <summary>Reports changed text.</summary>
    /// <param name="reason">Why it changed.</param>
    /// <param name="text">The text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedTextChanged(AutoSuggestionBoxTextChangeReason reason, string text) => OnTextChanged(reason, text);
}

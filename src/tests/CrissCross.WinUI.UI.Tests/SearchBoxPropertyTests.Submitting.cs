// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks submitting and clearing the text of a <c>SearchBox</c>.</summary>
public sealed partial class SearchBoxPropertyTests
{
    /// <summary>The text that is searched for.</summary>
    private const string Query = "query";

    /// <summary>The template name of the clear button.</summary>
    private const string ClearPart = "PART_ClearButton";

    /// <summary>Only Enter submits the text to the search command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandleKey_OnlyEnterSubmitsTheText()
    {
        var command = new ParameterCommand();
        var box = new SearchBox { Text = Query, SearchCommand = command };

        var letter = SearchBox.HandleKey(box, VirtualKey.A);
        var enter = SearchBox.HandleKey(box, VirtualKey.Enter);

        await Assert.That($"{letter} {enter} {string.Join(",", command.Sent)}").IsEqualTo($"False True {Query}");
    }

    /// <summary>The clear button empties the text, tells the owner and returns the focus to the input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButton_Clicked_EmptiesAndFocusesTheInput()
    {
        var command = new ParameterCommand();
        var box = new SearchBox { Text = Query, ClearCommand = command };
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            var input = TestWindow.Find<TextBox>(box, "PART_TextBox")!;
            Click.Part(box, ClearPart);
            _ = await TestWindow.WaitUntil(() => command.Sent.Count == 1);
            var focused = await TestWindow.WaitUntil(() => input.FocusState != FocusState.Unfocused);
            seen = $"'{box.Text}' {command.Sent.Count} {focused}";
        });

        await Assert.That(seen).IsEqualTo("'' 1 True");
    }

    /// <summary>A template may leave out the input or the button, also after a template that had them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_TemplatesWithoutParts_StillClear()
    {
        var command = new ParameterCommand();
        var box = new SearchBox { Text = Query, ClearCommand = command };
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            box.Template = InlineTemplate.Of($"<Button x:Name=\"{ClearPart}\"/>");
            _ = box.ApplyTemplate();
            box.UpdateLayout();
            Click.Part(box, ClearPart);
            _ = await TestWindow.WaitUntil(() => command.Sent.Count == 1);
            var cleared = $"'{box.Text}' {command.Sent.Count}";
            box.Template = InlineTemplate.Of(string.Empty);
            _ = box.ApplyTemplate();
            box.Template = InlineTemplate.Of(string.Empty);
            _ = box.ApplyTemplate();
            box.UpdateLayout();
            seen = $"{cleared} {TestWindow.Find<Button>(box, ClearPart) is null}";
        });

        await Assert.That(seen).IsEqualTo("'' 1 True");
    }

    /// <summary>Records the parameters that it runs with.</summary>
    private sealed class ParameterCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets the parameters.</summary>
        internal List<object?> Sent { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => Sent.Add(parameter);
    }
}

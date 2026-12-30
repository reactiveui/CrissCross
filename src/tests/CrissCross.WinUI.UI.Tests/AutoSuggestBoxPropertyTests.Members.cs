// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestionBoxTextChangeReason = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestionBoxTextChangeReason = CrissCross.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>AutoSuggestBox</c>.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>Only typing by the user narrows the suggestions, and every change is announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTextChanged_FiltersOnlyWhatTheUserTypes() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Enum<AutoSuggestionBoxTextChangeReason>(), Gen.String[Gen.Char["ab"], 0, 2], Gen.String[Gen.Char["ab"], 1, 3].Array[0, 5], Drawn.Of),
            static (_, input) =>
            {
                var (reason, text, items) = input;
                var box = new ProbeBox { OriginalItemsSource = items };
                var announced = new List<string>();
                box.TextChanged += (_, args) => announced.Add(args.Text);
                box.Change(reason, text);
                if (announced is not [var said] || said != text)
                {
                    return false;
                }

                if (reason != AutoSuggestionBoxTextChangeReason.UserInput)
                {
                    return box.ItemsSource is null;
                }

                var shown = new List<object>();
                foreach (var item in (System.Collections.IEnumerable)box.ItemsSource!)
                {
                    shown.Add(item);
                }

                var expected = 0;
                foreach (var item in items)
                {
                    expected += item.Contains(text, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                }

                return shown.Count == expected;
            })).IsTrue();

    /// <summary>Without a template there is no text box to focus or release, and a missing part is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusAndReleaseTemplateResourcesAndGetTemplateChild_HandleAMissingTemplate() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.String[Gen.Char.AlphaNumeric, 1, 8],
            static (_, name) =>
            {
                var box = new ProbeBox { IsSuggestionListOpen = true };
                var focused = box.Focus();
                box.Release();
                try
                {
                    box.Part(name);
                    return false;
                }
                catch (ArgumentNullException error)
                {
                    return !focused && !box.IsSuggestionListOpen && error.ParamName == name;
                }
            })).IsTrue();

    /// <summary>Exposes the protected methods.</summary>
    private sealed class ProbeBox : AutoSuggestBox
    {
        /// <summary>Changes the text.</summary>
        /// <param name="reason">Why it changed.</param>
        /// <param name="text">The text.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Change(AutoSuggestionBoxTextChangeReason reason, string text) => OnTextChanged(reason, text);

        /// <summary>Releases the template.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Release() => ReleaseTemplateResources();

        /// <summary>Gets a template part.</summary>
        /// <param name="name">The name.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Part(string name) => _ = GetTemplateChild<FrameworkElement>(name, null);
    }
}

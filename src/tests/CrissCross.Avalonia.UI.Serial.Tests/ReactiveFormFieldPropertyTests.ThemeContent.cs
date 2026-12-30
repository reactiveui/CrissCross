// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using C = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using C = CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ThemeContentPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ReactiveFormField</c>.</summary>
public sealed partial class ReactiveFormFieldPropertyTests
{
    /// <summary>Checks a form field lists each message, and a button shows its icon only when it has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MessagesAndIcons_AreShownWhenPresent()
    {
        Gen.Select(Words, Gen.Bool, Gen.Int[0, 2], Drawn.Of).Sample(
            static (words, hasIcon, variant) =>
            {
                var messages = new ValidationMessage[words.Length];
                for (var i = 0; i < words.Length; i++)
                {
                    messages[i] = new("key", "Field", words[i]);
                }

                var shown = Texts(new C.ReactiveFormField { Messages = messages }, variant);
                foreach (var message in messages)
                {
                    if (!shown.Contains(message.DisplayText))
                    {
                        return false;
                    }
                }

                var icon = hasIcon ? new C.SymbolIcon() : null;
                var button = new C.Button { Content = words[0], Icon = icon };
                var texts = Texts(button, variant);

                // An indeterminate bar moves a short mark of its own instead of filling to its value.
                var bar = new C.ProgressBar { IsIndeterminate = hasIcon };
                _ = Texts(bar, variant);
                var isMarked = false;
                foreach (var visual in bar.GetVisualDescendants())
                {
                    isMarked |= visual is Border { Name: "PART_Indicator", Width: >= 1 } mark && mark.Width < bar.Bounds.Width;
                }

                return texts.Contains(words[0]) && (icon is null || icon.GetVisualParent() is not null) && isMarked == hasIcon;
            },
            iter: ThemeContentPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new C.ReactiveFormField().Messages).IsNull();
    }
}

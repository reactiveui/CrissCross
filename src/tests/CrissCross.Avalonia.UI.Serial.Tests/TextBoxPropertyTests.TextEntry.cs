// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Reactive.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.TextEntryPropertyFixtures;
using Button = Avalonia.Controls.Button;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Checks the placeholder and clear button flags follow the text and focus.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextBox_FollowsItsTextAndFocus()
    {
        var step = Gen.Select(Gen.Enum<Operation>(), Gen.OneOf(Gen.Const(string.Empty), Gen.Const("abc"), Gen.Const("de")), Gen.Bool, Drawn.Of);

        step.Array[0, Steps].Sample(Follows, iter: TextEntryPropertyFixtures.Samples, threads: 1);

        await Assert.That(Follows([new(Operation.Focus, string.Empty, true), new(Operation.Type, "abc", true), new(Operation.Blur, string.Empty, true)])).IsTrue();

        // Allowing the button again and focusing a focused box does not show it until the text or focus changes.
        Drawn<Operation, string, bool>[] focusedAgain =
        [
            new(Operation.Focus, "de", true),
            new(Operation.Clearable, "abc", false),
            new(Operation.Type, "abc", true),
            new(Operation.Clearable, "de", true),
            new(Operation.Focus, "abc", true),
        ];
        await Assert.That(Follows(focusedAgain)).IsTrue();

        // Nor does taking focus from a box which lacks it hide the button.
        Drawn<Operation, string, bool>[] blurredAgain =
        [
            new(Operation.Focus, "de", true),
            new(Operation.Type, "de", true),
            new(Operation.Clearable, "de", false),
            new(Operation.Blur, "de", true),
            new(Operation.Clearable, "de", true),
            new(Operation.Blur, "de", true),
        ];
        await Assert.That(Follows(blurredAgain)).IsTrue();
    }
}

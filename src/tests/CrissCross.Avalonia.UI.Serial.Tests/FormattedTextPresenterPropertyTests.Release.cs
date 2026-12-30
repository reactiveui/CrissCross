// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks releasing either button over plain text follows no link.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPointerReleased_FollowsNoLinkInPlainText() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (left, document) =>
            {
                FlowDocument words = new();
                words.SetText("plain words");
                FormattedTextPresenter presenter = new() { Width = Registration.Greatest, Height = Registration.Greatest };
                if (document)
                {
                    presenter.Document = words;
                }

                var links = 0;
                presenter.HyperlinkActivated += (_, _) => links++;
                using ControlHost host = new(presenter);
                global::Avalonia.Point point = new(Registration.Least, Registration.Least);
                var button = left ? MouseButton.Left : MouseButton.Right;
                host.Window.MouseDown(point, button);
                host.Window.MouseUp(point, button);
                return links == 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="RichTextMemoryClipboardAdapter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class RichTextMemoryClipboardAdapterPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>PlainText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextMemoryClipboardAdapter()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PlainText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.PlainText,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(RichTextMemoryClipboardAdapter.PlainText)).IsNotEmpty();
    }

    /// <summary>Checks <c>HtmlText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HtmlText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextMemoryClipboardAdapter()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.HtmlText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.HtmlText,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(RichTextMemoryClipboardAdapter.HtmlText)).IsNotEmpty();
    }

    /// <summary>Checks <c>ImageSource</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageSource_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextMemoryClipboardAdapter()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ImageSource = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.ImageSource,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(RichTextMemoryClipboardAdapter.ImageSource)).IsNotEmpty();
    }

    /// <summary>Checks <c>RtfText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RtfText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextMemoryClipboardAdapter()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RtfText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.RtfText,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(RichTextMemoryClipboardAdapter.RtfText)).IsNotEmpty();
    }
}

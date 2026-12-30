// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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
using ReactiveUI;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="BBCodeBlock"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>BBCode</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BBCodeBlock()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BBCode = value;
                return EqualityComparer<string>.Default.Equals(
                    target.BBCode,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BBCodeBlock.BBCodeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BBCodeBlock.BBCodeProperty.Name).IsEqualTo(nameof(BBCodeBlock.BBCode));
    }

    /// <summary>Checks <c>Command</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BBCodeBlock()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Command = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.Command,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BBCodeBlock.CommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BBCodeBlock.CommandProperty.Name).IsEqualTo(nameof(BBCodeBlock.Command));
    }

    /// <summary>Checks <c>CommandParameter</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandParameter_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BBCodeBlock()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CommandParameter = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.CommandParameter,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BBCodeBlock.CommandParameterProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BBCodeBlock.CommandParameterProperty.Name).IsEqualTo(nameof(BBCodeBlock.CommandParameter));
    }

    /// <summary>Checks <c>OpenExternalLinks</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenExternalLinks_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BBCodeBlock()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OpenExternalLinks = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.OpenExternalLinks,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BBCodeBlock.OpenExternalLinksProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BBCodeBlock.OpenExternalLinksProperty.Name).IsEqualTo(nameof(BBCodeBlock.OpenExternalLinks));
    }
}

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

/// <summary>Properties of <see cref="SearchBox"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class SearchBoxPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Text</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SearchBox()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Text = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Text,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SearchBox.TextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SearchBox.TextProperty.Name).IsEqualTo(nameof(SearchBox.Text));
    }

    /// <summary>Checks <c>PlaceholderText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SearchBox()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PlaceholderText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.PlaceholderText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SearchBox.PlaceholderTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SearchBox.PlaceholderTextProperty.Name).IsEqualTo(nameof(SearchBox.PlaceholderText));
    }

    /// <summary>Checks <c>SearchCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SearchBox()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SearchCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.SearchCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SearchBox.SearchCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SearchBox.SearchCommandProperty.Name).IsEqualTo(nameof(SearchBox.SearchCommand));
    }

    /// <summary>Checks <c>ClearCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SearchBox()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ClearCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ClearCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SearchBox.ClearCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SearchBox.ClearCommandProperty.Name).IsEqualTo(nameof(SearchBox.ClearCommand));
    }
}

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

/// <summary>Properties of <see cref="PropertyGridLite"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>InspectorState</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InspectorState_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PropertyGridLite()),
            Gen.Const(static () => new PropertyGridState()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.InspectorState = value;
                return EqualityComparer<PropertyGridState?>.Default.Equals(
                    target.InspectorState,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PropertyGridLite.InspectorStateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PropertyGridLite.InspectorStateProperty.Name).IsEqualTo(nameof(PropertyGridLite.InspectorState));
    }

    /// <summary>Checks <c>SearchText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PropertyGridLite()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SearchText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.SearchText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PropertyGridLite.SearchTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PropertyGridLite.SearchTextProperty.Name).IsEqualTo(nameof(PropertyGridLite.SearchText));
    }

    /// <summary>Checks <c>CommitChangesCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommitChangesCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PropertyGridLite()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CommitChangesCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.CommitChangesCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PropertyGridLite.CommitChangesCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PropertyGridLite.CommitChangesCommandProperty.Name).IsEqualTo(nameof(PropertyGridLite.CommitChangesCommand));
    }

    /// <summary>Checks <c>ResetChangesCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetChangesCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PropertyGridLite()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ResetChangesCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ResetChangesCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PropertyGridLite.ResetChangesCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PropertyGridLite.ResetChangesCommandProperty.Name).IsEqualTo(nameof(PropertyGridLite.ResetChangesCommand));
    }
}

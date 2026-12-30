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

/// <summary>Properties of <see cref="PathIcon"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class PathIconPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks a path icon takes the size of the shape it is given after it was laid out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Data_SetsTheSize()
    {
        const int most = 40;
        Gen.Select(Gen.Int[1, most], Gen.Int[1, most], Drawn.Of).Sample(
            static (width, height) =>
            {
                var path = new PathIcon();
                using var host = new ControlHost(new global::Avalonia.Controls.StackPanel { Orientation = global::Avalonia.Layout.Orientation.Horizontal, Children = { path } });
                path.Data = new global::Avalonia.Media.RectangleGeometry(new(0, 0, width, height));
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                return path.DesiredSize == new global::Avalonia.Size(width, height);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new PathIcon().Render(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks <c>Data</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Data_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PathIcon()),
            Gen.Int[1, Largest].Select(static value => (global::Avalonia.Media.Geometry)new global::Avalonia.Media.RectangleGeometry(new(0, 0, value, value))),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Data = value;
                return EqualityComparer<global::Avalonia.Media.Geometry?>.Default.Equals(
                    target.Data,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PathIcon.DataProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PathIcon.DataProperty.Name).IsEqualTo(nameof(PathIcon.Data));
    }
}

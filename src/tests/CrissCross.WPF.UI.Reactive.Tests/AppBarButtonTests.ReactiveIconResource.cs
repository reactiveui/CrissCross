// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

namespace CrissCross.Reactive.WPF.UI.Tests;

/// <summary>Checks <c>AppBarButton</c>.</summary>
public sealed class AppBarButtonTests
{
    /// <summary>Verifies icons with culture-shaped suffixes are resources of the reactive UI assembly.</summary>
    /// <param name="name">The path of the icon under the assets folder.</param>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [Arguments("AppBar/appbar.futurama.fry.xaml")]
    [Arguments("AppBar/appbar.man.suitcase.run.xaml")]
    [Arguments("AppBar/appbar.weather.sun.xaml")]
    [Arguments("svg/run.svg")]
    public async Task ReactiveIconResources_WhenSuffixResemblesCulture_RemainInMainAssembly(string name)
    {
        Uri address = new($"/CrissCross.WPF.UI.Reactive;component/Controls/AppBarButton/Assets/{name}", UriKind.Relative);
        await using var stream = Application.GetResourceStream(address).Stream;
        await Assert.That(stream.Length).IsGreaterThan(0);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="AppBarIconGeometry"/> reads icons.</summary>
public sealed class AppBarIconGeometryTests
{
    /// <summary>Every icon has a resource with path data.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetPathData_ReadsEveryIcon()
    {
        var icons = Array.FindAll(Enum.GetValues<AppBarIcons>(), static icon => icon != AppBarIcons.None);

        var broken = Array.FindAll(icons, static icon => !AppBarIconGeometry.GetPathData(icon).StartsWith("F1 M", StringComparison.OrdinalIgnoreCase));

        await Assert.That(icons.Length).IsGreaterThan(0);
        await Assert.That(broken).IsEmpty();
    }

    /// <summary>A value without a resource is refused.</summary>
    /// <param name="icon">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(AppBarIcons.None)]
    [Arguments((AppBarIcons)(-1))]
    public async Task GetPathData_RefusesAnUnknownIcon(AppBarIcons icon) =>
        await Assert.That(() => AppBarIconGeometry.GetPathData(icon)).Throws<ArgumentOutOfRangeException>();

    /// <summary>No icon gives no geometry.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Create_ReturnsNullWithoutAnIcon()
    {
        var hasGeometry = AppBarIconGeometry.Create(AppBarIcons.None) is not null;

        await Assert.That(hasGeometry).IsFalse();
    }
}

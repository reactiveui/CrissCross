// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>AppBarIconGeometry</c>.</summary>
public sealed class AppBarIconGeometryPropertyTests
{
    /// <summary>Every icon has path data that starts one filled figure, and asking again gives the same string.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPathData_IsStablePathData() =>
        await Assert.That(static () => Gen.OneOf(Enum.GetValues<AppBarIcons>()).Where(static icon => icon != AppBarIcons.None)
            .Sample(static icon =>
            {
                var data = AppBarIconGeometry.GetPathData(icon);
                return data.StartsWith("F1 ", StringComparison.Ordinal) && ReferenceEquals(data, AppBarIconGeometry.GetPathData(icon));
            })).ThrowsNothing();
}

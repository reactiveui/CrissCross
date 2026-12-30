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

/// <summary>Checks <c>GridViewColumnHeader</c>.</summary>
public sealed partial class GridViewColumnHeaderPropertyTests
{
    /// <summary>A header keeps its column.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Column_IsKept() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GridViewColumnHeader(),
            Gen.Bool,
            static (header, set) =>
            {
                var column = set ? new GridViewColumn() : null;
                header.Column = column;
                return ReferenceEquals(header.Column, column);
            })).IsTrue();
}

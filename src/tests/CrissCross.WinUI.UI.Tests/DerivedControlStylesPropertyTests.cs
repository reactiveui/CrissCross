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

/// <summary>Properties of the decision whether a type is a subclass.</summary>
public sealed class DerivedControlStylesPropertyTests
{
    /// <summary>Verifies that a type is a subclass exactly when it is not the library type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSubclass_AnyType_IsTrueExceptForTheLibraryType()
    {
        Type[] types = [typeof(ToolBar), typeof(Middle), new Leaf().GetType()];
        var passed = 0;
        Gen.Int[0, types.Length - 1].Sample(
            pick =>
            {
                passed++;
                return DerivedControlStyles.IsSubclass(types[pick], typeof(ToolBar)) == (pick > 0);
            },
            threads: 1);

        await Assert.That(passed).IsGreaterThan(0);
    }

    /// <summary>A subclass.</summary>
    private class Middle : ToolBar;

    /// <summary>A subclass of a subclass.</summary>
    private sealed class Leaf : Middle;
}

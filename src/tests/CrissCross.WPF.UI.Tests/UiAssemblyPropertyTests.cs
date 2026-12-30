// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="UiAssembly"/>.</summary>
public sealed class UiAssemblyPropertyTests
{
    /// <summary>The assembly is the one that holds the library's types, every time it is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Assembly_IsTheLibrary() =>
        await Assert.That(static () => Gen.Int[1, 4].Sample(static reads =>
        {
            for (var i = 0; i < reads; i++)
            {
                if (!ReferenceEquals(UiAssembly.Assembly, typeof(UiApplication).Assembly))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using BreadcrumbBarItemClickedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItemClickedEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBarItemClickedEventArgs = CrissCross.WinUI.UI.Controls.BreadcrumbBarItemClickedEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>BreadcrumbBarItemClickedEventArgs</c>.</summary>
public sealed class BreadcrumbBarItemClickedEventArgsPropertyTests
{
    /// <summary>Verifies each property reads the argument the constructor was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments() =>
        await Assert.That(await UiProperty.Sample(
                    static () => 0,
                    Gen.Select(
                        UiValues.Content,
                        UiValues.Count,
                        static (value, number) => new ItemAndIndex(value, number)),
                    static (_, value) =>
            {
                var made = new BreadcrumbBarItemClickedEventArgs(value.Item, value.Index);
                return Equals(made.Item, value.Item)
                        && Equals(made.Index, value.Index);
            })).IsTrue();
}

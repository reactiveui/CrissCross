// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>IconSource</c>.</summary>
public sealed partial class IconSourcePropertyTests
{
    /// <summary>Every source that shares the foreground property keeps the brush it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundProperty_IsKeptByEverySource()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            PickerContract.Colours.Sample(
                static colour =>
                {
                    SolidColorBrush brush = new(colour);
                    SymbolIconSource source = new();
                    source.SetValue(IconSource.ForegroundProperty, brush);
                    return ReferenceEquals(source.GetValue(IconSource.ForegroundProperty), brush);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}

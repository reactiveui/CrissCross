// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>NavigationVMLeft</c>.</summary>
public sealed class NavigationVMLeftPropertyTests
{
    /// <summary>The items are the ones held by the items property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsSource_IsTheValueOfItsProperty()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, 5].Sample(
                static count =>
                {
                    var items = new NavigationModel[count];
                    for (var i = 0; i < count; i++)
                    {
                        items[i] = new(null, []);
                    }

                    NavigationVMLeft control = new() { ItemsSource = items };
                    return ReferenceEquals(control.GetValue(NavigationVMLeft.ItemsSourceProperty), items)
                        && ReferenceEquals(control.ItemsSource, items);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }
}

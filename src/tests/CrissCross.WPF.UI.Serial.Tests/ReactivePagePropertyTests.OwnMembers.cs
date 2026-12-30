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
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>View model members of <c>ReactivePage</c>.</summary>
public sealed partial class ReactivePagePropertyTests
{
    /// <summary>The view model field holds what the page reports, and binding starts from it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModelProperty_IsTheBindingRoot()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static set =>
                {
                    ReactivePage<PageModel> page = new();
                    var model = set ? new PageModel() : null;
                    page.ViewModel = model;
                    return ReferenceEquals(page.GetValue(ReactivePage<PageModel>.ViewModelProperty), model)
                        && ReferenceEquals(page.BindingRoot, model);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A view model for a page.</summary>
    private sealed class PageModel : RxObject;
}

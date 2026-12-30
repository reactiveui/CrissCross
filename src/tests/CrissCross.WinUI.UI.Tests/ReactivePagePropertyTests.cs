// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Model = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelPage = CrissCross.Reactive.WinUI.UI.Controls.ReactivePage<CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Model = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelPage = CrissCross.WinUI.UI.Controls.ReactivePage<CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ReactivePage</c>.</summary>
public sealed class ReactivePagePropertyTests
{
    /// <summary>The view model is kept in its dependency property and is the binding root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModelProperty_HoldsTheBindingRoot() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ModelPage(),
            Gen.Bool,
            static (page, set) =>
            {
                var model = set ? new Model() : null;
                page.ViewModel = model;
                return ReferenceEquals(page.BindingRoot, model) && ReferenceEquals(page.GetValue(ModelPage.ViewModelProperty), model);
            })).IsTrue();
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Model = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelControl = CrissCross.Reactive.WinUI.UI.Controls.NavigationUserControl<CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel>;
using NavigationUserControl = CrissCross.Reactive.WinUI.UI.Controls.NavigationUserControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Model = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelControl = CrissCross.WinUI.UI.Controls.NavigationUserControl<CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel>;
using NavigationUserControl = CrissCross.WinUI.UI.Controls.NavigationUserControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>The controls shown, each with another width.</summary>
    private const int ShownControls = 3;

    /// <summary>The view model is kept in its dependency property and is the binding root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModelProperty_HoldsTheBindingRoot() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ModelControl(),
            Gen.Bool,
            static (control, set) =>
            {
                var model = set ? new Model() : null;
                control.ViewModel = model;
                return ReferenceEquals(control.BindingRoot, model)
                    && ReferenceEquals(control.GetValue(ModelControl.ViewModelProperty), model);
            })).IsTrue();

    /// <summary>A shown control with no history never reports that it can go back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_IsNeverTrueWithoutHistory() =>
        await Assert.That(await UiProperty.EachAsync(
            Gen.Int[200, 400],
            ShownControls,
            static async width =>
            {
                var control = new NavigationUserControl { Name = $"back-{Guid.NewGuid():N}", Width = width };
                List<bool?> seen = [];
                await TestWindow.Show(control, () =>
                {
                    using var subscription = control.CanNavigateBack.Subscribe(seen.Add);
                });
                return !seen.Contains(true);
            })).IsTrue();
}

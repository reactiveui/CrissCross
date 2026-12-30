// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
using Host = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI.Binding;
using Host = CrissCross.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationHostPropertyFixtures;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Checks changes made before and after the host exists reach it, until the control is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HostedContentAndSettings_FollowAModel()
    {
        var step = Gen.Select(Gen.Int[0, HostSteps - 1], Gen.OneOf(Gen.Const("alpha"), Gen.Const("beta")), Gen.Bool, Drawn.Of);

        Gen.Select(Gen.Bool, step.Array[0, Steps], Gen.Bool, Drawn.Of).Sample(
            Hosts,
            iter: Samples,
            threads: 1);

        await Assert.That(Hosts(true, [], true)).IsTrue();
    }

    /// <summary>Checks a typed control gives its view model under each name, and makes one when shown without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TypedControl_SharesOneViewModel()
    {
        // A view model set first is kept.
        Gen.Bool.Sample(
            static setsFirst =>
            {
                using ExposedTyped control = new();
                var model = new Model();
                if (setsFirst)
                {
                    control.ViewModel = model;
                }

                using ControlHost host = new(control);
                var held = control.ViewModel;
                return Every.One(
                    held is not null,
                    !setsFirst || ReferenceEquals(held, model),
                    ReferenceEquals(control.BindingRoot, held),
                    ReferenceEquals(control.GetValue(HostControl.ViewModelProperty), held),
                    ReferenceEquals(((IViewFor)control).ViewModel, held),
                    HostControl.NavigateBackIsEnabledProperty.OwnerType == typeof(HostControl),
                    ReferenceEquals(control.GetValue(HostControl.NavigationFrameProperty), control.NavigationFrame),
                    control.NavigationFrame is not null && control.Attachments == 1);
            },
            iter: Samples,
            threads: 1);

        using Controls.NavigationUserControl<Model> unshown = new();
        await Assert.That(unshown.BindingRoot).IsNull();
    }
}

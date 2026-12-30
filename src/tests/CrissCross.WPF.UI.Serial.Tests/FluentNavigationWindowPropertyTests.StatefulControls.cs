// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Verifies the typed views expose the view model they are given under every name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedViews_ShareTheViewModel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new FluentNavigationWindow<ModelForStatefulControls>();
            var control = new NavigationUserControl<ModelForStatefulControls>();
            var page = new ReactivePage<ModelForStatefulControls>();
            var modern = new ModernWindow<ModelForStatefulControls>();
            try
            {
                Gen.Bool.Sample(
                    set =>
                    {
                        var model = set ? new ModelForStatefulControls() : null;
                        window.ViewModel = model;
                        control.ViewModel = model;
                        page.ViewModel = null;
                        ((IViewFor)page).ViewModel = model;
                        if (!ReferenceEquals(page.ViewModel, model))
                        {
                            return false;
                        }

                        modern.ViewModel = model;
                        return ReferenceEquals(window.BindingRoot, model)
                            && ReferenceEquals(window.GetValue(FluentNavigationWindow<ModelForStatefulControls>.ViewModelProperty), model)
                            && ReferenceEquals(control.BindingRoot, model)
                            && ReferenceEquals(control.GetValue(NavigationUserControl<ModelForStatefulControls>.ViewModelProperty), model)
                            && ReferenceEquals(page.BindingRoot, model)
                            && ReferenceEquals(page.GetValue(ReactivePage<ModelForStatefulControls>.ViewModelProperty), model)
                            && ReferenceEquals(modern.BindingRoot, model)
                            && ReferenceEquals(modern.GetValue(ModernWindow<ModelForStatefulControls>.ViewModelProperty), model);
                    },
                    iter: 6,
                    threads: 1);

                // The window's navigation frame comes from its template, and the control makes its own when it loads.
                _ = window.ApplyTemplate();
                control.RaiseEvent(new(FrameworkElement.LoadedEvent));
                return window.CanNavigateBack is not null && control.CanNavigateBack is not null;
            }
            finally
            {
                window.Close();
                modern.Close();
            }
        }
    }

    /// <summary>A view model.</summary>
    private sealed class ModelForStatefulControls : RxObject;
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>FluentNavigationWindow</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class FluentNavigationWindowPropertyTests
#else
public sealed partial class FluentNavigationWindowPropertyTests
#endif
{
    /// <summary>A typed window or control holds a view model given through the untyped view contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_CanBeSetThroughTheViewContract()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            IViewFor[] views = [new ModernWindow<Model>(), new FluentNavigationWindow<Model>(), new NavigationUserControl<Model>()];
            foreach (var view in views)
            {
                var model = new Model();
                view.ViewModel = model;
                if (!ReferenceEquals(view.ViewModel, model))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>A view model with nothing in it.</summary>
    internal sealed class Model : RxObject;
}

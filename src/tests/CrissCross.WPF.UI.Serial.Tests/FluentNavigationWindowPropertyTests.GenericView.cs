// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>A typed view that loads without a view model is given one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_IsMadeWhenTheViewLoads()
    {
        using var modern = new ModernWindow<ModelForGenericView>();
        var fluent = new FluentNavigationWindow<ModelForGenericView>();
        modern.RaiseEvent(new(FrameworkElement.LoadedEvent));
        fluent.RaiseEvent(new(FrameworkElement.LoadedEvent));
        await Assert.That(modern.BindingRoot is not null && fluent.ViewModel is not null).IsTrue();
    }

    /// <summary>A view model with nothing in it.</summary>
    internal sealed class ModelForGenericView : RxObject;
}

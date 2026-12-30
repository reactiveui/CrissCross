// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the activation and the view model of <c>FluentNavigationWindow</c>.</summary>
public sealed class FluentNavigationWindowPropertyTests
{
    /// <summary>The number of windows the property makes.</summary>
    private const int Runs = 5;

    /// <summary>The binding root is the view model, and activating the window reports it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindingRootAndOnActivated_FollowTheViewModelAndTheActivation() =>
        await Assert.That(static () => Gen.Bool.Sample(
                static set =>
                {
                    var window = new ActivationProbe { Name = $"fluent-{Guid.NewGuid():n}" };
                    try
                    {
                        var model = set ? new WindowModel() : null;
                        window.ViewModel = model;
                        var bound = ReferenceEquals(window.BindingRoot, model);
                        window.Activate();
                        return bound && window.Activations > 0 && window.BindingRoot is not null && (model is null || ReferenceEquals(window.BindingRoot, model));
                    }
                    finally
                    {
                        window.Close();
                        window.Dispose();
                    }
                },
                iter: Runs,
                threads: 1)).ThrowsNothing();

    /// <summary>The view model of a window.</summary>
    private sealed class WindowModel : RxObject;

    /// <summary>Counts the activations.</summary>
    private sealed class ActivationProbe : FluentNavigationWindow<WindowModel>
    {
        /// <summary>Gets the number of activations.</summary>
        internal int Activations { get; private set; }

        /// <inheritdoc/>
        protected override void OnActivated()
        {
            Activations++;
            base.OnActivated();
        }
    }
}

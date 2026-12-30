// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using TransitionType = ReactiveUI.Reactive.TransitioningContentControl.TransitionType;
#else
using TransitionType = ReactiveUI.TransitioningContentControl.TransitionType;
#endif

namespace CrissCross.WPF.UI.Tests.GenericRoots;

/// <summary>Loads markup that sets library properties by plain attribute on generic roots.</summary>
public sealed class GenericRootMarkupTests
{
    /// <summary>A generic modern window takes its attributes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModernWindow_TakesItsAttributes()
    {
        using ModernWindowFixture window = new();
        var taken = window.MainTitle == "markupTitle" && window.HostName == "markupHost"
            && ReferenceEquals(window.BrowseBack, System.Windows.Input.ApplicationCommands.Close);
        window.Close();
        await Assert.That(taken).IsTrue();
    }

    /// <summary>A generic fluent navigation window takes its attributes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FluentNavigationWindow_TakesItsAttributes()
    {
        FluentNavigationWindowFixture window = new();
        var taken = !window.ShowMaximize;
        window.Close();
        await Assert.That(taken).IsTrue();
    }

    /// <summary>A generic navigation user control takes its attributes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationUserControl_TakesItsAttributes()
    {
        NavigationUserControlFixture control = new();
        await Assert.That(control.Transition == TransitionType.Slide && control.NavigateBackIsEnabled == false).IsTrue();
    }
}

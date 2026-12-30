// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Tests;
#endif
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
using TransitionType = ReactiveUI.Reactive.TransitioningContentControl.TransitionType;
#else
using TransitionType = ReactiveUI.TransitioningContentControl.TransitionType;
#endif

namespace CrissCross.WPF.Tests.GenericRoots;

/// <summary>Loads markup that sets library properties on a generic navigation window.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWindowTests
{
    /// <summary>Each attribute of the markup reaches the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markup_SetsTheLibraryProperties()
    {
        NavigationWindowFixture window = new();
        var host = window.HostName;
        var back = window.NavigateBackIsEnabled;
        var transition = window.Transition;
        window.Close();

        await Assert.That(host).IsEqualTo("markupHost");
        await Assert.That(back).IsFalse();
        await Assert.That(transition).IsEqualTo(TransitionType.Slide);
    }
}

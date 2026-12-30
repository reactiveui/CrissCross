// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks what the navigation windows and controls share.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationHostingTests
{
    /// <summary>The name of the presenter that receives the frame.</summary>
    private const string PresenterName = "PART_ContentPresenter";

    /// <summary>Checks a new frame carries the owner's name and back setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateFrame_UsesTheOwnersName()
    {
        var name = UniqueName("hosting");
        var owner = new NavigationUserControl { Name = name };
        NavigationHostNameState state = default;

        using var frame = NavigationHosting.CreateFrame(owner, ref state, "Kind", false);

        await Assert.That(frame.HostName).IsEqualTo(name);
        await Assert.That(frame.NavigateBackIsEnabled).IsFalse();
        await Assert.That(state).IsEqualTo(new(name, false));
    }

    /// <summary>Checks registering keeps a frame's own element name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_NamedFrame_KeepsItsElementName()
    {
        var name = UniqueName("hosting-register");
        var frameName = UniqueName("hosting-frame");
        var owner = new NavigationUserControl { Name = name };
        using var frame = new ViewModelRoutedViewHost { Name = frameName };
        NavigationHostNameState state = default;

        NavigationHosting.Register(owner, frame, ref state, "Kind");

        await Assert.That(frame.HostName).IsEqualTo(name);
        await Assert.That(frame.Name).IsEqualTo(frameName);
    }

    /// <summary>Checks only an empty presenter with the template name receives the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Present_FillsOnlyTheEmptyNamedPresenter()
    {
        using var frame = new ViewModelRoutedViewHost();
        var named = new ContentPresenter { Name = PresenterName };
        var filled = new ContentPresenter { Name = PresenterName, Content = "kept" };
        var other = new ContentPresenter { Name = "Other" };

        NavigationHosting.Present(named, frame);
        NavigationHosting.Present(filled, frame);
        NavigationHosting.Present(other, frame);

        await Assert.That(named.Content).IsSameReferenceAs(frame);
        await Assert.That(filled.Content).IsEqualTo("kept");
        await Assert.That(other.Content).IsNull();
    }

    /// <summary>Checks a change before there is a frame does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyWindowChange_WithoutAFrame_DoesNothing()
    {
        var window = new NavigationWindow();
        var frame = window.NavigationFrame;

        window.NavigateBackIsEnabled = false;

        await Assert.That(frame?.NavigateBackIsEnabled ?? false).IsFalse();
    }
}

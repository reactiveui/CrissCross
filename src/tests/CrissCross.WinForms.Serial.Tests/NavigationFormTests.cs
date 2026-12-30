// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Example tests for <see cref="NavigationForm"/>.</summary>
public sealed class NavigationFormTests
{
    /// <summary>Verifies a form in design mode stays out of the registry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Load_InDesignMode_DoesNotRegister()
    {
        var name = $"Design{Guid.NewGuid():N}";
        var renamed = $"{name}Renamed";
        using var form = new TestForm { HostName = name };
        form.Site = new DesignModeSite(form);
        form.RaiseLoad();
        form.HostName = renamed;

        var state = new DesignLoad(form.Controls.Contains(form.NavigationFrame), form.NavigationFrame.HostName);

        await Assert.That(state.Held).IsTrue();
        await Assert.That(state.Frame).IsEqualTo(renamed);
        await Assert.That(() => new Route(name).NavigateBack(name)).Throws<Exception>();
        await Assert.That(() => new Route(name).NavigateBack(renamed)).Throws<Exception>();
    }

    /// <summary>Verifies a typed form passes its settings to the frame and answers to its host name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedForm_Settings_ReachTheFrame()
    {
        var name = $"Typed{Guid.NewGuid():N}";
        var enabled = true;
        var dock = DockStyle.None;
        List<bool> back = [];
        string? fallback = null;
        List<string?> names = [];
        using var form = new NavigationForm<ServiceViewModel> { HostName = name };
        using var untyped = new NavigationForm { HostName = name };
        form.NavigateBackIsEnabled = false;
        form.NavigationFrameDock = DockStyle.Top;
        enabled = form.NavigationFrame.NavigateBackIsEnabled == true;
        dock = form.NavigationFrame.Dock;
        using var subscription = form.CanNavigateBack.Subscribe(back.Add);
        _ = form.NavigationFrame.NavigateBack();
        using var unnamed = new NavigationForm<ServiceViewModel> { Name = "Unnamed" };
        fallback = unnamed.HostName;
        names.Add(form.HostName);
        names.Add(((ISetNavigation)form).Name);
        names.Add(((IUseNavigation)form).Name);
        names.Add(((INavigationHostForm)form).Name);
        names.Add(((INavigationHostForm)untyped).Name);

        await Assert.That(enabled).IsFalse();
        await Assert.That(dock).IsEqualTo(DockStyle.Top);
        await Assert.That(back).Contains(false);
        await Assert.That(back).DoesNotContain(true);
        await Assert.That(fallback).IsEqualTo("Unnamed");
        await Assert.That(names.TrueForAll(seen => seen == name)).IsTrue();
    }

    /// <summary>Verifies disposal releases the frame and removes it from the registry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesTheFrame()
    {
        var name = $"Disposed{Guid.NewGuid():N}";
        var form = new TestForm { HostName = name };
        form.RaiseLoad();
        form.ReleaseUnmanaged();
        var keptByFinalizerPath = !form.NavigationFrame.IsDisposed;
        form.Dispose();
        form.HostName = name;

        var state = new FinalizerDisposal(keptByFinalizerPath, form.NavigationFrame.IsDisposed);

        await Assert.That(state.KeptByFinalizerPath).IsTrue();
        await Assert.That(state.IsDisposed).IsTrue();
        await Assert.That(() => new Route(name).NavigateBack(name)).Throws<Exception>();
    }
}

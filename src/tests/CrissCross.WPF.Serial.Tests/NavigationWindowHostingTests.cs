// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises <see cref="NavigationWindowHosting"/> on a window of another type.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWindowHostingTests
{
    /// <summary>Verifies the style key names the navigation window's host style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostStyleKey_NamesTheNavigationWindowStyle()
    {
        var key = NavigationWindowHosting.HostStyleKey;

        await Assert.That(key.TypeInTargetAssembly).IsEqualTo(typeof(NavigationWindow));
        await Assert.That(key.ResourceId).IsEqualTo("NavigationWindowStyle");
    }

    /// <summary>Verifies the frame is taken from the applied template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindFrame_TemplateWithTheFrame_ReturnsIt()
    {
        var window = new PlainHostWindow { Template = new(typeof(PlainHostWindow)) { VisualTree = new(typeof(ViewModelRoutedViewHost), "NavigationFrame") } };
        _ = window.ApplyTemplate();

        var frame = NavigationWindowHosting.FindFrame(window);
        window.Close();

        await Assert.That(frame).IsNotNull();
    }

    /// <summary>Verifies a control without the part has no frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindFrame_NoPart_ReturnsNull()
    {
        var untemplated = new PlainHostWindow { Template = null };
        var other = new PlainHostWindow { Template = new(typeof(PlainHostWindow)) { VisualTree = new(typeof(Grid)) } };
        _ = other.ApplyTemplate();

        var none = NavigationWindowHosting.FindFrame(untemplated);
        var missing = NavigationWindowHosting.FindFrame(other);
        untemplated.Close();
        other.Close();

        await Assert.That(none).IsNull();
        await Assert.That(missing).IsNull();
    }

    /// <summary>Verifies an unnamed window registers its frame under a generated name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_UnnamedWindow_RegistersUnderAGeneratedName()
    {
        var window = new PlainHostWindow();
        using var frame = new ViewModelRoutedViewHost();
        NavigationHostNameState state = default;

        NavigationWindowHosting.Register(window, frame, ref state);
        var registered = HostOwner.IsRegistered(frame.HostName);
        window.Close();

        await Assert.That(frame.HostName).StartsWith("__crisscross_navhost_NavigationWindow_");
        await Assert.That(state).IsEqualTo(new(frame.HostName, true));
        await Assert.That(registered).IsTrue();
    }
}

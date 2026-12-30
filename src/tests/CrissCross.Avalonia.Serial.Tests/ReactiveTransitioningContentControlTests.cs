// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.VisualTree;
using TextBlock = Avalonia.Controls.TextBlock;
using Window = Avalonia.Controls.Window;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the transitions between contents, and the styles that lay the control out.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ReactiveTransitioningContentControlTests
{
    /// <summary>The longest time to wait for a transition to finish.</summary>
    private static readonly TimeSpan TransitionTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks the newest content is the one left showing when content changes quickly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QuickContentChanges_ShowTheNewestContent()
    {
        var initial = new TextBlock { Text = "Initial content" };
        var latest = new TextBlock { Text = "Latest content" };
        var control = new ReactiveTransitioningContentControl { Content = initial };
        var window = new Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(TopLevel.GetTopLevel(initial)).IsSameReferenceAs(window);
            control.Content = new TextBlock { Text = "Intermediate content" };
            control.Content = latest;
            await Assert.That(() => TopLevel.GetTopLevel(initial)).WaitsFor(static level => level.IsNull(), TransitionTimeout);
            window.UpdateLayout();
            await Assert.That(TopLevel.GetTopLevel(latest)).IsSameReferenceAs(window);
            await Assert.That(latest.IsEffectivelyVisible).IsTrue();
            control.Content = new TextBlock { Text = "Replaced while closing" };
        }
        finally
        {
            control.Dispose();
            window.Close();
        }

        await Assert.That(control.IsDisposed).IsTrue();
    }

    /// <summary>Checks a control that is not in a window still takes new content until it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentOutsideAWindow_CanBeChanged()
    {
        var control = new ReactiveTransitioningContentControl { Content = "before" };
        control.Content = "after";
        await Assert.That(control.Content).IsEqualTo("after");
        await Assert.That(control.IsDisposed).IsFalse();
        control.Dispose();
        await Assert.That(control.IsDisposed).IsTrue();
    }

    /// <summary>Checks releasing only unmanaged resources leaves the control usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleasingOnlyUnmanagedResources_DisposesNothing()
    {
        using var control = new OpenTransitionControl();

        control.Release(disposing: false);

        await Assert.That(control.IsDisposed).IsFalse();
    }

    /// <summary>Checks only the two named presenters of the template are accepted.</summary>
    /// <param name="name">The presenter name.</param>
    /// <param name="isAccepted">Whether the control takes the presenter.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("PART_ContentPresenter", true)]
    [Arguments("PART_ContentPresenter2", true)]
    [Arguments("PART_Other", false)]
    public async Task TemplatePresenters_AreAcceptedByName(string name, bool isAccepted)
    {
        using var control = new OpenTransitionControl();

        await Assert.That(control.Register(new() { Name = name })).IsEqualTo(isAccepted);
    }

    /// <summary>Checks new content starts invisible and fades to fully visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewContent_FadesIn()
    {
        var latest = new TextBlock { Text = "Faded in" };
        using var control = new ReactiveTransitioningContentControl { Content = "before" };
        using var host = new ControlHost(control);

        control.Content = latest;
        host.Window.UpdateLayout();
        var presenter = (ContentPresenter)latest.GetVisualParent()!;
        await Assert.That(presenter.Opacity).IsEqualTo(0D);

        await Assert.That(() => presenter.Opacity).WaitsFor(static opacity => opacity.IsEqualTo(1D), TransitionTimeout);
    }

    /// <summary>Checks the style files of the package load by their own address.</summary>
    /// <param name="file">The style file.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Index.axaml")]
    [Arguments("ReactiveTransitioningContentControl.axaml")]
    public async Task StyleFiles_LoadByAddress(string file)
    {
        var assembly = typeof(ReactiveTransitioningContentControl).Assembly.GetName().Name;

        Uri address = new($"avares://{assembly}/Themes/{file}");

        var loaded = AvaloniaXamlLoader.Load(address);

        await Assert.That(((Styles)loaded).Count).IsEqualTo(1);
    }
}

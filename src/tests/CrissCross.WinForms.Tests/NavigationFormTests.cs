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
    /// <summary>The initial client width.</summary>
    private const int DefaultWidth = 800;

    /// <summary>The initial client height.</summary>
    private const int DefaultHeight = 450;

    /// <summary>Verifies a new form and its frame agree on their defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_FrameMatchesFormDefaults()
    {
        using var form = new NavigationForm();

        var state = new FormDefaults(
            form.NavigateBackIsEnabled,
            form.NavigationFrame.NavigateBackIsEnabled,
            form.NavigationFrameDock,
            form.NavigationFrame.Dock,
            form.HostName,
            form.Text,
            form.ClientSize.Width,
            form.ClientSize.Height);

        await Assert.That(state.NavigateBackIsEnabled).IsTrue();
        await Assert.That(state.FrameEnabled).IsTrue();
        await Assert.That(state.NavigationFrameDock).IsEqualTo(DockStyle.Fill);
        await Assert.That(state.FrameDock).IsEqualTo(DockStyle.Fill);
        await Assert.That(state.HostName).IsEqualTo(string.Empty);
        await Assert.That(state.Text).IsEqualTo(nameof(NavigationForm));
        await Assert.That(state.Width).IsEqualTo(DefaultWidth);
        await Assert.That(state.Height).IsEqualTo(DefaultHeight);
    }

    /// <summary>Verifies the untyped view model setter rejects another type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_OfAnotherType_IsRejected() =>
        await Assert.That(static () =>
        {
            using var form = new NavigationForm<FirstViewModel>();
            ((IViewFor)form).ViewModel = new SecondViewModel();
        }).Throws<InvalidCastException>();
}

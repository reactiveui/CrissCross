// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using ThemedUserControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
using TypedBase = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationUserControlStatePropertyTests.TypedModel>;
#else
using ThemedUserControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
using TypedBase = CrissCross.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationUserControlStatePropertyTests.TypedModel>;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a navigation user control remembers the latest host name set on it.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("NavigationUserControlStatePropertyTests")]
public sealed class NavigationUserControlStatePropertyTests
{
    /// <summary>Checks the host name is the latest one given, and the control name after a blank one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_IsTheLatestSetOrTheName() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)string.Empty), Gen.Const((string?)" "), Gen.String)
            .Array.Sample(
                static names =>
                {
                    const string Name = "control";
                    using var control = new ThemedUserControl { Name = Name };
                    foreach (var name in names)
                    {
                        control.HostName = name;
                        if (control.HostName != (string.IsNullOrWhiteSpace(name) ? Name : name))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1)).ThrowsNothing();

    /// <summary>A typed navigation control keeps its names, its model and its frame in step, and disposes once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_NavigateBackIsEnabled_AndViewModel_ReachTheTypedControlsFrame()
    {
        var control = new TypedControl { Name = "typed" };
        var unnamed = control.HostName;
        var model = new TypedModel();
        using ControlHost host = new(control);
        control.ViewModel = model;
        control.NavigateBackIsEnabled = false;
        var frame = control.NavigationFrame!;
        var isBackEnabled = frame.NavigateBackIsEnabled;
        var canGoBack = control.CanNavigateBack;
        control.Content = "page";
        var shown = frame.Content;
        control.HostName = "renamed";
        var renamed = control.HostName;
        var bound = control.BindingRoot;
        var navigationName = ((IUseNavigation)control).Name;
        control.Dispose();
        control.Dispose();
        _ = host.Detach(control);
        _ = host.Attach(control);

        await Assert.That(navigationName).IsEqualTo(renamed);
        await Assert.That(control.CanNavigateBack).IsNull();

        await Assert.That(unnamed).IsEqualTo("typed");
        await Assert.That(bound).IsSameReferenceAs(model);
        await Assert.That(isBackEnabled).IsFalse();
        await Assert.That(canGoBack).IsNotNull();
        await Assert.That(shown).IsEqualTo("page");
        await Assert.That(renamed).IsNotNull();
        await Assert.That(control.NavigationFrame).IsNull();
    }

    /// <summary>A model for the typed control.</summary>
    public sealed class TypedModel : RxObject;

    /// <summary>A typed navigation control.</summary>
    private sealed class TypedControl : TypedBase;
}

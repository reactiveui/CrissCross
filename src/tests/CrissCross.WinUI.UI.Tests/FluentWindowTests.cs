// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the title bar of a fluent window.</summary>
public sealed class FluentWindowTests
{
    /// <summary>How long a window may take to load.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(2);

    /// <summary>Neither value of the property shows the title bar of Windows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ExtendsContentIntoTitleBar_NeverShowsTheTitleBarOfWindows()
    {
        var seen = string.Empty;
        var window = OpenedWindows.Track(new FluentWindow());
        seen = Describe(window);
        window.ExtendsContentIntoTitleBar = true;
        seen += Describe(window);
        window.ExtendsContentIntoTitleBar = false;
        seen += Describe(window);
        window.Close();
        _ = Task.CompletedTask;

        await Assert.That(seen).IsEqualTo("False/True/Collapsed;True/True/Collapsed;False/True/Collapsed;");
    }

    /// <summary>A loaded window refuses a material while the property is false.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WindowBackdropType_WithoutExtendsContentIntoTitleBar_IsRefused()
    {
        Exception? error = null;
        var window = OpenedWindows.Track(new FluentWindow());
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.Chrome.Element.Loaded += (_, _) => _ = loaded.TrySetResult();
        window.Activate();
        await loaded.Task.WaitAsync(LoadTimeout);
        try
        {
            window.WindowBackdropType = WindowBackdropType.Mica;
        }
        catch (InvalidOperationException exception)
        {
            error = exception;
        }

        window.Close();

        await Assert.That(error).IsNotNull();
    }

    /// <summary>A new window has the size that fluent windows start with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_GivesTheDefaultSize()
    {
        var window = OpenedWindows.Track(new FluentWindow());
        var seen = $"{window.Width} {window.Height} {window.MinWidth} {window.MinHeight}";
        window.Close();

        await Assert.That(seen).IsEqualTo("970 600 518 320");
    }

    /// <summary>A material that is set before the window is activated is applied when it loads, and can change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WindowBackdropType_SetBeforeActivation_AppliesOnLoadAndCanChange()
    {
        var window = OpenedWindows.Track(new FluentWindow { ExtendsContentIntoTitleBar = true, WindowBackdropType = WindowBackdropType.Acrylic });
        var before = window.SystemBackdrop is null;
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.Chrome.Element.Loaded += (_, _) => _ = loaded.TrySetResult();
        window.Activate();
        await loaded.Task.WaitAsync(LoadTimeout);
        var applied = window.SystemBackdrop is Microsoft.UI.Xaml.Media.DesktopAcrylicBackdrop;
        window.WindowBackdropType = WindowBackdropType.None;
        var removed = window.SystemBackdrop is null;
        window.Close();

        // A machine without the material, and a high contrast theme, show none.
        var expected = WindowBackdrop.IsSupported(WindowBackdropType.Acrylic)
            && ApplicationThemeManager.GetAppTheme() != ApplicationTheme.HighContrast;

        await Assert.That($"{before} {applied} {removed}").IsEqualTo($"True {expected} True");
    }

    /// <summary>Describes what the property says and what the window does.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The property, the value of the WinUI window and the height of the title bar.</returns>
    private static string Describe(FluentWindow window)
    {
        Microsoft.UI.Xaml.Window native = window;
        return $"{window.ExtendsContentIntoTitleBar}/{native.ExtendsContentIntoTitleBar}/{window.AppWindow.TitleBar.PreferredHeightOption};";
    }
}

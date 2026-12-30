// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
#if REACTIVE_SHIM
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using ReactiveUI.Avalonia.Reactive;
#else
using ReactiveUI.Avalonia;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>The headless application of the plot tests, and pictures of its windows.</summary>
public static class PlotTestApp
{
    /// <summary>Saves a rendered window for native control visual verification.</summary>
    /// <param name="window">The displayed window.</param>
    /// <param name="name">The snapshot filename.</param>
    public static void SaveSnapshot(Window window, string name)
    {
        using var bitmap = new RenderTargetBitmap(new((int)window.Bounds.Width, (int)window.Bounds.Height));
        bitmap.Render(window);
        var directory = Path.Combine(AppContext.BaseDirectory, "artifacts", "visuals");
        _ = Directory.CreateDirectory(directory);
        bitmap.Save(Path.Combine(directory, name), new PngBitmapEncoderOptions());
    }

    /// <summary>Creates the headless application used by the test session.</summary>
    /// <returns>The configured application builder.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static AppBuilder BuildAvaloniaApp() =>
#if REACTIVELIST_REACTIVE
        AppBuilder.Configure<Application>()
        .AfterSetup(static builder =>
        {
            var application = builder.Instance!;
            application.Styles.Add(new FluentTheme());
            Uri themeUri = new("avares://CrissCross.Avalonia.UI.Reactive/Themes/Index.axaml");
            application.Styles.Add(new StyleInclude(themeUri) { Source = themeUri });
        })
#else
        AppBuilder.Configure<Example.App>()
#endif
        .UseHeadless(new() { UseHeadlessDrawing = false })
        .UseSkia()
        .UseReactiveUI(static _ => { });
}

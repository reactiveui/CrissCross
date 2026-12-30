// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the fluent windows share.</summary>
internal static class FluentWindows
{
    /// <summary>The initial width in effective pixels.</summary>
    private const double Width = 970;

    /// <summary>The initial height in effective pixels.</summary>
    private const double Height = 600;

    /// <summary>The initial smallest width in effective pixels.</summary>
    private const double MinWidth = 518;

    /// <summary>The initial smallest height in effective pixels.</summary>
    private const double MinHeight = 320;

    /// <summary>Gives a new window its size.</summary>
    /// <param name="frame">The frame of the window.</param>
    internal static void SetDefaultSize(WindowFrame frame)
    {
        frame.MinWidth = MinWidth;
        frame.MinHeight = MinHeight;
        frame.Width = Width;
        frame.Height = Height;
    }

    /// <summary>Applies new corners once the content is shown.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isLoaded">Whether the content is shown.</param>
    /// <param name="preference">The corners.</param>
    internal static void ApplyCorners(Microsoft.UI.Xaml.Window window, bool isLoaded, WindowCornerPreference preference)
    {
        if (!isLoaded)
        {
            return;
        }

        _ = WindowBackdrop.ApplyCornerPreference(window, preference);
    }

    /// <summary>Applies a new backdrop material once the content is shown.</summary>
    /// <param name="window">The window.</param>
    /// <param name="chrome">The control at the root of the window.</param>
    /// <param name="isLoaded">Whether the content is shown.</param>
    /// <param name="extendsContent">Whether the content reaches into the title bar.</param>
    /// <param name="backdrop">The material.</param>
    /// <exception cref="InvalidOperationException">A material is asked for while the content stays below the title bar.</exception>
    internal static void ApplyBackdrop(
        Microsoft.UI.Xaml.Window window,
        Microsoft.UI.Xaml.Controls.ContentControl chrome,
        bool isLoaded,
        bool extendsContent,
        WindowBackdropType backdrop)
    {
        if (!isLoaded)
        {
            return;
        }

        if (backdrop == WindowBackdropType.None || ApplicationThemeManager.GetAppTheme() == ApplicationTheme.HighContrast)
        {
            _ = WindowBackdrop.RemoveBackdrop(window);
            chrome.ClearValue(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty);
            return;
        }

        if (!extendsContent)
        {
            throw new InvalidOperationException(
                $"Cannot apply backdrop effect if {nameof(IFluentWindow.ExtendsContentIntoTitleBar)} is false.");
        }

        ShowBackdrop(window, backdrop, WindowBackdrop.IsSupported(backdrop));
    }

    /// <summary>Shows a material behind the content, if this version of Windows can draw it.</summary>
    /// <param name="window">The window.</param>
    /// <param name="backdrop">The material.</param>
    /// <param name="isSupported">Whether Windows can draw the material.</param>
    internal static void ShowBackdrop(Microsoft.UI.Xaml.Window window, WindowBackdropType backdrop, bool isSupported)
    {
        // The background stays when nothing would be drawn in its place.
        if (!isSupported || !WindowBackdrop.RemoveBackground(window))
        {
            return;
        }

        _ = WindowBackdrop.ApplyBackdrop(window, backdrop);
    }
}

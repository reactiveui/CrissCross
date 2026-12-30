// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Windows.Graphics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Tells Windows which parts of a title bar are buttons, and which receive ordinary input.</summary>
internal sealed class TitleBarRegions
{
    /// <summary>The title bar.</summary>
    private readonly FrameworkElement _owner;

    /// <summary>Runs when the maximize area is clicked. Its argument tells whether the window was maximized before.</summary>
    private readonly Action<bool>? _maximizeClicked;

    /// <summary>The areas that receive ordinary input.</summary>
    private readonly List<RectInt32> _interactive = [];

    /// <summary>The values that change.</summary>
    private TitleBarRegionsState _state = new() { AppliedInteractive = [] };

    /// <summary>Initializes a new instance of the <see cref="TitleBarRegions"/> class.</summary>
    /// <param name="owner">The title bar.</param>
    /// <param name="maximizeClicked">Runs when the maximize area is clicked, or null when the title bar has none.</param>
    internal TitleBarRegions(FrameworkElement owner, Action<bool>? maximizeClicked)
    {
        _owner = owner;
        _maximizeClicked = maximizeClicked;
    }

    /// <summary>Starts setting the areas of a window.</summary>
    /// <param name="window">The frame of the window.</param>
    internal void Attach(AppWindow window)
    {
        Detach();
        _state = _state with { Window = window };
        var source = InputNonClientPointerSource.GetForWindowId(window.Id);
        _state = _state with { Source = source };
        _state.Source.PointerEntered += OnPointerEntered;
        _state.Source.PointerExited += OnPointerExited;
        _state.Source.PointerPressed += OnPointerPressed;
        _state.Source.PointerReleased += OnPointerReleased;
        window.Destroying += OnWindowDestroying;
    }

    /// <summary>Stops listening. The areas are set again by the next <see cref="Attach"/>.</summary>
    internal void Detach()
    {
        if (_state.Source is null)
        {
            return;
        }

        _state.Source.PointerEntered -= OnPointerEntered;
        _state.Source.PointerExited -= OnPointerExited;
        _state.Source.PointerPressed -= OnPointerPressed;
        _state.Source.PointerReleased -= OnPointerReleased;
        _state = _state with { Source = null };

        // Attach sets the window before the source, so there is one here.
        _state.Window!.Destroying -= OnWindowDestroying;
        _state = _state with { Window = null, AppliedInteractive = [], Applied = default, WasMaximized = null };
    }

    /// <summary>Starts a new set of areas.</summary>
    internal void Begin()
    {
        _interactive.Clear();
        _state = _state with { Maximize = default, Icon = default };
    }

    /// <summary>Lets an element receive ordinary input.</summary>
    /// <param name="element">The element. A missing or hidden element is ignored.</param>
    internal void AddInteractive(FrameworkElement? element)
    {
        var area = GetArea(element);
        if (area == default)
        {
            return;
        }

        _interactive.Add(area);
    }

    /// <summary>Makes Windows treat a button as the maximize button, which offers snap layouts.</summary>
    /// <param name="button">The button, if the template has it.</param>
    internal void SetMaximize(TitleBarButton? button)
    {
        _state = _state with { MaximizeButton = button };
        var area = GetArea(button);
        _state = _state with { Maximize = area };
    }

    /// <summary>Sets the element that acts as the window icon.</summary>
    /// <param name="element">The icon element, or null for none.</param>
    internal void SetIcon(FrameworkElement? element)
    {
        var area = GetArea(element);
        _state = _state with { Icon = area };
    }

    /// <summary>Sends the areas to Windows if they changed.</summary>
    /// <param name="setsCaption">Whether to make the whole title bar move the window too.</param>
    internal void Commit(bool setsCaption)
    {
        if (_state.Source is null)
        {
            return;
        }

        if (!_interactive.SequenceEqual(_state.AppliedInteractive))
        {
            _state = _state with { AppliedInteractive = [.. _interactive] };
            _state.Source.SetRegionRects(NonClientRegionKind.Passthrough, _state.AppliedInteractive);
        }

        var caption = setsCaption ? GetArea(_owner) : default;
        CaptionAreas areas = new(_state.Maximize, _state.Icon, caption);
        if (areas == _state.Applied)
        {
            return;
        }

        _state = _state with { Applied = areas };
        SetRegion(_state.Source, NonClientRegionKind.Maximize, areas.Maximize);
        SetRegion(_state.Source, NonClientRegionKind.Icon, areas.Icon);
        if (!setsCaption)
        {
            return;
        }

        SetRegion(_state.Source, NonClientRegionKind.Caption, areas.Caption);
    }

    /// <summary>Sets or clears one area.</summary>
    /// <param name="source">Receives the area.</param>
    /// <param name="kind">The meaning of the area.</param>
    /// <param name="area">The area, or an empty one to clear it.</param>
    private static void SetRegion(InputNonClientPointerSource source, NonClientRegionKind kind, RectInt32 area)
    {
        if (area == default)
        {
            source.ClearRegionRects(kind);
            return;
        }

        source.SetRegionRects(kind, [area]);
    }

    /// <summary>Gets the area of an element in the window.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The area in physical pixels, or an empty area for an element that is not visible.</returns>
    private static RectInt32 GetArea(FrameworkElement? element)
    {
        if (element is not { IsLoaded: true, ActualWidth: > 0, ActualHeight: > 0, XamlRoot: { } root }
            || element.Visibility != Visibility.Visible)
        {
            return default;
        }

        var bounds = element.TransformToVisual(null).TransformBounds(new(0, 0, element.ActualWidth, element.ActualHeight));
        return WindowPlacement.ToPixels(bounds, root.RasterizationScale);
    }

    /// <summary>Stops using the window before it is gone. The title bar can still get a layout pass after that.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">The event has no data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnWindowDestroying(AppWindow sender, object args) => Detach();

    /// <summary>Forwards the pointer entering a region.</summary>
    /// <param name="sender">The pointer source.</param>
    /// <param name="args">The event data.</param>
    [ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnPointerEntered(InputNonClientPointerSource sender, NonClientPointerEventArgs args) =>
        TitleBarPointer.Entered(in _state, args.RegionKind);

    /// <summary>Forwards the pointer leaving a region.</summary>
    /// <param name="sender">The pointer source.</param>
    /// <param name="args">The event data.</param>
    [ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnPointerExited(InputNonClientPointerSource sender, NonClientPointerEventArgs args) =>
        _state = TitleBarPointer.Exited(in _state, args.RegionKind);

    /// <summary>Forwards the press of a region.</summary>
    /// <param name="sender">The pointer source.</param>
    /// <param name="args">The event data.</param>
    [ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnPointerPressed(InputNonClientPointerSource sender, NonClientPointerEventArgs args) =>
        _state = TitleBarPointer.Pressed(in _state, args.RegionKind, WindowLocator.IsMaximized(_state.Window));

    /// <summary>Forwards the release of a region and reports a click later.</summary>
    /// <param name="sender">The pointer source.</param>
    /// <param name="args">The event data.</param>
    [ExcludeFromCodeCoverage]
    private void OnPointerReleased(InputNonClientPointerSource sender, NonClientPointerEventArgs args)
    {
        _state = TitleBarPointer.Released(in _state, args.RegionKind, out var clicked);
        _ = TitleBarPointer.Report(_owner.DispatcherQueue, _maximizeClicked, clicked);
    }
}

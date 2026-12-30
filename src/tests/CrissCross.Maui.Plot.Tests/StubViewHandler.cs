// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>A view handler with no platform view. Giving it to a control raises the control's handler change.</summary>
internal sealed class StubViewHandler : IViewHandler
{
    /// <inheritdoc/>
    public object? PlatformView => null;

    /// <inheritdoc/>
    public object? ContainerView => null;

    /// <inheritdoc/>
    public bool HasContainer { get; set; }

    /// <inheritdoc/>
    public IMauiContext? MauiContext { get; private set; }

    /// <inheritdoc/>
    public IView? VirtualView { get; private set; }

    /// <inheritdoc/>
    IElement? IElementHandler.VirtualView => VirtualView;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetMauiContext(IMauiContext mauiContext) => MauiContext = mauiContext;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetVirtualView(IElement view) => VirtualView = view as IView;

    /// <inheritdoc/>
    public void UpdateValue(string property)
    {
    }

    /// <inheritdoc/>
    public void Invoke(string command, object? args)
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DisconnectHandler() => VirtualView = null;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Size GetDesiredSize(double widthConstraint, double heightConstraint) => Size.Zero;

    /// <inheritdoc/>
    public void PlatformArrange(Rect frame)
    {
    }
}

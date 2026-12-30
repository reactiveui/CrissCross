// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A site that reports design mode.</summary>
/// <param name="component">The sited component.</param>
internal sealed class DesignModeSite(IComponent component) : ISite
{
    /// <inheritdoc/>
    public IComponent Component { get; } = component;

    /// <inheritdoc/>
    public IContainer? Container => null;

    /// <inheritdoc/>
    public bool DesignMode => true;

    /// <inheritdoc/>
    public string? Name { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? GetService(Type serviceType) => null;
}

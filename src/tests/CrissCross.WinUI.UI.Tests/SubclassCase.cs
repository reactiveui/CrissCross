// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A library control and a subclass of it, each made when the test runs.</summary>
/// <param name="Name">The name of the control.</param>
/// <param name="Direct">Makes the control.</param>
/// <param name="Derived">Makes the subclass.</param>
[System.Diagnostics.DebuggerDisplay("{Name,nq}")]
public readonly record struct SubclassCase(string Name, Func<FrameworkElement> Direct, Func<FrameworkElement> Derived)
{
    /// <inheritdoc/>
    public override string ToString() => Name;
}

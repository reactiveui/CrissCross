// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A typed form whose load event the tests can raise.</summary>
/// <typeparam name="TViewModel">The view model type.</typeparam>
internal sealed class TestForm<TViewModel> : NavigationForm<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Raises the load event.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseLoad() => OnLoad(EventArgs.Empty);
}

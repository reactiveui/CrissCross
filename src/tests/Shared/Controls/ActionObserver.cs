// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>An observer that passes each value on, without depending on either reactive library.</summary>
/// <typeparam name="T">The value type.</typeparam>
/// <param name="next">What to do with each value.</param>
internal sealed class ActionObserver<T>(Action<T> next) : IObserver<T>
{
    /// <inheritdoc/>
    public void OnCompleted()
    {
    }

    /// <inheritdoc/>
    public void OnError(Exception error)
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OnNext(T value) => next(value);
}

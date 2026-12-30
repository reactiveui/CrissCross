// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Calls the current listener of a list, which may have none.</summary>
internal static class ListenerListMixins
{
    /// <summary>Calls the current listener that is told a value.</summary>
    /// <typeparam name="TValue">The value told.</typeparam>
    /// <param name="listeners">The listeners.</param>
    extension<TValue>(ListenerList<Action<TValue>> listeners)
    {
        /// <summary>Tells the current listener, if there is one, a value.</summary>
        /// <param name="value">The value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Tell(TValue value) => listeners.Current?.Invoke(value);
    }

    /// <summary>Calls the current listener that is only told.</summary>
    /// <param name="listeners">The listeners.</param>
    extension(ListenerList<Action> listeners)
    {
        /// <summary>Tells the current listener, if there is one.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Tell() => listeners.Current?.Invoke();
    }

    /// <summary>Calls the current listener that is asked for an object.</summary>
    /// <typeparam name="TResult">The object asked for.</typeparam>
    /// <param name="listeners">The listeners.</param>
    extension<TResult>(ListenerList<Func<TResult>> listeners)
        where TResult : class
    {
        /// <summary>Asks the current listener for an object.</summary>
        /// <returns>The answer, or null when nothing is listening.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal TResult? Ask() => listeners.Current?.Invoke();
    }

    /// <summary>Calls the current listener of a yes or no question.</summary>
    /// <param name="listeners">The listeners.</param>
    extension(ListenerList<Func<bool>> listeners)
    {
        /// <summary>Asks the current listener a yes or no question.</summary>
        /// <returns>The answer, or null when nothing is listening.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool? AskFlag() => listeners.Current?.Invoke();
    }
}

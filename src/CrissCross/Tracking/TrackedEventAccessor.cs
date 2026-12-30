// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Subscribes to an event without reflection.</summary>
/// <param name="Name">The event name.</param>
/// <param name="Subscribe">Runs the action when the object raises the event, until the result is disposed.</param>
[System.Diagnostics.DebuggerDisplay("TrackedEventAccessor: {Name}")]
public sealed record TrackedEventAccessor(string Name, Func<object, Action, IDisposable> Subscribe)
{
    /// <summary>Describes an event with a typed delegate, for code that configures tracking without reflection.</summary>
    /// <typeparam name="TTarget">The type that raises the event.</typeparam>
    /// <param name="name">The event name.</param>
    /// <param name="subscribe">Runs the action when the object raises the event, until the result is disposed.</param>
    /// <returns>The accessor.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or white space.</exception>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static TrackedEventAccessor Create<TTarget>(string name, Func<TTarget, Action, IDisposable> subscribe)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(name);
        ArgumentExceptionHelper.ThrowIfNull(subscribe);
        return new(name, (target, action) => subscribe((TTarget)target, action));
    }
}

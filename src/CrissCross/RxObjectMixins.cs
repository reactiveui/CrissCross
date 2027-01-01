// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if !REACTIVE_SHIM
using ReactiveUI;
#endif

using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVE_SHIM
using UnitReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Reactive.Unit>;
#else
using UnitReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<ReactiveUI.Primitives.RxVoid>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides build and observable collection helpers.</summary>
public static class RxObjectMixins
{
    /// <summary>Signals when dependency registration has completed.</summary>
    private static readonly UnitReplaySignal _buildCompleteSubject = new(1);

    /// <summary>Provides build-completion helpers for build-aware objects.</summary>
    /// <param name="target">The build-aware object.</param>
    extension(IAmBuilt target)
    {
        /// <summary>Runs an action when the IOC container build has completed.</summary>
        /// <param name="action">The action.</param>
        public void BuildComplete(Action action)
        {
            ArgumentExceptionHelper.ThrowIfNull(target);
            ArgumentExceptionHelper.ThrowIfNull(action);
            _ = _buildCompleteSubject.Subscribe(unused => action());
        }

        /// <summary>Subscribes to IOC build completion and returns an IDisposable to unsubscribe.</summary>
        /// <param name="action">The action.</param>
        /// <returns>The subscription.</returns>
        public IDisposable BuildCompleteDisposable(Action action)
        {
            ArgumentExceptionHelper.ThrowIfNull(target);
            ArgumentExceptionHelper.ThrowIfNull(action);
            return _buildCompleteSubject.Subscribe(unused => action());
        }
    }

    /// <summary>Provides build-completion setup for the dependency resolver.</summary>
    /// <param name="resolver">The dependency resolver.</param>
    extension(IMutableDependencyResolver resolver)
    {
        /// <summary>Marks IOC registration as complete.</summary>
        public void SetupComplete()
        {
            ArgumentExceptionHelper.ThrowIfNull(resolver);
            _buildCompleteSubject.OnNext(Unit.Default);
        }
    }

    /// <summary>Provides matching helpers for observable lists of observables.</summary>
    /// <typeparam name="T">The observed value type.</typeparam>
    /// <param name="sourceList">The observable list of observable values.</param>
    extension<T>(IObservable<IEnumerable<IObservable<T>>> sourceList)
    {
        /// <summary>Returns true when any observable in the current list matches the predicate.</summary>
        /// <param name="predicate">The predicate.</param>
        /// <returns>An observable boolean result.</returns>
        public IObservable<bool> AnyMatch(Func<T, bool> predicate)
        {
            ArgumentExceptionHelper.ThrowIfNull(sourceList);
            ArgumentExceptionHelper.ThrowIfNull(predicate);

            return Observable.Create<bool>(observer =>
            {
                var disposable = new CompositeDisposable();
                var innerSubscriptions = new SerialDisposable();
                var valuesByObservable = new Dictionary<IObservable<T>, T>();
                var lastResult = false;
                var first = true;
                var subscribing = false;

                void Publish(bool result)
                {
                    // A list is only answered once all of it is subscribed.
                    if (subscribing || (!first && result == lastResult))
                    {
                        return;
                    }

                    first = false;
                    lastResult = result;
                    observer.OnNext(result);
                }

                _ = sourceList
                    .Subscribe(items =>
                    {
                        if (items is null)
                        {
                            return;
                        }

                        var currentInnerSubscriptions = new CompositeDisposable();
                        innerSubscriptions.Disposable = currentInnerSubscriptions;
                        valuesByObservable.Clear();

                        subscribing = true;
                        foreach (var itemObservable in items)
                        {
                            _ = itemObservable
                                .Subscribe(value =>
                                {
                                    valuesByObservable[itemObservable] = value;
                                    Publish(HasMatch(valuesByObservable, predicate));
                                })
                                .DisposeWith(currentInnerSubscriptions);
                        }

                        subscribing = false;
                        Publish(HasMatch(valuesByObservable, predicate));
                    })
                    .DisposeWith(disposable);

                disposable.Add(innerSubscriptions);
                return disposable;
            });
        }
    }

    /// <summary>Provides projection helpers for observable lists.</summary>
    /// <typeparam name="T">The source item type.</typeparam>
    /// <param name="source">The observable sequence of source items.</param>
    extension<T>(IObservable<IEnumerable<T>> source)
        where T : ReactiveObject
    {
        /// <summary>Converts items into the observables that a function selects.</summary>
        /// <typeparam name="TResult">The type each observable produces.</typeparam>
        /// <param name="predicate">Gets an item's observable, such as <c>item => item.WhenAnyValue(x => x.Name)</c>.</param>
        /// <returns>An observable of the selected observables.</returns>
        public IObservable<IEnumerable<IObservable<TResult>>> ToListOfObservables<TResult>(
            Func<T, IObservable<TResult>> predicate)
        {
            ArgumentExceptionHelper.ThrowIfNull(source);
            ArgumentExceptionHelper.ThrowIfNull(predicate);

            return Observable.Create<IEnumerable<IObservable<TResult>>>(observer =>
                source.Subscribe(items =>
                {
                    if (items is null)
                    {
                        return;
                    }

                    // A new list each time, so that one already published does not change.
                    var result = new List<IObservable<TResult>>();
                    foreach (var item in items)
                    {
                        result.Add(predicate(item));
                    }

                    observer.OnNext(result);
                }));
        }
    }

    /// <summary>Gets whether any value matches.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="values">The values, by key.</param>
    /// <param name="predicate">The test.</param>
    /// <returns>Whether one of them passes.</returns>
    internal static bool HasMatch<TKey, TValue>(Dictionary<TKey, TValue> values, Func<TValue, bool> predicate)
        where TKey : notnull
    {
        // The dictionary's own enumerator is a struct, so asking on each change of an item makes nothing.
        foreach (var value in values.Values)
        {
            if (predicate(value))
            {
                return true;
            }
        }

        return false;
    }
}

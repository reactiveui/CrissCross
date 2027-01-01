// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Resolves a view model and its view again for each subscription, before the subscription returns.</summary>
/// <param name="navigator">The navigator that resolves the pair.</param>
/// <param name="sourceKind">Whether the key names a view model or a view.</param>
/// <param name="key">The registered type.</param>
/// <param name="supplied">The view model or view to use, or <see langword="null"/> to create it.</param>
/// <param name="options">The request options.</param>
internal sealed class NavigationResolutionSignal(
    BidirectionalNavigator navigator,
    NavigationSourceKind sourceKind,
    Type key,
    object? supplied,
    NavigationRequestOptions options) : IObservable<NavigationResolution>
{
    /// <summary>Resolves the pair and sends it, or sends the error that stopped it.</summary>
    /// <param name="observer">The observer.</param>
    /// <returns>A disposable with nothing to release, because the observer has already completed.</returns>
    public IDisposable Subscribe(IObserver<NavigationResolution> observer)
    {
        ArgumentExceptionHelper.ThrowIfNull(observer);

        NavigationResolution resolution;
        try
        {
            resolution = navigator.Resolve(sourceKind, key, supplied, options);
        }
        catch (Exception error)
        {
            observer.OnError(error);
            return Disposable.Empty;
        }

        observer.OnNext(resolution);
        observer.OnCompleted();
        return Disposable.Empty;
    }
}

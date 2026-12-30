// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public sealed partial class TrackingConfiguration<T>
{
    /// <summary>The underlying configuration that stores the tracking options.</summary>
    private readonly TrackingConfiguration _inner;

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration{T}"/> class.</summary>
    /// <param name="inner">The underlying configuration to wrap.</param>
    internal TrackingConfiguration(TrackingConfiguration inner) => _inner = inner;

    /// <inheritdoc/>
    public Tracker? Tracker => _inner.Tracker;

    /// <inheritdoc/>
    public List<Trigger> PersistTriggers => _inner.PersistTriggers;

    /// <inheritdoc/>
    public Trigger? StopTrackingTrigger
    {
        get => _inner.StopTrackingTrigger;
        set => _inner.StopTrackingTrigger = value;
    }

    /// <inheritdoc/>
    public Type? TargetType => _inner.TargetType;

    /// <inheritdoc/>
    public Dictionary<string, TrackedPropertyInfo> TrackedProperties => _inner.TrackedProperties;

    /// <summary>Registers an action to run before restoring a stored property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being restored.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenApplyingProperty(Action<T, PropertyOperationData> action)
    {
        _ = _inner.WhenApplyingProperty((obj, prop) => action((T)obj, prop));
        return this;
    }

    /// <summary>Registers an action to run after applying stored settings or defaults.</summary>
    /// <param name="action">Receives the tracked object after its settings are applied.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenAppliedState(Action<T> action)
    {
        _ = _inner.WhenAppliedState(obj => action((T)obj));
        return this;
    }

    /// <summary>Registers an action to run before saving a property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being saved.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenPersistingProperty(Action<T, PropertyOperationData> action)
    {
        _ = _inner.WhenPersistingProperty((obj, prop) => action((T)obj, prop));
        return this;
    }

    /// <summary>Registers an action to run after saving a tracked object's settings.</summary>
    /// <param name="action">Receives the tracked object after its settings are saved.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenPersisted(Action<T> action)
    {
        _ = _inner.WhenPersisted(obj => action((T)obj));
        return this;
    }

    /// <summary>Sets the function that identifies a tracked object. The storage key also includes its type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Id(Func<T, string> idFunc) => Id(idFunc, null, true);

    /// <summary>Sets the instance identifier and namespace. The storage key also includes the object's type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Id(Func<T, string> idFunc, object? @namespace) => Id(idFunc, @namespace, true);

    /// <summary>Configures how to build the storage key for a tracked object.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <param name="includeType">Whether to prefix the key with the object's runtime type.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Id(Func<T, string> idFunc, object? @namespace, bool includeType)
    {
        _ = _inner.Id(t => idFunc((T)t), @namespace, includeType);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc)
    {
        _ = _inner.Id(idFunc);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc, object? @namespace)
    {
        _ = _inner.Id(idFunc, @namespace);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc, object? @namespace, bool includeType)
    {
        _ = _inner.Id(idFunc, @namespace, includeType);
        return this;
    }

    /// <summary>Sets the condition an object must meet before the tracker saves its settings.</summary>
    /// <param name="canPersistFunc">Returns true if the tracker should save the supplied object's settings.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> CanPersist(Func<T, bool> canPersistFunc)
    {
        _ = _inner.CanPersist(t => canPersistFunc((T)t));
        return this;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration CanPersist(Func<object, bool> canPersistFunc) => _inner.CanPersist(canPersistFunc);

    /// <summary>Saves the tracked object when it raises an event subscribed by the given function, without reflection.</summary>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="subscribe">Makes the event run the given action and returns what stops it.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> PersistOn(string eventName, Func<T, Action, IDisposable> subscribe)
    {
        ArgumentExceptionHelper.ThrowIfNull(subscribe);

        _ = _inner.PersistOn<object>(eventName, (target, action) => subscribe((T)target, action));
        return this;
    }

    /// <summary>Stops tracking when the tracked object raises an event subscribed by the given function, without reflection.</summary>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="subscribe">Makes the event run the given action and returns what stops it.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> StopTrackingOn(string eventName, Func<T, Action, IDisposable> subscribe)
    {
        ArgumentExceptionHelper.ThrowIfNull(subscribe);

        _ = _inner.StopTrackingOn<object>(eventName, (target, action) => subscribe((T)target, action));
        return this;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetStoreId(object target) => _inner.GetStoreId(target);

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenAppliedState(Action<object> action)
    {
        _ = _inner.WhenAppliedState(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenApplyingProperty(Action<object, PropertyOperationData> action)
    {
        _ = _inner.WhenApplyingProperty(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenPersisted(Action<object> action)
    {
        _ = _inner.WhenPersisted(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenPersistingProperty(Action<object, PropertyOperationData> action)
    {
        _ = _inner.WhenPersistingProperty(action);
        return this;
    }
}

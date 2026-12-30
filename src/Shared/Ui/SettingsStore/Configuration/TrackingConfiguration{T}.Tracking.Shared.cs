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

/// <summary>Configures which properties to save, how to identify the object and when to save settings for one type.</summary>
/// <typeparam name="T">The type of object to track.</typeparam>
/// <remarks>Changes made through this typed wrapper update the underlying configuration.</remarks>
/// <seealso cref="ITrackingConfiguration" />
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class TrackingConfiguration<T> : ITrackingConfiguration
{
    /// <summary>Restores the object's saved settings and starts listening for tracking events.</summary>
    /// <param name="target">The target object to track.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Track(T target) => _inner.Tracker!.Track(target!, _inner);

    /// <summary>Tracks a property with a default, read and written by the given delegates, without reflection.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Property<TProperty>(string name, Func<T, TProperty> getter, Action<T, TProperty> setter, TProperty defaultValue)
    {
        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);

        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);

        _ = _inner.Property<object, TProperty>(name, target => getter((T)target), (target, value) => setter((T)target, value), defaultValue);
        return this;
    }

    /// <summary>Tracks a property of your own type, serialized with the given type information.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="typeInfo">The type information that a JSON file store serializes the property with.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Property<TProperty>(
        string name,
        Func<T, TProperty> getter,
        Action<T, TProperty> setter,
        JsonTypeInfo<TProperty> typeInfo)
    {
        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        _ = _inner.Property<object, TProperty>(name, target => getter((T)target), (target, value) => setter((T)target, value), typeInfo);
        return this;
    }

    /// <summary>Tracks a property of your own type with a default, serialized with the given type information.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists.</param>
    /// <param name="typeInfo">The type information that a JSON file store serializes the property with.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Property<TProperty>(
        string name,
        Func<T, TProperty> getter,
        Action<T, TProperty> setter,
        TProperty defaultValue,
        JsonTypeInfo<TProperty> typeInfo)
    {
        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        _ = _inner.Property<object, TProperty>(name, target => getter((T)target), (target, value) => setter((T)target, value), defaultValue, typeInfo);
        return this;
    }

    /// <summary>Tracks a property read and written by the given delegates, without reflection.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Property<TProperty>(string name, Func<T, TProperty> getter, Action<T, TProperty> setter)
    {
        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);

        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);

        _ = _inner.Property<object, TProperty>(name, target => getter((T)target), (target, value) => setter((T)target, value));
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.PersistOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
    {
        _ = _inner.PersistOn(eventName, subscribe);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.StopTrackingOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
    {
        _ = _inner.StopTrackingOn(eventName, subscribe);
        return this;
    }
}

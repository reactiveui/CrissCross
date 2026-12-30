// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Expression = System.Linq.Expressions.Expression;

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
public partial class TrackingConfiguration
{
    /// <summary>Logs a cancelled persistence operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> PersistingCancelledLog = LoggerMessage.Define<string, string>(
        LogLevel.Debug,
        new(1, nameof(PersistingCancelledLog)),
        "Persisting cancelled for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a failed persistence operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> PersistingFailedLog = LoggerMessage.Define<string, string>(
        LogLevel.Error,
        new(2, nameof(PersistingFailedLog)),
        "Persisting failed for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a store that could not be written when a trigger event asked for a save.</summary>
    private static readonly Action<ILogger, string, Exception?> WritingFailedLog = LoggerMessage.Define<string>(
        LogLevel.Error,
        new(5, nameof(WritingFailedLog)),
        "The state for tracking key {TrackingKey} could not be written.");

    /// <summary>Logs a cancelled state application operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> ApplyingCancelledLog = LoggerMessage.Define<string, string>(
        LogLevel.Debug,
        new(3, nameof(ApplyingCancelledLog)),
        "Applying cancelled for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a failed state application operation.</summary>
    private static readonly Action<ILogger, string, Exception?> ApplyingFailedLog = LoggerMessage.Define<string>(
        LogLevel.Error,
        new(4, nameof(ApplyingFailedLog)),
        "Applying tracking failed for property {PropertyName}.");

    /// <summary>The key function, the save condition and the callbacks.</summary>
    private TrackingState _state;

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration"/> class.</summary>
    /// <param name="tracker">The owner of the configuration and its settings store.</param>
    /// <param name="targetType">The type to inspect for tracking attributes.</param>
    internal TrackingConfiguration(Tracker tracker, Type targetType)
    {
        TargetType = targetType;
        Tracker = tracker;
        _state = new(static target => target.GetType().Name, static _ => true, null, null, null, null);

        ReadAttributes(null);
    }

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration"/> class.</summary>
    /// <param name="baseConfig">The configuration that supplies the tracker, key function, callbacks, properties and save triggers.</param>
    /// <param name="targetType">The type to inspect for additional tracking attributes.</param>
    internal TrackingConfiguration(TrackingConfiguration baseConfig, Type targetType)
    {
        TargetType = targetType;
        Tracker = baseConfig.Tracker;

        _state = baseConfig._state;
        StopTrackingTrigger = baseConfig.StopTrackingTrigger;

        foreach (var kvp in baseConfig.TrackedProperties)
        {
            TrackedProperties.Add(kvp.Key, kvp.Value);
        }

        PersistTriggers.AddRange(baseConfig.PersistTriggers);

        // What the base configuration already holds, including any changes made to it, is not read again.
        ReadAttributes(baseConfig.TargetType);
    }

    /// <inheritdoc/>
    public Type? TargetType { get; }

    /// <inheritdoc/>
    public Tracker? Tracker { get; }

    /// <inheritdoc/>
    public Dictionary<string, TrackedPropertyInfo> TrackedProperties { get; } = [];

    /// <inheritdoc/>
    public List<Trigger> PersistTriggers { get; } = [];

    /// <inheritdoc/>
    public Trigger? StopTrackingTrigger { get; set; }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenApplyingProperty(Action<object, PropertyOperationData> action)
    {
        _state = _state with { ApplyingProperty = action };
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenAppliedState(Action<object> action)
    {
        _state = _state with { Applied = action };
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenPersistingProperty(Action<object, PropertyOperationData> action)
    {
        _state = _state with { PersistingProperty = action };
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenPersisted(Action<object> action)
    {
        _state = _state with { Persisted = obj => action(obj) };
        return this;
    }

    /// <summary>Wraps this configuration in an interface that accepts a specific object type.</summary>
    /// <typeparam name="T">The type of object to track.</typeparam>
    /// <param name="request">The request that identifies the tracked type.</param>
    /// <returns>A typed configuration backed by this configuration.</returns>
    public TrackingConfiguration<T> AsGeneric<T>(TrackingRequest<T> request) => new(this);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetStoreId(object target) => _state.IdFunc!(target);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Id(Func<object, string> idFunc) => Id(idFunc, null, true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace) => Id(idFunc, @namespace, true);

    /// <inheritdoc/>
    public ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace, bool includeType)
    {
        Func<object, string> buildId = target =>
        {
            var idBuilder = new StringBuilder();
            if (includeType)
            {
                _ = idBuilder.Append($"[{target.GetType()}]");
            }

            if (@namespace is not null)
            {
                _ = idBuilder.Append($"{@namespace}.");
            }

            _ = idBuilder.Append(idFunc(target));
            return idBuilder.ToString();
        };
        _state = _state with { IdFunc = buildId };

        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration CanPersist(Func<object, bool> canPersistFunc)
    {
        _state = _state with { CanPersistFunc = canPersistFunc };
        return this;
    }

    /// <summary>Tracks a property read and written by the given delegates, without reflection.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <returns>This configuration.</returns>
    public ITrackingConfiguration Property<TTarget, TProperty>(string name, Func<TTarget, TProperty> getter, Action<TTarget, TProperty> setter)
        where TTarget : class
    {
        AddProperty(TrackedPropertyAccessor.Create(name, getter, setter));
        return this;
    }

    /// <summary>Tracks a property with a default, read and written by the given delegates, without reflection.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists.</param>
    /// <returns>This configuration.</returns>
    public ITrackingConfiguration Property<TTarget, TProperty>(
        string name,
        Func<TTarget, TProperty> getter,
        Action<TTarget, TProperty> setter,
        TProperty defaultValue)
        where TTarget : class
    {
        AddProperty(TrackedPropertyAccessor.Create(name, getter, setter, defaultValue));
        return this;
    }

    /// <summary>Tracks a property of your own type, serialized with the given type information.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="typeInfo">The type information that a JSON file store serializes the property with.</param>
    /// <returns>This configuration.</returns>
    public ITrackingConfiguration Property<TTarget, TProperty>(
        string name,
        Func<TTarget, TProperty> getter,
        Action<TTarget, TProperty> setter,
        JsonTypeInfo<TProperty> typeInfo)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        AddProperty(TrackedPropertyAccessor.Create(name, getter, setter));
        TrackedProperties[name] = TrackedProperties[name] with { TypeInfo = typeInfo };
        return this;
    }

    /// <summary>Tracks a property of your own type with a default, serialized with the given type information.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists.</param>
    /// <param name="typeInfo">The type information that a JSON file store serializes the property with.</param>
    /// <returns>This configuration.</returns>
    public ITrackingConfiguration Property<TTarget, TProperty>(
        string name,
        Func<TTarget, TProperty> getter,
        Action<TTarget, TProperty> setter,
        TProperty defaultValue,
        JsonTypeInfo<TProperty> typeInfo)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        AddProperty(TrackedPropertyAccessor.Create(name, getter, setter, defaultValue));
        TrackedProperties[name] = TrackedProperties[name] with { TypeInfo = typeInfo };
        return this;
    }

    /// <summary>Applies any previously stored data to the tracked properties of the target object.</summary>
    /// <param name="target">The target object.</param>
    internal void Apply(object target)
    {
        if (TrackedProperties.Count == 0)
        {
            return;
        }

        var name = _state.IdFunc!(target);
        AllowTrackedTypes(target);
        var data = Tracker!.Store.GetData(name);

        foreach (var propertyName in TrackedProperties.Keys)
        {
            var descriptor = TrackedProperties[propertyName];

            if (data?.ContainsKey(propertyName) == true)
            {
                try
                {
                    var value = data[propertyName];
                    var shouldApply = OnApplyingProperty(target, propertyName, ref value);
                    if (shouldApply)
                    {
                        descriptor.Setter!(target, value);
                    }
                    else
                    {
                        ApplyingCancelledLog(Tracker!.Logger, name, propertyName, null);
                    }
                }
                catch (Exception ex)
                {
                    ApplyingFailedLog(Tracker!.Logger, propertyName, ex);
                }
            }
            else if (descriptor.IsDefaultSpecified)
            {
                descriptor.Setter!(target, descriptor.DefaultValue);
            }
        }

        OnStateApplied(target);
    }

    /// <summary>Apply specified defaults to the tracked properties of the target object.</summary>
    /// <param name="target">The target object.</param>
    internal void ApplyDefaults(object target)
    {
        if (TrackedProperties.Count == 0)
        {
            return;
        }

        var name = _state.IdFunc!(target);
        _ = Tracker!.Store.GetData(name);

        foreach (var propertyName in TrackedProperties.Keys)
        {
            var descriptor = TrackedProperties[propertyName];

            if (descriptor.IsDefaultSpecified)
            {
                descriptor.Setter!(target, descriptor.DefaultValue);
            }
        }

        OnStateApplied(target);
    }

    /// <summary>Unsubscribes from tracking events and removes the object from the tracker.</summary>
    /// <param name="target">The target object.</param>
    internal void StopTracking(object target)
    {
        // unsubscribe from all trigger events
        foreach (var trigger in PersistTriggers)
        {
            trigger.Unsubscribe(target);
        }

        // unsubscribe from stoptracking trigger too
        StopTrackingTrigger?.Unsubscribe(target);

        Tracker!.RemoveFromList(target);
    }

    /// <summary>Subscribes to the configured events that save settings or end tracking.</summary>
    /// <param name="target">The target object.</param>
    internal void StartTracking(object target)
    {
        // listen for trigger events (for persisting)
        foreach (var trigger in PersistTriggers)
        {
            trigger.Subscribe(target, () => PersistFromTrigger(target));
        }

        // listen to stoptracking event
        StopTrackingTrigger?.Subscribe(target, () => StopTracking(target));
    }

    /// <summary>Saves when an event of the tracked object asks for it.</summary>
    /// <param name="target">The tracked object.</param>
    private void PersistFromTrigger(object target)
    {
        try
        {
            Persist(target);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The event is often a window closing, so a file another process holds must not end the app.
            WritingFailedLog(Tracker!.Logger, _state.IdFunc!(target), exception);
        }
    }

    /// <summary>Persists a single tracked property while preserving the prior value when requested.</summary>
    /// <param name="target">The tracked object.</param>
    /// <param name="name">The tracking key.</param>
    /// <param name="propertyName">The property name.</param>
    /// <param name="values">The values to persist.</param>
    /// <param name="originalValues">The lazily loaded prior values.</param>
    private void PersistProperty(
        object target,
        string name,
        string propertyName,
        Dictionary<string, object?> values,
        ref IDictionary<string, object?>? originalValues)
    {
        try
        {
            var value = TrackedProperties[propertyName].Getter!(target);
            if (OnPersistingProperty(target, propertyName, ref value))
            {
                values[propertyName] = value;
                return;
            }

            // A cancelled save keeps the stored value, when there is one.
            AllowTrackedTypes(target);
            originalValues ??= Tracker!.Store.GetData(name);
            if (originalValues.TryGetValue(propertyName, out var original))
            {
                values[propertyName] = original;
            }

            PersistingCancelledLog(Tracker!.Logger, name, propertyName, null);
        }
        catch (Exception ex)
        {
            PersistingFailedLog(Tracker!.Logger, name, propertyName, ex);
        }
    }

    /// <summary>Tracks the property an accessor reads and writes.</summary>
    /// <param name="property">The accessor.</param>
    private void AddProperty(TrackedPropertyAccessor property) =>
        TrackedProperties[property.Name] = new(
            property.Getter,
            (target, value) => property.Setter(target, Convert(value, property.Name, property.Type)),
            property.HasDefault,
            property.DefaultValue)
            { DeclaredType = property.Type };

    /// <summary>Calls the registered action before restoring a stored property.</summary>
    /// <param name="target">The tracked object to update.</param>
    /// <param name="property">The storage name of the property.</param>
    /// <param name="value">The value to restore.</param>
    /// <returns>Whether to proceed with restoring the property.</returns>
    private bool OnApplyingProperty(object target, string property, ref object? value)
    {
        var args = new PropertyOperationData(property, value);
        _state.ApplyingProperty?.Invoke(target, args);
        value = args.Value;
        return !args.Cancel;
    }

    /// <summary>Calls the registered action after applying stored settings or defaults.</summary>
    /// <param name="target">The target object.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnStateApplied(object target) => _state.Applied?.Invoke(target);

    /// <summary>Calls the registered action before saving a property.</summary>
    /// <param name="target">The tracked object whose property to save.</param>
    /// <param name="property">The storage name of the property.</param>
    /// <param name="value">The value to save.</param>
    /// <returns>Whether to proceed with saving the property.</returns>
    private bool OnPersistingProperty(object target, string property, ref object? value)
    {
        var args = new PropertyOperationData(property, value);
        _state.PersistingProperty?.Invoke(target, args);
        value = args.Value;
        return !args.Cancel;
    }

    /// <summary>Calls the registered action after saving settings.</summary>
    /// <param name="target">The target object.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnStatePersisted(object target) => _state.Persisted?.Invoke(target);
}

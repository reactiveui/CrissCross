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

/// <summary>Configures which properties to save, how to identify the object and when to save its settings.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class TrackingConfiguration : ITrackingConfiguration
{
    /// <inheritdoc/>
    public ITrackingConfiguration PersistOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNull(subscribe);

        PersistTriggers.Add(new(eventName, TrackedEventAccessor.Create(eventName, subscribe).Subscribe));
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration StopTrackingOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNull(subscribe);

        StopTrackingTrigger = new(eventName, TrackedEventAccessor.Create(eventName, subscribe).Subscribe);
        return this;
    }

    /// <summary>Converts a stored value using an enum conversion or a standard .NET conversion.</summary>
    /// <param name="value">The stored value to convert.</param>
    /// <param name="propertyName">The property name to report if the value cannot be null.</param>
    /// <param name="t">The destination type, or null to return the value unchanged.</param>
    /// <returns>The converted value, or the original value if it already fits the destination type.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> is null and the destination is a value type.</exception>
    internal static object? Convert(object? value, string? propertyName, Type? t)
    {
        if (t is null)
        {
            return value;
        }

        var underlying = Nullable.GetUnderlyingType(t);
        if (value is null)
        {
            return t.IsValueType && underlying is null
                ? throw new ArgumentException($"Cannot write null into non-nullable property {propertyName}")
                : null;
        }

        // A store can read a number as a wider type than the property's, such as an Int64 for an Int32.
        var target = underlying ?? t;
        if (target.IsInstanceOfType(value))
        {
            return value;
        }

        if (!target.IsEnum)
        {
            // Stored text is read the same way on every machine.
            return System.Convert.ChangeType(value, target, System.Globalization.CultureInfo.InvariantCulture);
        }

        return value is string text ? Enum.Parse(target, text) : Enum.ToObject(target, value);
    }

    /// <summary>Saves the tracked properties unless the configured save condition rejects the object.</summary>
    /// <param name="target">The target object.</param>
    internal void Persist(object target)
    {
        if (!_state.CanPersistFunc(target))
        {
            return;
        }

        var name = _state.IdFunc!(target);

        IDictionary<string, object?>? originalValues = null;
        var values = new Dictionary<string, object?>(TrackedProperties.Count);
        foreach (var tracked in TrackedProperties)
        {
            PersistProperty(target, name, tracked, values, ref originalValues);
        }

        // A save can be the first use of a store, so it needs the type information here as well as when it reads.
        if (Tracker!.Store is JsonFileStore store)
        {
            UseTypeInfos(store);
        }

        Tracker!.Store.SetData(name, values);

        OnStatePersisted(target);
    }

    /// <summary>Tells a file store which types the saved values of this object may name.</summary>
    /// <param name="target">The tracked object.</param>
    private void AllowTrackedTypes(object target)
    {
        if (Tracker!.Store is not JsonFileStore store)
        {
            return;
        }

        UseTypeInfos(store);
        foreach (var property in TrackedProperties.Values)
        {
            if (property.DeclaredType is { } declared)
            {
                store.AllowType(declared);
            }

            if (property.DefaultValue is { } fallback)
            {
                store.AllowType(fallback.GetType());
            }

            try
            {
                // A property declared as a base type is saved under the type of the value it holds.
                if (property.Getter!(target) is { } current)
                {
                    store.AllowType(current.GetType());
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
        }
    }

    /// <summary>Gives a file store the type information of the tracked properties that have it.</summary>
    /// <param name="store">The store.</param>
    private void UseTypeInfos(JsonFileStore store)
    {
        foreach (var property in TrackedProperties.Values)
        {
            if (property.TypeInfo is { } typeInfo)
            {
                store.UseTypeInfo(typeInfo);
            }
        }
    }

    /// <summary>Takes the identifier, properties and triggers that the source generator read from the type's attributes.</summary>
    /// <param name="inheritedFrom">The base type whose configuration was copied, or null for a new configuration.</param>
    private void ReadAttributes(Type? inheritedFrom)
    {
        // Both constructors are given the type by the tracker.
        if (TrackedTypeRegistry.TryGetNearest(TargetType!, inheritedFrom, out var accessors))
        {
            UseAccessors(accessors);
        }
    }

    /// <summary>Configures tracking from the accessors that the source generator wrote for the target type.</summary>
    /// <param name="accessors">The generated accessors.</param>
    private void UseAccessors(TrackedTypeAccessors accessors)
    {
        if (accessors.ReadId is { } readId)
        {
            _state = _state with { IdFunc = target => readId(target)! };
        }

        var properties = accessors.Properties;
        for (var index = 0; index < properties.Count; index++)
        {
            var property = properties[index];
            AddProperty(property);
        }

        var persistEvents = accessors.PersistEvents;
        for (var index = 0; index < persistEvents.Count; index++)
        {
            var persistEvent = persistEvents[index];

            // A copied configuration already saves on the events its base type marks.
            var name = persistEvent.Name;
            if (!PersistTriggers.Exists(trigger => trigger.EventName == name))
            {
                PersistTriggers.Add(new(name, persistEvent.Subscribe));
            }
        }

        var stopEvents = accessors.StopEvents;
        for (var index = 0; index < stopEvents.Count; index++)
        {
            var stopEvent = stopEvents[index];
            StopTrackingTrigger = new(stopEvent.Name, stopEvent.Subscribe);
        }
    }
}

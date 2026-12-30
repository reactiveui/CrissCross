// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
public partial interface ITrackingConfiguration
{
    /// <summary>Gets the events that cause the tracked object's settings to be saved.</summary>
    List<Trigger> PersistTriggers { get; }

    /// <summary>Gets or sets the event that ends tracking, or null if none is configured.</summary>
    Trigger? StopTrackingTrigger { get; set; }

    /// <summary>Gets the type of object to track, or null if none is configured.</summary>
    Type? TargetType { get; }

    /// <summary>Gets the tracked property definitions keyed by the names used in the settings store.</summary>
    Dictionary<string, TrackedPropertyInfo> TrackedProperties { get; }

    /// <summary>Gets the tracker that owns this configuration, or null if it has no owner.</summary>
    Tracker? Tracker { get; }

    /// <summary>Sets the condition an object must meet before the tracker saves its settings.</summary>
    /// <param name="canPersistFunc">Returns true if the tracker should save the supplied object's settings.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration CanPersist(Func<object, bool> canPersistFunc);

    /// <summary>Gets the storage key for a tracked object.</summary>
    /// <param name="target">The tracked object whose key to read.</param>
    /// <returns>The key used to save and restore the object's settings.</returns>
    string GetStoreId(object target);

    /// <summary>Sets the function that identifies a tracked object. The storage key also includes its type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration Id(Func<object, string> idFunc);

    /// <summary>Sets the instance identifier and namespace. The storage key also includes the object's type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace);

    /// <summary>Configures how to build the storage key for a tracked object.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <param name="includeType">Whether to prefix the key with the object's runtime type.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace, bool includeType);

    /// <summary>Registers an action to run after the tracker applies stored settings or defaults.</summary>
    /// <param name="action">Receives the tracked object after its settings are applied.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration WhenAppliedState(Action<object> action);

    /// <summary>Registers an action to run before the tracker applies a stored property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being restored.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration WhenApplyingProperty(Action<object, PropertyOperationData> action);

    /// <summary>Registers an action to run after saving a tracked object's settings.</summary>
    /// <param name="action">Receives the tracked object after its settings are saved.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration WhenPersisted(Action<object> action);

    /// <summary>Registers an action to run before the tracker saves a property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being saved.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration WhenPersistingProperty(Action<object, PropertyOperationData> action);
}

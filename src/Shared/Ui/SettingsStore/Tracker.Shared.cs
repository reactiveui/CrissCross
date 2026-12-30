// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class Tracker
{
    /// <summary>Stores the shared tracking configuration for each registered type.</summary>
    private readonly Dictionary<Type, TrackingConfiguration> _typeConfigurations = [];

    /// <summary>Stores each object's tracking configuration without keeping the object alive.</summary>
    private readonly ConditionalWeakTable<object, TrackingConfiguration> _configurationsDict = new();

    /// <summary>Lists the tracked objects without keeping them alive.</summary>
    private readonly List<WeakReference> _trackedObjects = [];

    /// <summary>Initializes a new instance of the <see cref="Tracker"/> class.</summary>
    /// <remarks>Stores data in JSON files in the current user's application data folder.</remarks>
    public Tracker()
        : this(new JsonFileStore()) { }

    /// <summary>Gets or sets the object that is used to store and retrieve tracked data.</summary>
    public IStore Store { get; set; } = store;

    /// <summary>Gets or sets the logger used to report state tracking failures.</summary>
    public ILogger Logger { get; set; } = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;

    // todo: allow caller to configure via action argument
    /// <summary>
    /// Track a target object. This will apply any previously stored state to the target and
    /// start listening for events that indicate persisting new data is required.
    /// </summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Track(object target) => Track(target, Configure(target));

    /// <summary>Apply any previously stored data to the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(object target) => Configure(target).Apply(target);

    /// <summary>Apply specified defaults to the tracked properties of the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyDefaults(object target) => Configure(target).ApplyDefaults(target);

    /// <summary>Forget any saved state for the object with the specified id.</summary>
    /// <param name="id">The identifier.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Forget(string id) => Store.ClearData(id);

    /// <summary>Forget any saved state for the target object.</summary>
    /// <param name="target">The target.</param>
    public void Forget(object target)
    {
        var id = Configure(target).GetStoreId(target);
        Forget(id);
    }

    /// <summary>Forget all saved state.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ForgetAll() => Store.ClearAll();

    /// <summary>Gets or creates a tracking configuration for the target object.</summary>
    /// <param name="target">The target.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration Configure(object target)
    {
        ArgumentExceptionHelper.ThrowIfNull(target);

        TrackingConfiguration config;
        if (_configurationsDict.TryGetValue(target, out var cfg))
        {
            config = cfg;
        }
        else
        {
            config = Configure(target.GetType());

            // if the object or the caller want to customize the config for this type, copy the config so they don't
            // mess with the config for the type
            if (target is ITrackingAware)
            {
                config = new(config, target.GetType());

                // allow the object to adjust the configuration
                if (target is ITrackingAware ita)
                {
                    ita.ConfigureTracking(config);
                }
            }

            _configurationsDict.Add(target, config);
        }

        return config;
    }

    /// <summary>
    /// Gets or creates a tracking configuration for the specified type. Objects of the
    /// specified type will be tracked according to the settings that are defined in the
    /// configuration object.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration Configure(Type type)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);

        if (_typeConfigurations.TryGetValue(type, out var configuration))
        {
            return configuration;
        }

        // todo: we should make a config for each base type recursively, in case at a later point we add config for
        // a base type
        // tbd : should configurations delegate work to base classes, rather than copying their config data?
        // if a config for this exact type does not exist, copy from base type's config or create a blank one
        // The entry is added only after construction, so a type whose attributes are invalid keeps throwing.
        var baseConfig = type.BaseType is null ? null : FindConfiguration(type.BaseType);
        configuration = baseConfig is not null ? new(baseConfig, type) : new(this, type);
        _typeConfigurations.Add(type, configuration);

        return configuration;
    }

    /// <summary>
    /// Gets or creates a tracking configuration for the specified type. Objects of the
    /// specified type will be tracked according to the settings that are defined in the
    /// configuration object.
    /// </summary>
    /// <typeparam name="T">The Type.</typeparam>
    /// <param name="request">The typed tracking request.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration<T> Configure<T>(TrackingRequest<T> request) => new(Configure(request.TargetType));

    /// <summary>
    /// Stop tracking the target object. This prevents the persisting
    /// the target's properties when PersistAll is called on the tracker.
    /// It is used to prevent saving invalid data when the target object
    /// still exists but is in an invalid state (e.g. disposed forms).
    /// </summary>
    /// <param name="target">The target.</param>
    public void StopTracking(object target)
    {
        if (!_configurationsDict.TryGetValue(target, out var cfg))
        {
            return;
        }

        cfg.StopTracking(target);
    }

    /// <summary>Persists the tracked properties of the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Persist(object target) => Configure(target).Persist(target);

    /// <summary>Runs a global persist for all objects that are still alive and tracked.</summary>
    public void PersistAll()
    {
        foreach (var trackedObject in _trackedObjects)
        {
            if (!trackedObject.IsAlive || trackedObject.Target is not { } target)
            {
                continue;
            }

            if (_configurationsDict.TryGetValue(target, out var configuration))
            {
                configuration.Persist(target);
            }
        }
    }

    /// <summary>Lists an object once, dropping the entries of objects that have been collected.</summary>
    /// <param name="tracked">The tracked objects, in the order they were last tracked.</param>
    /// <param name="target">The object to list.</param>
    internal static void Remember(List<WeakReference> tracked, object target)
    {
        // Entries for collected objects, and an earlier entry for this one, would otherwise pile up.
        _ = tracked.RemoveAll(entry => entry.Target is not { } listed || ReferenceEquals(listed, target));
        tracked.Add(new(target));
    }

    /// <summary>Restores saved state and begins tracking an object with a configuration already in hand.</summary>
    /// <param name="target">The object to track.</param>
    /// <param name="config">The configuration that restores state and subscribes to save events.</param>
    internal void Track(object target, TrackingConfiguration config)
    {
        ArgumentExceptionHelper.ThrowIfNull(target);

        // apply any previously stored data
        config.Apply(target);

        // listen for persist requests
        config.StartTracking(target);

        // Global saves and StopTracking find the configuration by object, including one tracked through a
        // typed configuration.
        _ = _configurationsDict.Remove(target);
        _configurationsDict.Add(target, config);

        Remember(_trackedObjects, target);
    }

    /// <summary>Removes an object from the tracking list and its configuration from the object cache.</summary>
    /// <param name="target">The object to remove.</param>
    internal void RemoveFromList(object target)
    {
        _ = _configurationsDict.Remove(target);
        _ = _trackedObjects.RemoveAll(t => t.Target == target);
    }

    /// <summary>Looks for a registered configuration on a type and then on its base types.</summary>
    /// <param name="type">The type to search first.</param>
    /// <returns>The closest registered configuration, or null if none exists.</returns>
    private TrackingConfiguration? FindConfiguration(Type type)
    {
        if (_typeConfigurations.TryGetValue(type, out var value))
        {
            return value;
        }

        return type.BaseType is null ? null : FindConfiguration(type.BaseType);
    }
}

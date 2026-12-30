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

/// <summary>Connects an event of a tracked object, or of a related object, to a tracking action.</summary>
/// <param name="eventName">The name of the event, which identifies the trigger.</param>
/// <param name="subscribe">Takes the tracked object, makes the event run the given action and returns what stops it.</param>
[DebuggerDisplay("{ToString(),nq}")]
public class Trigger(string eventName, Func<object, Action, IDisposable> subscribe)
{
    /// <summary>Stores what ends each tracked object's subscription without keeping the object alive.</summary>
    private readonly ConditionalWeakTable<object, IDisposable> _subscriptions = new();

    /// <summary>Gets the name of the event watched.</summary>
    public string EventName { get; } = eventName;

    /// <summary>Runs an action each time the event fires, replacing any previous subscription for the target.</summary>
    /// <param name="target">The tracked object.</param>
    /// <param name="action">The action to run when the event fires.</param>
    public void Subscribe(object target, Action action) => _ = SubscribeDisposable(target, action);

    /// <summary>Runs an action each time the event fires, replacing any previous subscription for the target.</summary>
    /// <param name="target">The tracked object.</param>
    /// <param name="action">The action to run when the event fires.</param>
    /// <returns>A disposable that removes the target's current subscription when disposed.</returns>
    public IDisposable SubscribeDisposable(object target, Action action)
    {
        // clear a possible previous subscription for the same target/event
        Unsubscribe(target);

        _subscriptions.Add(target, subscribe(target, action));
        return new ActionDisposable(() => Unsubscribe(target));
    }

    /// <summary>Removes the target's event subscription, if one exists.</summary>
    /// <param name="target">The tracked object whose subscription to remove.</param>
    public void Unsubscribe(object target)
    {
        if (!_subscriptions.TryGetValue(target, out var subscription))
        {
            return;
        }

        _ = _subscriptions.Remove(target);
        subscription.Dispose();
    }
}

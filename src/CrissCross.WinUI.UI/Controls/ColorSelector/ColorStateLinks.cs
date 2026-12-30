// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Keeps the color states of pickers equal, in both directions.</summary>
internal sealed class ColorStateLinks
{
    /// <summary>The property callbacks to remove when the links end.</summary>
    private readonly List<PropertyRegistration> _registrations = [];

    /// <summary>Copies a state from one picker to another, and then follows changes on either side.</summary>
    /// <param name="source">The picker that supplies the first state.</param>
    /// <param name="sourceProperty">The color state property of the first object.</param>
    /// <param name="target">The picker that receives it, or <see langword="null"/> when the template has no such part.</param>
    /// <param name="targetProperty">The color state property of the second object.</param>
    internal void Add(DependencyObject source, DependencyProperty sourceProperty, DependencyObject? target, DependencyProperty targetProperty)
    {
        if (target is null)
        {
            return;
        }

        Copy(source, sourceProperty, target, targetProperty);
        Follow(source, sourceProperty, target, targetProperty);
        Follow(target, targetProperty, source, sourceProperty);
    }

    /// <summary>Ends all links.</summary>
    internal void Clear()
    {
        foreach (var (owner, property, token) in _registrations)
        {
            owner.UnregisterPropertyChangedCallback(property, token);
        }

        _registrations.Clear();
    }

    /// <summary>Copies a state when the two sides differ. The check ends the exchange once both are equal.</summary>
    /// <param name="from">The picker to read.</param>
    /// <param name="fromProperty">The color state property of the first object.</param>
    /// <param name="to">The picker to write.</param>
    /// <param name="toProperty">The color state property of the second object.</param>
    private static void Copy(DependencyObject from, DependencyProperty fromProperty, DependencyObject to, DependencyProperty toProperty)
    {
        var state = (ColorState)from.GetValue(fromProperty);
        if (state == (ColorState)to.GetValue(toProperty))
        {
            return;
        }

        to.SetValue(toProperty, state);
    }

    /// <summary>Copies each change of one picker to the other.</summary>
    /// <param name="from">The picker to watch.</param>
    /// <param name="fromProperty">The color state property of the first object.</param>
    /// <param name="to">The picker to write.</param>
    /// <param name="toProperty">The color state property of the second object.</param>
    private void Follow(DependencyObject from, DependencyProperty fromProperty, DependencyObject to, DependencyProperty toProperty)
    {
        var token = from.RegisterPropertyChangedCallback(fromProperty, (_, _) => Copy(from, fromProperty, to, toProperty));
        _registrations.Add(new(from, fromProperty, token));
    }
}

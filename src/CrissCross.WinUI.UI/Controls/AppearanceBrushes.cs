// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Gives a control the brushes of its appearance.</summary>
/// <remarks>
/// WPF does this with style triggers. A brush that the application sets on the control is kept, as WPF does.
/// </remarks>
internal sealed class AppearanceBrushes
{
    /// <summary>The control to color.</summary>
    private readonly FrameworkElement _owner;

    /// <summary>Finds the resource key of a property in an appearance.</summary>
    private readonly Func<ControlAppearance, DependencyProperty, string?> _getKey;

    /// <summary>The properties to color, each with the brush that was applied last.</summary>
    private readonly AppliedBrush[] _brushes;

    /// <summary>The values that change.</summary>
    private AppearanceBrushesState _state = new() { Appearance = ControlAppearance.Secondary };

    /// <summary>Initializes a new instance of the <see cref="AppearanceBrushes"/> class.</summary>
    /// <param name="owner">The control to color.</param>
    /// <param name="getKey">Finds the resource key of a property. It returns <see langword="null"/> to keep the style's brush.</param>
    /// <param name="properties">The properties to color.</param>
    internal AppearanceBrushes(
        FrameworkElement owner,
        Func<ControlAppearance, DependencyProperty, string?> getKey,
        params DependencyProperty[] properties)
    {
        _owner = owner;
        _getKey = getKey;
        _brushes = new AppliedBrush[properties.Length];
        for (var index = 0; index < properties.Length; index++)
        {
            _brushes[index] = new(properties[index], null);
        }

        owner.ActualThemeChanged += (_, _) => Update();
        owner.Loaded += (_, _) => Update();
    }

    /// <summary>Applies an appearance.</summary>
    /// <param name="appearance">The new appearance.</param>
    internal void Apply(ControlAppearance appearance)
    {
        _state = _state with { Appearance = appearance };
        Update();
    }

    /// <summary>Looks up the brushes again.</summary>
    private void Update()
    {
        foreach (ref var brush in _brushes.AsSpan())
        {
            var local = _owner.ReadLocalValue(brush.Property);
            if (local != DependencyProperty.UnsetValue && (brush.Applied is null || !Equals(local, brush.Applied)))
            {
                brush = brush with { Applied = null };
                continue;
            }

            var key = _getKey(_state.Appearance, brush.Property);
            var wasApplied = brush.Applied is not null;

            // Found first: "with" copies the record before its initializer runs.
            var applied = key is null ? null : ThemeResources.Find(_owner, key);
            brush = brush with { Applied = applied };
            if (brush.Applied is null)
            {
                // A template binding reads as an unset value, but ClearValue removes it.
                if (wasApplied)
                {
                    _owner.ClearValue(brush.Property);
                }

                continue;
            }

            _owner.SetValue(brush.Property, brush.Applied);
        }
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Used to highlight an item, attract attention or flag status.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:Badge Appearance="Secondary"&gt;
///     &lt;TextBox Text="Hello" /&gt;
/// &lt;/ui:Badge&gt;
/// </code>
/// </example>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class Badge : Microsoft.UI.Xaml.Controls.ContentControl, IAppearanceControl
{
    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Badge),
        new(ControlAppearance.Primary, static (d, _) => ((Badge)d).ApplyAppearance()));

    /// <summary>The values that change.</summary>
    private BadgeState _state;

    /// <summary>Initializes a new instance of the <see cref="Badge"/> class.</summary>
    public Badge() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Badge));

    /// <inheritdoc />
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Sets the brushes of the appearance.</summary>
    private void ApplyAppearance()
    {
        var brushes = _state.Brushes
            ?? new(this, BadgeAppearance.GetKey, BackgroundProperty, ForegroundProperty, BorderBrushProperty);
        _state = _state with { Brushes = brushes };
        brushes.Apply(Appearance);
    }
}

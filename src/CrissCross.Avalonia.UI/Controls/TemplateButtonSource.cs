// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finds which of a dialog's own template buttons a click came from.</summary>
internal static class TemplateButtonSource
{
    /// <summary>The name of the primary button in a dialog template.</summary>
    internal const string PrimaryButtonPart = "PART_PrimaryButton";

    /// <summary>The name of the secondary button in a dialog template.</summary>
    internal const string SecondaryButtonPart = "PART_SecondaryButton";

    /// <summary>The name of the close button in a dialog template.</summary>
    internal const string CloseButtonPart = "PART_CloseButton";

    /// <summary>Finds the button that a routed event came from, when it belongs to the owner's own template.</summary>
    /// <typeparam name="TButton">The type that names the buttons of the owner.</typeparam>
    /// <param name="source">The source of the routed event.</param>
    /// <param name="owner">The control whose template holds the buttons.</param>
    /// <param name="primary">The value for the primary button.</param>
    /// <param name="secondary">The value for the secondary button.</param>
    /// <param name="close">The value for the close button.</param>
    /// <returns>The value of the button, or <see langword="null"/> for a control in the content or in another template.</returns>
    internal static TButton? Find<TButton>(object? source, object owner, TButton primary, TButton secondary, TButton close)
        where TButton : struct =>
        source is Control control && ReferenceEquals(control.TemplatedParent, owner)
            ? Find(control.Name, primary, secondary, close)
            : null;

    /// <summary>Finds the button that a template part name stands for.</summary>
    /// <typeparam name="TButton">The type that names the buttons.</typeparam>
    /// <param name="partName">The name of the template part.</param>
    /// <param name="primary">The value for the primary button.</param>
    /// <param name="secondary">The value for the secondary button.</param>
    /// <param name="close">The value for the close button.</param>
    /// <returns>The value of the button, or <see langword="null"/> when the name is not one of the three buttons.</returns>
    internal static TButton? Find<TButton>(string? partName, TButton primary, TButton secondary, TButton close)
        where TButton : struct =>
        partName switch
        {
            PrimaryButtonPart => primary,
            SecondaryButtonPart => secondary,
            CloseButtonPart => close,
            _ => null,
        };
}

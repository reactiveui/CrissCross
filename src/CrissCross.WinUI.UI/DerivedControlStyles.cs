// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Gives a subclass the style of a library control that keeps the default template of its WinUI base.</summary>
/// <remarks>Such a control has only an implicit style, which WinUI applies to the exact type alone.
/// A default style key would replace the WinUI template, so the style is set on the subclass instead.</remarks>
internal static class DerivedControlStyles
{
    /// <summary>Records the type of a subclass, and reports whether the type is one.</summary>
    /// <param name="type">The type of the control.</param>
    /// <param name="libraryType">The library control that the type is, or derives from.</param>
    /// <returns><see langword="true"/> for a subclass, which has to take the style when it loads.</returns>
    internal static bool IsSubclass(Type type, Type libraryType)
    {
        if (type == libraryType)
        {
            return false;
        }

        DerivedControlTypes.Shared.Add(type, libraryType);
        return true;
    }

    /// <summary>Sets the implicit style of the library control on an element that has no style.</summary>
    /// <param name="element">The element.</param>
    /// <param name="libraryType">The library control.</param>
    internal static void Apply(FrameworkElement element, Type libraryType)
    {
        if (element.Style is null
            && !HasImplicitStyle(element)
            && Microsoft.UI.Xaml.Application.Current.Resources.TryGetValue(libraryType, out var resource)
            && resource is Style style)
        {
            element.Style = style;
        }
    }

    /// <summary>Reports whether an implicit style for the exact type of an element is in scope.</summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> if the element, an ancestor or the application holds one.</returns>
    private static bool HasImplicitStyle(FrameworkElement element)
    {
        var type = element.GetType();
        for (DependencyObject? current = element; current is not null; current = VisualTreeHelper.GetParent(current))
        {
            // Style stays null while WinUI applies an implicit style, so the resources are searched for one.
            if (current is FrameworkElement scope && scope.Resources.TryGetValue(type, out var local) && local is Style)
            {
                return true;
            }
        }

        return Microsoft.UI.Xaml.Application.Current.Resources.TryGetValue(type, out var shared) && shared is Style;
    }
}

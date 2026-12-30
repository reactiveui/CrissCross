// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Xml.Linq;
using WpfButton = System.Windows.Controls.Button;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Adds icon content to a standard button.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class AppBarButton : WpfButton
{
    /// <summary>The foreground glyph color property.</summary>
    public static readonly DependencyProperty ForegroundGlyphColorProperty = DependencyProperty.Register(
        nameof(ForegroundGlyphColor),
        typeof(Brush),
        typeof(AppBarButton),
        new(Brushes.LightGray));

    /// <summary>Identifies the IconData property.</summary>
    public static readonly DependencyProperty IconDataProperty = DependencyProperty.Register(
        nameof(IconData),
        typeof(Geometry),
        typeof(AppBarButton));

    /// <summary>Loads and caches the embedded icon geometries used by app bar buttons.</summary>
    private static readonly AppBarIconProvider IconProvider = new();

    /// <summary>Initializes static members of the <see cref="AppBarButton"/> class.</summary>
    static AppBarButton() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(AppBarButton),
            new FrameworkPropertyMetadata(typeof(AppBarButton)));

    /// <summary>Gets or sets the icon path data from a list of default Icons.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the Icon value")]
    [Category("Common")]
    public AppBarIcons Icon
    {
        get => (AppBarIcons)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the icon path data.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the IconData value")]
    [Category("Common")]
    public Geometry? IconData
    {
        get => (Geometry?)GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Sets the icon.</summary>
    /// <param name="d">The d.</param>
    /// <param name="e">
    /// The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.
    /// </param>
    private static void SetIcon(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var appBarButton = (AppBarButton)d;

        var icon = (AppBarIcons)e.NewValue;
        appBarButton.IconData = icon == AppBarIcons.None ? default : IconProvider.GetIcon(icon);
    }

    /// <summary>Creates complete WPF geometries from the icon resource shapes.</summary>
    internal static class AppBarIconGeometryFactory
    {
        /// <summary>Creates bounds from WPF shape attributes.</summary>
        /// <param name="element">The shape element.</param>
        /// <returns>The shape bounds.</returns>
        internal static Rect CreateBounds(XElement element) =>
            new(
                GetAttributeValue(element, "Canvas.Left"),
                GetAttributeValue(element, "Canvas.Top"),
                GetAttributeValue(element, nameof(Width)),
                GetAttributeValue(element, nameof(Height)));

        /// <summary>Adds parsed path data to a geometry group.</summary>
        /// <param name="geometry">The destination geometry group.</param>
        /// <param name="data">The serialized path data.</param>
        internal static void AddPathData(GeometryGroup geometry, string? data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                return;
            }

            geometry.Children.Add(Geometry.Parse(data));
        }

        /// <summary>Validates and freezes a loaded icon geometry.</summary>
        /// <param name="geometry">The geometry to complete.</param>
        /// <param name="resourceName">The source resource name.</param>
        /// <returns>The frozen geometry.</returns>
        /// <exception cref="InvalidDataException">Thrown when <c>geometry.Children.Count == 0</c>.</exception>
        internal static Geometry CompleteGeometry(GeometryGroup geometry, string resourceName)
        {
            if (geometry.Children.Count == 0)
            {
                throw new InvalidDataException(
                    $"The embedded icon resource '{resourceName}' does not contain supported geometry.");
            }

            var combinedGeometry = geometry.Children[0];
            for (var index = 1; index < geometry.Children.Count; index++)
            {
                combinedGeometry = Geometry.Combine(
                    combinedGeometry,
                    geometry.Children[index],
                    GeometryCombineMode.Union,
                    Transform.Identity);
            }

            combinedGeometry.Freeze();
            return combinedGeometry;
        }

        /// <summary>Reads a numeric XAML attribute, using zero when it is absent.</summary>
        /// <param name="element">The element containing the attribute.</param>
        /// <param name="attributeName">The attribute name.</param>
        /// <returns>The numeric attribute value.</returns>
        private static double GetAttributeValue(XElement element, string attributeName)
        {
            var value = (string?)element.Attribute(attributeName);
            return string.IsNullOrWhiteSpace(value)
                ? 0D
                : double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Loads icon geometries from the resources embedded with the control.</summary>
    private sealed class AppBarIconProvider
    {
        /// <summary>The prefix used for legacy AppBar resource names.</summary>
        private const string AppBarPrefix = "Ab_";

        /// <summary>The prefix used for Material Design resource names.</summary>
        private const string MaterialDesignPrefix = "Md_";

        /// <summary>The common manifest resource prefix for migrated AppBarButton assets.</summary>
#if REACTIVE_SHIM
        private const string ResourcePrefix = "/CrissCross.WPF.UI.Reactive;component/Controls/AppBarButton/Assets";
#else
        private const string ResourcePrefix = "/CrissCross.WPF.UI;component/Controls/AppBarButton/Assets";
#endif

        /// <summary>Stores the assembly containing the embedded icon resources.</summary>
        /// <summary>Caches parsed and frozen geometries by icon.</summary>
        private readonly ConcurrentDictionary<AppBarIcons, Geometry> _cache = new();

        /// <summary>Gets the geometry for an icon.</summary>
        /// <param name="icon">The icon to load.</param>
        /// <returns>The cached icon geometry.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Geometry GetIcon(AppBarIcons icon) => _cache.GetOrAdd(icon, LoadIcon);

        /// <summary>Loads and parses an icon geometry.</summary>
        /// <param name="icon">The icon to load.</param>
        /// <returns>The parsed icon geometry.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
        private static Geometry LoadIcon(AppBarIcons icon)
        {
            var iconName = icon.ToString();
            if (iconName.StartsWith(AppBarPrefix, StringComparison.Ordinal))
            {
                return LoadAppBarIcon(iconName);
            }

            if (iconName.StartsWith(MaterialDesignPrefix, StringComparison.Ordinal))
            {
                return LoadMaterialDesignIcon(iconName);
            }

            throw new ArgumentOutOfRangeException(
                nameof(icon),
                icon,
                "The icon does not have a supported resource prefix.");
        }

        /// <summary>Loads a legacy AppBar icon, including multi-path and basic shape assets.</summary>
        /// <param name="iconName">The enum member name.</param>
        /// <returns>The icon geometry.</returns>
        private static Geometry LoadAppBarIcon(string iconName)
        {
            var shortIconName = iconName[AppBarPrefix.Length..].Replace('_', '.');
            var resourceName = $"{ResourcePrefix}/AppBar/appbar.{shortIconName}.xaml";
            var document = LoadDocument(resourceName);
            XNamespace presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
            var geometry = new GeometryGroup();

            foreach (var path in document.Descendants(presentation + "Path"))
            {
                AppBarIconGeometryFactory.AddPathData(geometry, (string?)path.Attribute("Data"));
            }

            foreach (var ellipse in document.Descendants(presentation + "Ellipse"))
            {
                geometry.Children.Add(new EllipseGeometry(AppBarIconGeometryFactory.CreateBounds(ellipse)));
            }

            foreach (var rectangle in document.Descendants(presentation + "Rectangle"))
            {
                geometry.Children.Add(new RectangleGeometry(AppBarIconGeometryFactory.CreateBounds(rectangle)));
            }

            return AppBarIconGeometryFactory.CompleteGeometry(geometry, resourceName);
        }

        /// <summary>Loads a Material Design SVG icon, including every path in the asset.</summary>
        /// <param name="iconName">The enum member name.</param>
        /// <returns>The icon geometry.</returns>
        private static Geometry LoadMaterialDesignIcon(string iconName)
        {
            var shortIconName = iconName[MaterialDesignPrefix.Length..].Replace('_', '-');
            var resourceName = $"{ResourcePrefix}/svg/{shortIconName}.svg";
            var document = LoadDocument(resourceName);
            XNamespace svg = "http://www.w3.org/2000/svg";
            var geometry = new GeometryGroup();

            foreach (var path in document.Descendants(svg + "path"))
            {
                AppBarIconGeometryFactory.AddPathData(geometry, (string?)path.Attribute("d"));
            }

            return AppBarIconGeometryFactory.CompleteGeometry(geometry, resourceName);
        }

        /// <summary>Loads an embedded XML icon document.</summary>
        /// <param name="resourceName">The manifest resource name.</param>
        /// <returns>The loaded XML document.</returns>
        /// <exception cref="IOException">The assembly holds no resource of the name.</exception>
        private static XDocument LoadDocument(string resourceName)
        {
            // Every value of the enumeration that has a supported prefix has a resource of this name.
            using var stream = Application.GetResourceStream(new(resourceName, UriKind.Relative)).Stream;

            return XDocument.Load(stream);
        }
    }
}

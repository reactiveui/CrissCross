// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Markup;
using Border = System.Windows.Controls.Border;
using Control = System.Windows.Controls.Control;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Markup;
using Border = System.Windows.Controls.Border;
using Control = System.Windows.Controls.Control;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>Design</c>.</summary>
public sealed class DesignPropertyTests
{
    /// <summary>The name of the background property.</summary>
    private const string BackgroundName = "Background";

    /// <summary>Makes an element of each type the examples name.</summary>
    private static readonly Dictionary<Type, Func<DependencyObject>> _elements = new()
    {
        [typeof(Control)] = static () => new Control(),
        [typeof(Grid)] = static () => new Grid(),
        [typeof(Border)] = static () => new Border(),
        [typeof(TextBlock)] = static () => new TextBlock(),
        [typeof(Popup)] = static () => new Popup(),
    };

    /// <summary>Each WPF type with a brush property has it found, and other types have none.</summary>
    /// <param name="type">The type of element.</param>
    /// <param name="property">The property name.</param>
    /// <param name="found">Whether a property is found.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(typeof(Control), BackgroundName, true)]
    [Arguments(typeof(Control), "Foreground", true)]
    [Arguments(typeof(Control), "Other", false)]
    [Arguments(typeof(Grid), BackgroundName, true)]
    [Arguments(typeof(Grid), "Foreground", false)]
    [Arguments(typeof(Border), BackgroundName, true)]
    [Arguments(typeof(Border), "Foreground", false)]
    [Arguments(typeof(TextBlock), BackgroundName, true)]
    [Arguments(typeof(TextBlock), "Foreground", true)]
    [Arguments(typeof(TextBlock), "Other", false)]
    [Arguments(typeof(Popup), BackgroundName, false)]
    public async Task KnownProperty_FindsTheBrushProperty(Type type, string property, bool found) =>
        await Assert.That((Design.KnownProperty(_elements[type](), property) is not null) == found).IsTrue();

    /// <summary>Verifies the brush lands on the named property of a known element, and only while designing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mirror_SetsTheBrushOnlyWhileDesigning()
    {
        var brush = new SolidColorBrush(Colors.Red);
        var run = new System.Windows.Documents.Run();
        var border = new Border();
        Design.Mirror(run, "Foreground", brush, false);
        var untouched = !ReferenceEquals(run.Foreground, brush);
        Design.Mirror(run, "Foreground", brush, true);
        Design.Mirror(border, BackgroundName, brush, true);
        Design.Mirror(null, BackgroundName, brush, true);
        await Assert.That(untouched && ReferenceEquals(run.Foreground, brush) && ReferenceEquals(border.Background, brush)).IsTrue();
    }

    /// <summary>Verifies an element with brushes of its own is handed the brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mirror_HandsTheBrushToATarget()
    {
        var brush = new SolidColorBrush(Colors.Red);
        var target = new BrushTarget();
        Design.Mirror(target, BackgroundName, brush, true);
        await Assert.That(target.Property == BackgroundName && ReferenceEquals(target.Brush, brush)).IsTrue();
    }

    /// <summary>An element that takes the design brushes itself.</summary>
    private sealed class BrushTarget : FrameworkElement, IDesignBrushTarget
    {
        /// <summary>Gets the property last asked for.</summary>
        internal string? Property { get; private set; }

        /// <summary>Gets the brush last given.</summary>
        internal Brush? Brush { get; private set; }

        /// <inheritdoc/>
        public void ApplyDesignBrush(string property, Brush? brush)
        {
            Property = property;
            Brush = brush;
        }
    }
}

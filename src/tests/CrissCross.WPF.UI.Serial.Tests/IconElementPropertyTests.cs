// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>IconElement</c> and its converter.</summary>
public sealed partial class IconElementPropertyTests
{
    /// <summary>The largest generated size.</summary>
    private const int Largest = 200;

    /// <summary>Verifies the single child is laid out in the offered space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_PassesThroughToTheChild() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeIcon(),
            Gen.Select(Gen.Int[1, Largest], Gen.Int[1, Largest], Drawn.Of<int, int>),
            static (icon, size) =>
            {
                var offered = new Size(size.First, size.Second);
                icon.Measure(offered);
                icon.Arrange(new(offered));
                return icon.Children == 1 && icon.Child(0) is System.Windows.Controls.Grid grid
                    && grid.Children.Count == 1 && icon.Created == 1 && !icon.Focusable;
            })).IsTrue();

    /// <summary>Verifies the measure pass asks for no more than it is offered, and the arrange pass takes all it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Overrides_MeasureWithinTheSpaceAndArrangeAllOfIt() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeIcon(),
            Gen.Select(Gen.Int[1, Largest], Gen.Int[1, Largest], Drawn.Of<int, int>),
            static (icon, size) =>
            {
                var offered = new Size(size.First, size.Second);
                var measured = icon.ExposedMeasure(offered);
                return measured.Width <= offered.Width && measured.Height <= offered.Height && icon.ExposedArrange(offered) == offered;
            })).IsTrue();

    /// <summary>Verifies only the first child exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetVisualChild_RejectsOtherIndexes() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeIcon(),
            Gen.Int.Where(static index => index != 0),
            static (icon, index) =>
            {
                try
                {
                    _ = icon.Child(index);
                    return false;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return true;
                }
            })).IsTrue();

    /// <summary>Verifies a changed foreground is reported once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Foreground_ReportsChanges() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeIcon(),
            UiValues.AnyColor,
            static (icon, color) =>
            {
                var changes = icon.Changes;
                var brush = new SolidColorBrush(color);
                icon.Foreground = brush;
                return ReferenceEquals(icon.GetValue(IconElement.ForegroundProperty), brush) && icon.Changes == changes + 1;
            })).IsTrue();

    /// <summary>Verifies coercion accepts icons, builds from a source and refuses anything else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coerce_OnlyAllowsIcons()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var owner = new Border();
            var icon = new SymbolIcon();
            var element = new IconSourceElement();
            var empty = element.CreateIconElement() is null && IconElement.Coerce(owner, element) is null;
            element.IconSource = new SymbolIconSource();
            var built = element.CreateIconElement() is SymbolIcon && IconElement.Coerce(owner, element) is SymbolIcon;
            var passed = ReferenceEquals(IconElement.Coerce(owner, icon), icon) && IconElement.Coerce(owner, null) is null;
            try
            {
                _ = IconElement.Coerce(owner, owner);
                return false;
            }
            catch (ArgumentException)
            {
                try
                {
                    element.Measure(new(1, 1));
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return empty && built && passed;
                }
            }
        }
    }

    /// <summary>Verifies the converter turns symbols into icons, filled ones filled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Converter_BuildsSymbolIcons()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var converter = new IconElementConverter();
            Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(
                (regular, filled) =>
                {
                    var plain = converter.ConvertFrom(null, null, regular) as SymbolIcon;
                    var solid = converter.ConvertFrom(null, null, filled) as SymbolIcon;
                    return plain?.Symbol == regular && !plain.Filled && solid?.Symbol == filled.Swap() && solid.Filled;
                },
                iter: 40,
                threads: 1);
            var limited = converter.CanConvertFrom(null, typeof(SymbolRegular))
                && converter.CanConvertFrom(null, typeof(SymbolFilled))
                && !converter.CanConvertFrom(null, typeof(string))
                && !converter.CanConvertTo(null, typeof(string))
                && converter.ConvertFrom(null, null, "text") is null;
            try
            {
                _ = converter.ConvertTo(null, null, null, typeof(string));
                return false;
            }
            catch (NotSupportedException)
            {
                return limited;
            }
        }
    }

    /// <summary>An icon that records what happens to it.</summary>
    [DebuggerDisplay("ProbeIcon: {Changes}")]
    private sealed class ProbeIcon : IconElement
    {
        /// <summary>Gets the number of foreground changes.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the number of times the child was created.</summary>
        internal int Created { get; private set; }

        /// <summary>Gets the number of visual children.</summary>
        internal int Children => VisualChildrenCount;

        /// <summary>Gets a visual child.</summary>
        /// <param name="index">The index.</param>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Visual Child(int index) => GetVisualChild(index);

        /// <summary>Runs the measure pass.</summary>
        /// <param name="available">The space offered.</param>
        /// <returns>The size asked for.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size ExposedMeasure(Size available) => MeasureOverride(available);

        /// <summary>Runs the arrange pass.</summary>
        /// <param name="final">The space given.</param>
        /// <returns>The size taken.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size ExposedArrange(Size final) => ArrangeOverride(final);

        /// <inheritdoc/>
        protected override UIElement InitializeChildren()
        {
            Created++;
            return new Border();
        }

        /// <inheritdoc/>
        protected override void OnForegroundChanged(DependencyPropertyChangedEventArgs args)
        {
            base.OnForegroundChanged(args);
            Changes++;
        }
    }
}

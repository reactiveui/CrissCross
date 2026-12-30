// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Arc = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Arc = CrissCross.Avalonia.UI.Controls.Arc;
#endif
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the display control tests share.</summary>
internal static class DisplayControlPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The side of the things drawn.</summary>
    internal const int Side = 200;

    /// <summary>Lays out an arc and checks its size and ends.</summary>
    /// <param name="start">The first angle.</param>
    /// <param name="end">The second angle.</param>
    /// <param name="turnsBack">Whether it sweeps counter clockwise.</param>
    /// <returns><see langword="true"/> when it spans them.</returns>
    internal static bool Spans(int start, int end, bool turnsBack)
    {
        const double half = 180;
        var sweep = turnsBack ? SweepDirection.CounterClockwise : SweepDirection.Clockwise;
        var arc = new ExposedArc { StartAngle = start, EndAngle = end, SweepDirection = sweep, StrokeThickness = 1 };
        arc.Measure(new(Side, Side));
        arc.Arrange(new(0, 0, Side, Side));
        _ = arc.Define();
        return arc.IsLargeArc == Math.Abs(end - start) > half && arc.Definitions > 0;
    }

    /// <summary>Applies a gauge template and counts what it draws.</summary>
    /// <param name="major">The major divisions.</param>
    /// <param name="minor">The minor divisions.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the scale is right.</returns>
    internal static bool Draws(int major, int minor, int value)
    {
        var canvas = new Canvas { Name = "PART_ScaleCanvas" };
        var gauge = new ExposedGauge
        {
            MajorDivisionsCount = major,
            MinorDivisionsCount = minor,
            Value = value,
            Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<CircularGauge>((_, scope) =>
            {
                scope.Register("PART_ScaleCanvas", canvas);
                return canvas;
            }),
        };
        using ControlHost host = new(gauge);

        // A tick and a label for each division and the end, then the minor ticks between.
        const int tickAndLabel = 2;
        var ticks = major > 0 ? ((major + 1) * tickAndLabel) + (major * Math.Max(0, minor - 1)) : 0;
        if (canvas.Children.Count != ticks || gauge.Templates != 1)
        {
            return false;
        }

        foreach (var child in canvas.Children)
        {
            var isPlaced = child is Line line
                ? double.IsFinite(line.StartPoint.X) && double.IsFinite(line.EndPoint.Y)
                : double.IsFinite(Canvas.GetLeft(child)) && double.IsFinite(Canvas.GetTop(child));
            if (!isPlaced)
            {
                return false;
            }
        }

        var range = gauge.MaxValue - gauge.MinValue;
        var expected = gauge.ScaleStartAngle + ((Math.Clamp(value, gauge.MinValue, gauge.MaxValue) - gauge.MinValue) / range * gauge.ScaleSweepAngle);
        return Math.Abs(gauge.PointerAngle - expected) <= double.Epsilon * Side * Side;
    }

    /// <summary>An arc which gives its geometry.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedArc: {StartAngle}")]
    internal sealed class ExposedArc : Arc
    {
        /// <summary>Gets the geometries made.</summary>
        internal int Definitions { get; private set; }

        /// <summary>Makes the geometry.</summary>
        /// <returns>The geometry.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal Geometry? Define() => CreateDefiningGeometry();

        /// <inheritdoc/>
        protected override Geometry? CreateDefiningGeometry()
        {
            if (StrokeThickness > 0)
            {
                Definitions++;
            }

            return base.CreateDefiningGeometry();
        }
    }

    /// <summary>A progress ring which works out its angle when asked.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedRing: {Progress}")]
    internal sealed class ExposedRing : ProgressRing
    {
        /// <summary>Works out the angle again.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Update() => UpdateProgressAngle();
    }

    /// <summary>A colour card which counts its notifications.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedCard: {Colours}")]
    internal sealed class ExposedCard : CardColor
    {
        /// <summary>Gets the changes of subtitle.</summary>
        internal int Subtitles { get; private set; }

        /// <summary>Gets the changes of colour.</summary>
        internal int Colours { get; private set; }

        /// <summary>Gets the changes of brush.</summary>
        internal int Brushes { get; private set; }

        /// <inheritdoc/>
        protected override void OnSubtitlePropertyChanged()
        {
            if (Every.Ran(base.OnSubtitlePropertyChanged))
            {
                Subtitles++;
            }
        }

        /// <inheritdoc/>
        protected override void OnColorPropertyChanged()
        {
            if (Every.Ran(base.OnColorPropertyChanged))
            {
                Colours++;
            }
        }

        /// <inheritdoc/>
        protected override void OnBrushPropertyChanged()
        {
            if (Every.Ran(base.OnBrushPropertyChanged))
            {
                Brushes++;
            }
        }
    }

    /// <summary>A gauge which counts its templates.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedGauge: {Value}")]
    internal sealed class ExposedGauge : CircularGauge
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (e is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e!);
        }
    }

    /// <summary>A busy overlay which counts its operations.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedOverlay: {IsBusy}")]
    internal sealed class ExposedOverlay : BusyOverlay
    {
        /// <summary>Gets the changes of operation.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == OperationProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A command button which counts starts.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedButton: {State}")]
    internal sealed class ExposedButton : CommandButton
    {
        /// <summary>Gets the changes of executing.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == IsExecutingProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A chip which counts its models.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedChip: {Text}")]
    internal sealed class ExposedChip : Chip
    {
        /// <summary>Gets the changes of model.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ModelProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A fluent window which counts changes of its chrome.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedWindow: {ExtendsContentIntoTitleBar}")]
    internal sealed class ExposedWindow : FluentWindow
    {
        /// <summary>Gets the changes of the title bar setting.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ExtendsContentIntoTitleBarProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A process value indicator which can be initialized by hand.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedIndicator: {DisplayText}")]
    internal sealed class ExposedIndicator : ProcessValueIndicator
    {
        /// <summary>Gets the initializations.</summary>
        internal int Initializations { get; private set; }

        /// <summary>Initializes it.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized();

        /// <inheritdoc/>
        protected override void OnInitialized()
        {
            if (Every.Ran(base.OnInitialized))
            {
                Initializations++;
            }
        }
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures drawing, navigation, input, layout and the message queue of controls that keep state.</summary>
[System.Diagnostics.DebuggerDisplay("UiControlBenchmarks: {_thread}")]
[MemoryDiagnoser]
public class UiControlBenchmarks
{
    /// <summary>The number of changes of an operation.</summary>
    private const int Changes = 20;

    /// <summary>The number of items laid out.</summary>
    private const int Items = 200;

    /// <summary>The largest number the number box takes.</summary>
    private const int Largest = 1000;

    /// <summary>How far the gauge reading moves at each change.</summary>
    private const int Step = 3;

    /// <summary>The narrow layout width.</summary>
    private const int Narrow = 320;

    /// <summary>The wide layout width.</summary>
    private const int Wide = 640;

    /// <summary>The layout height.</summary>
    private const int Height = 480;

    /// <summary>The thread the controls live on.</summary>
    private UiStaThread? _thread;

    /// <summary>A gauge with the parts of its template.</summary>
    private CircularGauge? _gauge;

    /// <summary>A navigation view with three pages.</summary>
    private NavigationView? _view;

    /// <summary>A number box.</summary>
    private NumberBox? _number;

    /// <summary>A panel that makes only the items in view.</summary>
    private VirtualizingItemsControl? _list;

    /// <summary>A color picker.</summary>
    private ColorSliders? _picker;

    /// <summary>Makes the controls.</summary>
    /// <returns>A task that completes when they are made.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        _thread = await UiStaThread.StartAsync();
        _ = _thread.Run(() =>
        {
            _gauge = Gauge();
            _view = View();
            _number = new() { Minimum = 0, Maximum = Largest };
            _list = List();
            _picker = new();
            return true;
        });
    }

    /// <summary>Stops the thread.</summary>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cleanup() => _thread!.Dispose();

    /// <summary>Makes a gauge and draws its dial.</summary>
    /// <returns>The gauge.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object DrawGauge() => _thread!.Run(static () => Gauge());

    /// <summary>Moves the pointer of a gauge.</summary>
    /// <returns>The last reading.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double MoveGauge() => _thread!.Run(() =>
    {
        for (var i = 0; i < Changes; i++)
        {
            _gauge!.Value = i * Step;
        }

        return _gauge!.Value;
    });

    /// <summary>Navigates between pages and goes back.</summary>
    /// <returns>Whether it could go back.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate() => _thread!.Run(() =>
    {
        _ = _view!.Navigate("first");
        _ = _view.Navigate("second");
        _ = _view.Navigate("third");
        var went = _view.GoBack();
        _view.ClearJournal();
        return went;
    });

    /// <summary>Puts numbers into a number box.</summary>
    /// <returns>The last value.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double? EnterNumbers() => _thread!.Run(() =>
    {
        for (var i = 0; i < Changes; i++)
        {
            _number!.Value = i;
        }

        return _number!.Value;
    });

    /// <summary>Lays out a wrapping list at two widths.</summary>
    /// <returns>The height.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double LayOut() => _thread!.Run(() =>
    {
        LayOutAt(_list!, Narrow);
        LayOutAt(_list!, Wide);
        return _list!.DesiredSize.Height;
    });

    /// <summary>Makes icons and builds their visual trees.</summary>
    /// <returns>The last icon.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object MakeIcons() => _thread!.Run(static () =>
    {
        SymbolIcon icon = new();
        for (var i = 0; i < Changes; i++)
        {
            icon = new();
            icon.Measure(new(Narrow, Height));
        }

        return icon;
    });

    /// <summary>Makes a color picker.</summary>
    /// <returns>The picker.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object MakePicker() => _thread!.Run(static () => new ColorSliders());

    /// <summary>Changes the color of a picker, which updates each of its parts.</summary>
    /// <returns>The last color.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object PickColors() => _thread!.Run(() =>
    {
        for (var i = 0; i < Changes; i++)
        {
            _picker!.SelectedColor = System.Windows.Media.Color.FromRgb((byte)i, (byte)(i * Step), (byte)Changes);
        }

        return _picker!.SelectedColor;
    });

    /// <summary>Queues messages on a presenter and lets go of them.</summary>
    /// <returns>The presenter.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object QueueSnackbars() => _thread!.Run(static () =>
    {
        SnackbarPresenter presenter = new();
        for (var i = 0; i < Changes; i++)
        {
            presenter.AddToQue(new(presenter));
        }

        presenter.Dispose();
        return presenter;
    });

    /// <summary>Lays out an element at a width.</summary>
    /// <param name="element">The element.</param>
    /// <param name="width">The width.</param>
    private static void LayOutAt(UIElement element, int width)
    {
        element.Measure(new(width, Height));
        element.Arrange(new(0, 0, width, Height));
        element.UpdateLayout();
    }

    /// <summary>Makes a gauge with the parts its drawing needs.</summary>
    /// <returns>The gauge.</returns>
    private static CircularGauge Gauge()
    {
        var root = new FrameworkElementFactory(typeof(Grid)) { Name = "LayoutRoot" };
        root.AppendChild(new(typeof(Path)) { Name = "Pointer" });
        root.AppendChild(new(typeof(Ellipse)) { Name = "PointerCap" });
        var gauge = new CircularGauge { Template = new(typeof(CircularGauge)) { VisualTree = root } };
        _ = gauge.ApplyTemplate();

        // Moving the pointer animates the rotation that leads its transform group, as the control's own template lays it out.
        var rotation = new System.Windows.Media.TransformGroup();
        rotation.Children.Add(new System.Windows.Media.RotateTransform());
        ((Path)gauge.Template.FindName("Pointer", gauge)).RenderTransform = rotation;
        return gauge;
    }

    /// <summary>Makes a navigation view with three pages.</summary>
    /// <returns>The view.</returns>
    private static NavigationView View()
    {
        PageRegistrations.Register(static _ => new Border());
        PageRegistrations.Register(static _ => new TextBlock());
        PageRegistrations.Register(static _ => new Grid());

        var root = new FrameworkElementFactory(typeof(StackPanel));
        root.AppendChild(new(typeof(NavigationViewContentPresenter)) { Name = "PART_NavigationViewContentPresenter" });
        var view = new NavigationView();
        view.BeginInit();
        _ = view.MenuItems.Add(new NavigationViewItem("First", typeof(Border)) { TargetPageTag = "first" });
        _ = view.MenuItems.Add(new NavigationViewItem("Second", typeof(TextBlock)) { TargetPageTag = "second" });
        _ = view.MenuItems.Add(new NavigationViewItem("Third", typeof(Grid)) { TargetPageTag = "third" });
        view.EndInit();
        view.Template = new(typeof(NavigationView)) { VisualTree = root };
        _ = view.ApplyTemplate();
        return view;
    }

    /// <summary>Makes a list that wraps its items and makes only those in view.</summary>
    /// <returns>The list.</returns>
    private static VirtualizingItemsControl List()
    {
        List<int> items = [];
        for (var i = 0; i < Items; i++)
        {
            items.Add(i);
        }

        var list = new VirtualizingItemsControl { ItemsPanel = new(new(typeof(VirtualizingWrapPanel))), ItemsSource = items };
        _ = list.ApplyTemplate();
        return list;
    }
}

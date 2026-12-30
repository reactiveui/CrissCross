// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Binding.Reactive.Observables;
#else
using ReactiveUI.Binding.Observables;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

using Horizontal = Microsoft.UI.Xaml.HorizontalAlignment;
using Vertical = Microsoft.UI.Xaml.VerticalAlignment;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>The panel of a live chart that edits the name, color, visibility and line width of one series.</summary>
[System.Diagnostics.DebuggerDisplay("RightPropertiesView: {BindingRoot}")]
public partial class RightPropertiesView : UserControl, IViewFor<RightPropertiesViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(RightPropertiesViewModel),
        typeof(RightPropertiesView),
        new(null));

    /// <summary>The width of the panel.</summary>
    private const double PanelWidth = 210;

    /// <summary>The width of an editor.</summary>
    private const double EditorWidth = 100;

    /// <summary>The height of a row that holds an editor.</summary>
    private const double RowHeight = 40;

    /// <summary>The size of the heading text.</summary>
    private const double HeadingFontSize = 19;

    /// <summary>The size of the label text.</summary>
    private const double LabelFontSize = 12;

    /// <summary>The space around the content.</summary>
    private const double ContentMargin = 10;

    /// <summary>The radius of the corners of the border.</summary>
    private const double BorderRadius = 10;

    /// <summary>The box that edits the name of the series.</summary>
    private readonly TextBox _itemName = new() { Width = EditorWidth, VerticalAlignment = Vertical.Center, FontSize = LabelFontSize };

    /// <summary>The list that chooses the color of the series.</summary>
    private readonly ComboBox _colors = new() { Width = EditorWidth, VerticalAlignment = Vertical.Center };

    /// <summary>The list that chooses whether the series is shown.</summary>
    private readonly ComboBox _visibility = new() { Width = EditorWidth, VerticalAlignment = Vertical.Center };

    /// <summary>The box that edits the line width of the series.</summary>
    private readonly NumberBox _lineWidth = new() { Width = EditorWidth, VerticalAlignment = Vertical.Center, FontSize = LabelFontSize, Minimum = 0 };

    /// <summary>The button that applies the edits to the series.</summary>
    private readonly Button _save = new() { Content = "Save", HorizontalAlignment = Horizontal.Center, FontSize = LabelFontSize };

    /// <summary>Initializes a new instance of the <see cref="RightPropertiesView"/> class.</summary>
    public RightPropertiesView()
    {
        Content = BuildContent();

        // The chart gives the editor a series as soon as one is chosen, which is before the editor is first shown.
        RightPropertiesViewModel viewModel = new();
        ViewModel = viewModel;
        DataContext = viewModel;
        _ = this.WhenActivated(BindViewModel);
    }

    /// <summary>Gets the view model, for the debugger.</summary>
    public RightPropertiesViewModel? BindingRoot => ViewModel;

    /// <summary>Gets or sets the view model.</summary>
    public RightPropertiesViewModel? ViewModel
    {
        get => (RightPropertiesViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (RightPropertiesViewModel?)value;
    }

    /// <summary>Gets the box that edits the name of the series.</summary>
    public TextBox ItemNameTextBox => _itemName;

    /// <summary>Gets the box that edits the line width of the series.</summary>
    public NumberBox LineWidthNumberBox => _lineWidth;

    /// <summary>Gets the list that chooses the color of the series.</summary>
    public ComboBox ColorsComboBox => _colors;

    /// <summary>Gets the list that chooses whether the series is shown.</summary>
    public ComboBox VisibilityComboBox => _visibility;

    /// <summary>Gets the button that applies the edits to the series.</summary>
    public Button SaveButton => _save;

    /// <summary>Gets the line width a number box holds. An empty box holds no number, which counts as zero.</summary>
    /// <param name="value">The value of the number box.</param>
    /// <returns>The line width.</returns>
    internal static double LineWidthOf(double value) => double.IsNaN(value) ? 0 : value;

    /// <summary>Makes a label of the panel.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The label.</returns>
    private static TextBlock CreateLabel(string text) => new()
    {
        Text = text,
        Margin = new(ContentMargin, 0, 0, 0),
        VerticalAlignment = Vertical.Center,
        FontSize = LabelFontSize,
        FontWeight = FontWeights.Medium,
        Foreground = Brushes.LightGray,
        TextWrapping = TextWrapping.Wrap,
    };

    /// <summary>Adds a labelled editor as the next row of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="label">The label.</param>
    /// <param name="editor">The editor.</param>
    private static void AddRow(Grid grid, string label, FrameworkElement editor)
    {
        var row = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new() { Height = new(RowHeight) });
        var text = CreateLabel(label);
        AutomationProperties.SetName(editor, label);
        Grid.SetRow(text, row);
        Grid.SetRow(editor, row);
        Grid.SetColumn(editor, 1);
        grid.Children.Add(text);
        grid.Children.Add(editor);
    }

    /// <summary>Makes the content of the control.</summary>
    /// <returns>The root of the content.</returns>
    private Border BuildContent()
    {
        Grid editors = new();
        editors.ColumnDefinitions.Add(new());
        editors.ColumnDefinitions.Add(new());
        editors.RowDefinitions.Add(new() { Height = new(RowHeight) });
        TextBlock heading = new()
        {
            Text = "Line Properties",
            HorizontalAlignment = Horizontal.Center,
            VerticalAlignment = Vertical.Center,
            FontSize = HeadingFontSize,
            FontWeight = FontWeights.Medium,
            Foreground = Brushes.LightGray,
        };
        Grid.SetColumnSpan(heading, editors.ColumnDefinitions.Count);
        editors.Children.Add(heading);
        AddRow(editors, "Name", _itemName);
        AddRow(editors, "Color", _colors);
        AddRow(editors, "Visibility", _visibility);
        AddRow(editors, "Line Width", _lineWidth);

        Grid layout = new() { Width = PanelWidth };
        layout.RowDefinitions.Add(new());
        layout.RowDefinitions.Add(new() { Height = new(RowHeight) });
        layout.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = editors });
        Grid.SetRow(_save, 1);
        layout.Children.Add(_save);

        return new() { Margin = new(ContentMargin, 0, 0, 0), BorderBrush = Brushes.Gray, BorderThickness = new(1), CornerRadius = new(BorderRadius), Child = layout };
    }

    /// <summary>Keeps the editors and the view model the same while the view is shown.</summary>
    /// <param name="disposables">The subscriptions that end when the view is hidden.</param>
    /// <remarks>
    /// A change of the view model reaches its editor a little later, on the application thread. By then the user may have
    /// typed again, so the editor is given what the view model holds at that moment, not the value that was queued. Giving
    /// it the queued value would undo the newer edit, which the view model would then report again, without end.
    /// </remarks>
    private void BindViewModel(ActivationDisposable disposables)
    {
        var viewModel = ViewModel!;
        _colors.ItemsSource = viewModel.LineColors;
        _visibility.ItemsSource = viewModel.Visibilities;
        _save.Command = viewModel.SaveConfiguration;
        _ = Disposable.Create(_save, static save => save.Command = null).DisposeWith(disposables);

        _ = new PropertyObservable<string?>(
                viewModel,
                nameof(RightPropertiesViewModel.ItemName),
                static source => ((RightPropertiesViewModel)source).ItemName,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ => _itemName.Text = viewModel.ItemName ?? string.Empty)
            .DisposeWith(disposables);
        TextChangedEventHandler nameChanged = (_, _) => viewModel.ItemName = _itemName.Text;
        _itemName.TextChanged += nameChanged;
        _ = Disposable.Create(new HandlerOf<TextBox, TextChangedEventHandler>(_itemName, nameChanged), static added => added.Source.TextChanged -= added.Handler)
            .DisposeWith(disposables);

        _ = new PropertyObservable<double>(
                viewModel,
                nameof(RightPropertiesViewModel.LineWidth),
                static source => ((RightPropertiesViewModel)source).LineWidth,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ => _lineWidth.Value = viewModel.LineWidth)
            .DisposeWith(disposables);
        Windows.Foundation.TypedEventHandler<NumberBox, NumberBoxValueChangedEventArgs> widthChanged = (_, e) => viewModel.LineWidth = LineWidthOf(e.NewValue);
        _lineWidth.ValueChanged += widthChanged;
        _ = Disposable.Create(
                new HandlerOf<NumberBox, Windows.Foundation.TypedEventHandler<NumberBox, NumberBoxValueChangedEventArgs>>(_lineWidth, widthChanged),
                static added => added.Source.ValueChanged -= added.Handler)
            .DisposeWith(disposables);

        _ = new PropertyObservable<string?>(
                viewModel,
                nameof(RightPropertiesViewModel.LineColor),
                static source => ((RightPropertiesViewModel)source).LineColor,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ => _colors.SelectedItem = viewModel.LineColor)
            .DisposeWith(disposables);
        SelectionChangedEventHandler colorChanged = (_, _) => viewModel.LineColor = _colors.SelectedItem as string;
        _colors.SelectionChanged += colorChanged;
        _ = Disposable.Create(new HandlerOf<ComboBox, SelectionChangedEventHandler>(_colors, colorChanged), static added => added.Source.SelectionChanged -= added.Handler)
            .DisposeWith(disposables);

        _ = new PropertyObservable<string?>(
                viewModel,
                nameof(RightPropertiesViewModel.ItemVisibility),
                static source => ((RightPropertiesViewModel)source).ItemVisibility,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ => _visibility.SelectedItem = viewModel.ItemVisibility)
            .DisposeWith(disposables);
        SelectionChangedEventHandler visibilityChanged = (_, _) => viewModel.ItemVisibility = _visibility.SelectedItem as string;
        _visibility.SelectionChanged += visibilityChanged;
        _ = Disposable.Create(new HandlerOf<ComboBox, SelectionChangedEventHandler>(_visibility, visibilityChanged), static added => added.Source.SelectionChanged -= added.Handler)
            .DisposeWith(disposables);
    }
}

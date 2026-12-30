// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.SourceGenerators;
#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationModel : ReactiveObject, IRxObject
{
    /// <summary>The destination view model type, or null for an item that does not navigate.</summary>
    private readonly Type? _viewModel;

    /// <summary>The items whose selection or expansion state this item can update.</summary>
    private readonly ICollection<NavigationModel> _navigationModels;

    /// <summary>The service or breadcrumb bar that receives navigation requests.</summary>
    private readonly IUseHostedNavigation _navigationService;

    /// <summary>Stores the name visibility.</summary>
    private Visibility _isNameVisible;

    /// <summary>Stores the selected indicator visibility.</summary>
    private Visibility _isSelectedVisible;

    /// <summary>Stores the expander horizontal alignment.</summary>
    private HorizontalAlignment _isExpanderHorizontalAlignment;

    /// <summary>Stores the expander vertical alignment.</summary>
    private VerticalAlignment _isExpanderVerticalAlignment;

    /// <summary>Gets or sets the label shown for the item and passed to breadcrumb navigation.</summary>
    /// <value>The display name. It starts empty.</value>
    [Reactive]
    private string _name = string.Empty;

    /// <summary>Gets or sets the icon shown for the item, or null when there is no icon.</summary>
    [Reactive]
    private UiIcon? _icon;

    /// <summary>Gets or sets a value indicating whether this item controls expansion instead of displaying a regular label.</summary>
    /// <value>True for an expander. If the item also has a destination view model, its command navigates to that destination.</value>
    [Reactive]
    private bool _isExpander;

    /// <summary>Gets or sets a value indicating whether this instance is selected.</summary>
    /// <value>
    ///   <c>true</c> if this instance is selected; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isSelected;

    /// <summary>Gets or sets a value indicating whether the item is expanded. It starts expanded.</summary>
    [Reactive]
    private bool _isExpanded = true;

    /// <summary>Gets or sets the target host name for navigation that does not use a breadcrumb bar.</summary>
    /// <value>The host name. The default is <c>mainWindow</c>.</value>
    [Reactive]
    private string _navigationHost = "mainWindow";

    /// <summary>Gets or sets the item's visibility, including changes made by the navigation filter.</summary>
    [Reactive]
    private Visibility _visibility;

    /// <summary>Gets or sets the optional argument passed to the destination during navigation.</summary>
    [Reactive]
    private object? _parameter;

    /// <summary>The disposables and display name.</summary>
    private RxObjectState _rxState = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="NavigationModel" /> class.</summary>
    /// <param name="viewModel">The destination view model type, or null for an item that does not navigate.</param>
    /// <param name="navigationModels">The group of items to update on selection or expansion.</param>
    /// <exception cref="ArgumentNullException">The navigation item group is null.</exception>
    public NavigationModel(Type? viewModel, ICollection<NavigationModel> navigationModels)
        : this(viewModel, navigationModels, null) { }

    /// <summary>Initializes a new instance of the <see cref="NavigationModel"/> class.</summary>
    /// <param name="viewModel">The destination view model type, or null for an item that does not navigate.</param>
    /// <param name="navigationModels">The group of items to update on selection or expansion.</param>
    /// <param name="navigationService">The service to use for navigation. Null uses this item's default routing.</param>
    /// <exception cref="ArgumentNullException">The navigation item group is null.</exception>
    public NavigationModel(
        Type? viewModel,
        ICollection<NavigationModel> navigationModels,
        IUseHostedNavigation? navigationService)
    {
        _viewModel = viewModel;
        _navigationModels = navigationModels ?? throw new ArgumentNullException(nameof(navigationModels));
        _navigationService = navigationService ?? this;
        NavigateCommand = ReactiveCommand.Create(Navigate);
        InitializeObservableProperties();
    }

    /// <summary>Gets the command that navigates to the destination or toggles expansion for an expander with no destination.</summary>
    public ReactiveCommand<Unit, Unit> NavigateCommand { get; }

    /// <summary>Gets the name visibility.</summary>
    public Visibility IsNameVisible
    {
        get => _isNameVisible;
        private set => this.RaiseAndSetIfChanged(ref _isNameVisible, value);
    }

    /// <summary>Gets the selected indicator visibility.</summary>
    public Visibility IsSelectedVisible
    {
        get => _isSelectedVisible;
        private set => this.RaiseAndSetIfChanged(ref _isSelectedVisible, value);
    }

    /// <summary>Gets the expander horizontal alignment.</summary>
    public HorizontalAlignment IsExpanderHorizontalAlignment
    {
        get => _isExpanderHorizontalAlignment;
        private set => this.RaiseAndSetIfChanged(ref _isExpanderHorizontalAlignment, value);
    }

    /// <summary>Gets the expander vertical alignment.</summary>
    public VerticalAlignment IsExpanderVerticalAlignment
    {
        get => _isExpanderVerticalAlignment;
        private set => this.RaiseAndSetIfChanged(ref _isExpanderVerticalAlignment, value);
    }

    /// <inheritdoc/>
    string? IRxObject.Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _rxState.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _rxState, value);
    }

    /// <summary>Gets a value indicating whether the instance is disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _rxState);

    /// <summary>Gets the subscriptions that are released with this instance.</summary>
    protected CompositeDisposable Disposables => _rxState.Disposables;

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Releases the subscriptions.</summary>
    /// <param name="disposing">True to release managed resources.</param>
    protected virtual void Dispose(bool disposing) => RxObjectOperations.Dispose(in _rxState, disposing);

    /// <summary>Tracks when the item should display its name.</summary>
    /// <returns>A stream that shows the name for expanded regular items. Otherwise, it collapses the name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<Visibility> ObserveIsNameVisible() =>
        this.WhenAnyValue(
            static x => x.IsExpanded,
            static x => x.IsExpander,
            static (isExpanded, isExpander) => isExpanded && !isExpander ? Visibility.Visible : Visibility.Collapsed);

    /// <summary>Tracks horizontal alignment for expander and regular items.</summary>
    /// <returns>A stream that aligns an expander to the left and stretches a regular item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<HorizontalAlignment> ObserveIsExpanderHorizontalAlignment() =>
        this.WhenAnyValue(static x => x.IsExpander).Select(static x => x ? HorizontalAlignment.Left : HorizontalAlignment.Stretch);

    /// <summary>Tracks vertical alignment for expander and regular items.</summary>
    /// <returns>A stream that aligns an expander to the top and stretches a regular item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<VerticalAlignment> ObserveIsExpanderVerticalAlignment() =>
        this.WhenAnyValue(static x => x.IsExpander).Select(static x => x ? VerticalAlignment.Top : VerticalAlignment.Stretch);

    /// <summary>Connects the derived observable properties for this model.</summary>
    private void InitializeObservableProperties()
    {
        _ = ObserveIsNameVisible().Subscribe(value => IsNameVisible = value).DisposeWith(Disposables);
        _ = ObserveIsSelectedVisible().Subscribe(value => IsSelectedVisible = value).DisposeWith(Disposables);
        _ = ObserveIsExpanderHorizontalAlignment()
            .Subscribe(value => IsExpanderHorizontalAlignment = value)
            .DisposeWith(Disposables);
        _ = ObserveIsExpanderVerticalAlignment()
            .Subscribe(value => IsExpanderVerticalAlignment = value)
            .DisposeWith(Disposables);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Size = Windows.Foundation.Size;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Generates new objects for properties that hold one. Each sample is a different instance.</summary>
internal static class ObjectValues
{
    /// <summary>A new icon.</summary>
    internal static readonly Gen<IconElement?> Icons = Gen.Const(static () => (IconElement?)new SymbolIcon());

    /// <summary>A new shape.</summary>
    internal static readonly Gen<Geometry> Shapes =
        UiValues.Number.Select(static size => (Geometry)Square(size));

    /// <summary>A new shape for a property that may be empty.</summary>
    internal static readonly Gen<Geometry?> OptionalShapes = Shapes.Select(static shape => (Geometry?)shape);

    /// <summary>A new busy operation.</summary>
    internal static readonly Gen<BusyOperation?> Operations =
        UiValues.Text.Select(static title => (BusyOperation?)new BusyOperation(title));

    /// <summary>A new chip group state.</summary>
    internal static readonly Gen<ChipGroupState?> ChipGroups =
        UiValues.Text.Select(static text => (ChipGroupState?)new ChipGroupState(One(new ChipModel(text, text))));

    /// <summary>A new chip.</summary>
    internal static readonly Gen<ChipModel?> Chips = UiValues.Text.Select(static text => (ChipModel?)new ChipModel(text, text));

    /// <summary>A new search query.</summary>
    internal static readonly Gen<SearchQueryState?> Queries =
        UiValues.Text.Select(static text => (SearchQueryState?)new SearchQueryState(text));

    /// <summary>A new segment selection.</summary>
    internal static readonly Gen<SegmentedSelectionState?> Selections =
        Gen.Const(static () => (SegmentedSelectionState?)new SegmentedSelectionState([]));

    /// <summary>New validation messages.</summary>
    internal static readonly Gen<IEnumerable<ValidationMessage>?> Messages =
        UiValues.Text.Select(static text => (IEnumerable<ValidationMessage>?)One(new ValidationMessage(text, text, text)));

    /// <summary>A new validation summary.</summary>
    internal static readonly Gen<ValidationSummaryState?> Summaries =
        Messages.Select(static messages => (ValidationSummaryState?)new ValidationSummaryState(messages));

    /// <summary>A new tree node.</summary>
    internal static readonly Gen<ReactiveTreeItem?> TreeItems =
        UiValues.Text.Select(static name => (ReactiveTreeItem?)new NamedTreeItem(name));

    /// <summary>A new list of navigation entries.</summary>
    internal static readonly Gen<IEnumerable<NavigationModel>> Entries =
        Gen.Const(static () => (IEnumerable<NavigationModel>)One(new NavigationModel(null, None())));

    /// <summary>A new badge.</summary>
    internal static readonly Gen<InfoBadge?> Badges = Gen.Const(static () => (InfoBadge?)new InfoBadge());

    /// <summary>A new number formatter.</summary>
    internal static readonly Gen<INumberFormatter> Formatters =
        Gen.Const(static () => (INumberFormatter)new ValidateNumberFormatter());

    /// <summary>A duration.</summary>
    internal static readonly Gen<Duration?> Durations = UiValues.Time.Select(static time => (Duration?)new Duration(time));

    /// <summary>A new address of an image.</summary>
    internal static readonly Gen<Uri> Addresses =
        UiValues.Text.Select(static name => new Uri($"https://example.invalid/{name}.gif"));

    /// <summary>A new image.</summary>
    internal static readonly Gen<ImageSource> Pictures = Gen.Const(static () => (ImageSource)new BitmapImage());

    /// <summary>A new image, for a property that may be empty.</summary>
    internal static readonly Gen<ImageSource?> OptionalPictures = Pictures.Select(static picture => (ImageSource?)picture);

    /// <summary>A size.</summary>
    internal static readonly Gen<Size> Sizes = Gen.Select(UiValues.Number, UiValues.Number, static (width, height) => new Size(width, height));

    /// <summary>A new data template.</summary>
    internal static readonly Gen<DataTemplate> Templates = Gen.Const(static () => new DataTemplate());

    /// <summary>A new style.</summary>
    internal static readonly Gen<Style> Styles = Gen.Const(static () => new Style());

    /// <summary>A moment in time.</summary>
    internal static readonly Gen<DateTimeOffset> Moments = UiValues.Date.Select(static date => new DateTimeOffset(date, TimeSpan.Zero));

    /// <summary>A moment in time or none.</summary>
    internal static readonly Gen<DateTimeOffset?> OptionalMoments = Moments.Nullable();

    /// <summary>A new collection holding one element.</summary>
    internal static readonly Gen<ObservableCollection<FrameworkElement>> ElementLists =
        Gen.Const(static () => new ObservableCollection<FrameworkElement> { new TextBlock() });

    /// <summary>Makes a square shape.</summary>
    /// <param name="size">The length of its sides.</param>
    /// <returns>The shape.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RectangleGeometry Square(double size) => new() { Rect = new(0, 0, size, size) };

    /// <summary>Makes a list that holds one item.</summary>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <param name="item">The item.</param>
    /// <returns>The list.</returns>
    private static List<T> One<T>(T item) => [item];

    /// <summary>Makes a list of no entries.</summary>
    /// <returns>The list.</returns>
    private static List<NavigationModel> None() => [];
}

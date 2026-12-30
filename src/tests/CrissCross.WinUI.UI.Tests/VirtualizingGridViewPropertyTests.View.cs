// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using NativeOrientation = Microsoft.UI.Xaml.Controls.Orientation;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;
using NativeWrapGrid = Microsoft.UI.Xaml.Controls.ItemsWrapGrid;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the column view, the containers and the items panel of <c>VirtualizingGridView</c>.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>The width and height of a shown grid.</summary>
    private const double Side = 200D;

    /// <summary>The view chooses the state and the template, the header row follows it, and a click is reported until disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewAndGridViewTemplateAndColumnHeaderClickAndOnApplyTemplateAndDispose_FollowTheView() =>
        await Assert.That(await ColumnViewChecks.FollowsTheView<Subject>(new(
            static () => new Subject(),
            static (control, template) => control.GridViewTemplate = template,
            static (control, view) => control.View = view,
            static control => control.View,
            static control => control.ViewState))).IsTrue();

    /// <summary>The view and the template are those of their dependency properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewPropertyAndGridViewTemplateProperty_HoldTheSettings() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            Gen.Bool,
            static (control, set) =>
            {
                var view = set ? new GridView() : null;
                control.SetValue(Subject.ViewProperty, view);
                var template = set ? (NativeTemplate)XamlReader.Load("<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" />") : null;
                control.SetValue(Subject.GridViewTemplateProperty, template);
                return ReferenceEquals(control.View, view) && ReferenceEquals(control.GridViewTemplate, template);
            })).IsTrue();

    /// <summary>A new container carries the view and the state, and every change of the state is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetContainerForItemOverrideAndPrepareContainerForItemOverrideAndOnViewStateChanged_CarryTheView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ContainerProbe(),
            Gen.Bool.Array[1, 6],
            static (control, shown) =>
            {
                foreach (var show in shown)
                {
                    var changes = control.Changes;
                    var before = control.ViewState;
                    var view = show ? new GridView() : null;
                    control.View = view;
                    var container = control.NewContainer();
                    control.Prepare(container, "item");
                    if (container is not ListViewItem item
                        || ReferenceEquals(container, control.NewContainer())
                        || !ReferenceEquals(item.View, view)
                        || item.ViewState != control.ViewState
                        || control.Changes < changes + (before == control.ViewState ? 0 : 1))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>The items panel wraps across the direction of scrolling, and a change of items or template forgets the item size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeItemsPanelAndOnItemsChangedAndOnItemTemplateChanged_FollowTheSettings()
    {
        var failure = string.Empty;
        _ = await ShownSamples.Sample(
            Gen.Select(Gen.Enum<NativeOrientation>(), Gen.Bool, Drawn.Of),
            (panel, settings) =>
            {
                var (orientation, byTemplate) = settings;
                var control = new ContainerProbe { Width = Side, Height = Side };
                control.Items.Add("one");
                control.Items.Add("two");
                _ = ShownSamples.Place(panel, control);
                control.Orientation = orientation;
                control.Initialize();
                panel.UpdateLayout();
                if (control.ItemsPanelRoot is not NativeWrapGrid wrap || wrap.Orientation == orientation)
                {
                    failure = $"{control.ItemsPanelRoot?.GetType().Name} {(control.ItemsPanelRoot as NativeWrapGrid)?.Orientation} {orientation}";
                    return true;
                }

                if (byTemplate)
                {
                    control.ItemTemplate = (DataTemplate)XamlReader.Load("<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid Width=\"30\" /></DataTemplate>");
                }
                else
                {
                    control.Items.Clear();
                }

                if (!double.IsNaN(wrap.ItemWidth) || !double.IsNaN(wrap.ItemHeight))
                {
                    failure = $"{byTemplate} {wrap.ItemWidth}x{wrap.ItemHeight}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>Reaches the protected members.</summary>
    private sealed class ContainerProbe : Subject
    {
        /// <summary>Initializes a new instance of the <see cref="ContainerProbe"/> class with the native style.</summary>
        internal ContainerProbe()
        {
            DefaultStyleKey = typeof(Microsoft.UI.Xaml.Controls.ListView);
            ItemsPanel = (Microsoft.UI.Xaml.Controls.ItemsPanelTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(
                "<ItemsPanelTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><ItemsWrapGrid /></ItemsPanelTemplate>");
        }

        /// <summary>Gets how often the view state changed.</summary>
        internal int Changes { get; private set; }

        /// <summary>Makes a container.</summary>
        /// <returns>The container.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal DependencyObject NewContainer() => GetContainerForItemOverride();

        /// <summary>Prepares a container.</summary>
        /// <param name="container">The container.</param>
        /// <param name="item">The item.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Prepare(DependencyObject container, object item) => PrepareContainerForItemOverride(container, item);

        /// <summary>Sets up the items panel.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => InitializeItemsPanel();

        /// <inheritdoc/>
        protected override void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
        {
            Changes++;
            base.OnViewStateChanged(e);
        }
    }
}

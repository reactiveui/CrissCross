// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using NativeListBase = Microsoft.UI.Xaml.Controls.ListViewBase;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the column view members of the two list controls with a plain model of them.</summary>
internal static class ColumnViewChecks
{
    /// <summary>The number of kinds of step.</summary>
    private const int Kinds = 4;

    /// <summary>The step that sets a view.</summary>
    private const int UseView = 0;

    /// <summary>The step that clears the view.</summary>
    private const int ClearView = 1;

    /// <summary>The step that disposes the control.</summary>
    private const int Release = 2;

    /// <summary>The width and height of a control.</summary>
    private const double Side = 200D;

    /// <summary>The items of a control.</summary>
    private static readonly string[] Items = ["one", "two"];

    /// <summary>Gets a template with a scroll viewer and a header row.</summary>
    private static string Template =>
        $"""
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         xmlns:controls="using:{typeof(GridViewHeaderRowPresenter).Namespace}">
          <Grid>
            <Grid.RowDefinitions>
              <RowDefinition Height="Auto" />
              <RowDefinition Height="*" />
            </Grid.RowDefinitions>
            <controls:GridViewHeaderRowPresenter x:Name="PART_HeaderRow" Height="20" />
            <ScrollViewer x:Name="ScrollViewer" Grid.Row="1">
              <ItemsPresenter />
            </ScrollViewer>
          </Grid>
        </ControlTemplate>
        """;

    /// <summary>Checks the view chooses the state and the template, the header row follows it, and a click is reported until disposal.</summary>
    /// <typeparam name="T">The control type.</typeparam>
    /// <param name="members">The members of the control.</param>
    /// <returns>True when every step agrees with the model.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> FollowsTheView<T>(ColumnViewMembers<T> members)
        where T : NativeListBase, IColumnViewList, IDisposable =>
        ShownSamples.Sample(
            Gen.Int[0, Kinds - 1].Array[1, 10],
            (panel, steps) =>
            {
                var control = members.Create();
                control.Width = Side;
                control.Height = Side;
                control.ItemsSource = Items;
                var template = (NativeTemplate)XamlReader.Load(Template);
                members.SetTemplate(control, template);
                _ = ShownSamples.Place(panel, control);
                var clicks = 0;
                control.ColumnHeaderClick += (_, _) => clicks++;
                var expectedClicks = 0;
                var disposed = false;
                foreach (var step in steps)
                {
                    Apply(members, control, step);
                    disposed |= step == Release;
                    panel.UpdateLayout();
                    if (!ShowsTheView(members, control, template, disposed))
                    {
                        return false;
                    }

                    if (disposed || members.GetView(control) is null)
                    {
                        continue;
                    }

                    var row = ShownSamples.Descendant<GridViewHeaderRowPresenter>(control)!;
                    row.OnHeaderClick(row, new());
                    expectedClicks++;
                    if (clicks != expectedClicks)
                    {
                        return false;
                    }
                }

                return true;
            });

    /// <summary>Does one step.</summary>
    /// <typeparam name="T">The control type.</typeparam>
    /// <param name="members">The members of the control.</param>
    /// <param name="control">The control.</param>
    /// <param name="step">The step.</param>
    private static void Apply<T>(ColumnViewMembers<T> members, T control, int step)
        where T : NativeListBase, IColumnViewList, IDisposable
    {
        switch (step)
        {
            case UseView:
            {
                members.SetView(control, new());
                break;
            }

            case ClearView:
            {
                members.SetView(control, null);
                break;
            }

            case Release:
            {
                control.Dispose();
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <summary>Gets whether the state, the template, the header row and the containers follow the view.</summary>
    /// <typeparam name="T">The control type.</typeparam>
    /// <param name="members">The members of the control.</param>
    /// <param name="control">The control.</param>
    /// <param name="template">The grid view template.</param>
    /// <param name="disposed">Whether the control has been disposed.</param>
    /// <returns>Whether everything matches.</returns>
    private static bool ShowsTheView<T>(ColumnViewMembers<T> members, T control, NativeTemplate template, bool disposed)
        where T : NativeListBase, IColumnViewList, IDisposable
    {
        var view = members.GetView(control);
        var expected = view is null ? ListViewViewState.Default : ListViewViewState.GridView;
        if (members.GetState(control) != expected || ReferenceEquals(control.Template, template) != (view is not null))
        {
            return false;
        }

        return view is null || PartsShow(control, view, disposed);
    }

    /// <summary>Gets whether the header row and the containers show a view.</summary>
    /// <param name="control">The control.</param>
    /// <param name="view">The view.</param>
    /// <param name="disposed">Whether the control has been disposed.</param>
    /// <returns>Whether they show it. A disposed control leaves a row it made earlier alone.</returns>
    private static bool PartsShow(DependencyObject control, GridView view, bool disposed) =>
        ShownSamples.Descendant<GridViewHeaderRowPresenter>(control) is { } row
        && (disposed || (ReferenceEquals(row.View, view) && ReferenceEquals(row.Columns, view.Columns)))
        && (ShownSamples.Descendant<ListViewItem>(control) is not { } item || (item.ViewState == ListViewViewState.GridView && ReferenceEquals(item.View, view)));
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Verifies a template button reports its item as clicked, at no position when the bar lacks it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_ReportsTheClickedItem() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BreadcrumbBar(),
            UiValues.Text,
            static (owner, item) =>
            {
                object? clicked = null;
                var index = 0;
                System.Windows.RoutedEventHandler handler = (_, args) =>
                {
                    var click = (BreadcrumbBarItemClickedEventArgs)args;
                    clicked = click.Item;
                    index = click.Index;
                };
                owner.AddHandler(BreadcrumbBar.ItemClickedRoutedEvent, handler);
                ((System.Windows.Input.ICommand)owner.TemplateButtonCommand).Execute(item);
                owner.RemoveHandler(BreadcrumbBar.ItemClickedRoutedEvent, handler);
                return ReferenceEquals(clicked, item) && index == -1;
            })).IsTrue();

    /// <summary>Verifies Command keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BreadcrumbBar(),
            BreadcrumbBar.CommandProperty,
            UiValues.Command,
            static (owner, value) => owner.Command = value,
            static owner => owner.Command)).IsTrue();
}

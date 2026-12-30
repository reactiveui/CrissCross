// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#else
using CrissCross.Avalonia.UI.Controls;
using PageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Checks a breadcrumb bar ignores a click which is on no item, and its template command refuses nothing but null.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BreadcrumbBar_IgnoresClicksOffItsItems()
    {
        Gen.String[Gen.Char['a', 'z'], 1, NavigationAbsentPartPropertyFixtures.Samples].Sample(
            static content =>
            {
                // The panel is painted so that a click lands on it, between the items.
                var bar = new BreadcrumbBar
                {
                    Width = Width,
                    Height = Height,
                    ItemsPanel = new FuncTemplate<global::Avalonia.Controls.Panel?>(static () => new global::Avalonia.Controls.StackPanel { Background = global::Avalonia.Media.Brushes.Red }),
                };
                var clicks = 0;
                bar.ItemClicked += (_, _) => clicks++;
                using var host = new ControlHost(bar);
                host.Click(bar);
                using var pointer = new Pointer(0, PointerType.Mouse, true);
                bar.RaiseEvent(new PointerReleasedEventArgs(new object(), pointer, bar, default, 0, default, KeyModifiers.None, MouseButton.Left));
                var command = (System.Windows.Input.ICommand)bar.GetValue(BreadcrumbBar.TemplateButtonCommandProperty)!;
                var isReady = command.CanExecute(content);
                command.Execute(content);
                Dispatcher.UIThread.RunJobs();
                return clicks == 0 && isReady;
            },
            iter: NavigationAbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new BreadcrumbBar().Command).IsNull();
    }
}

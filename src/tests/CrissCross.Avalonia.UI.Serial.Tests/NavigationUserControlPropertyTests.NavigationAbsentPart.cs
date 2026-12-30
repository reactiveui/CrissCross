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

/// <summary>Tests for <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Checks a navigation control is described by its text, or by its type when it gives none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationUserControl_DescribesItselfForTheDebugger()
    {
        Gen.String.Sample(
            static text => Describe(new NamedPage(text)) == text && Describe(new NamedPage(null)) == nameof(NamedPage),
            iter: Samples,
            threads: 1);

        await Assert.That(Describe(new NamedPage(null))).IsEqualTo(nameof(NamedPage));
    }

    /// <summary>Checks a view model set through the interface is the control's view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationUserControl_TakesItsViewModelThroughTheInterface()
    {
        Gen.Bool.Sample(
            static isSet =>
            {
                var page = new TypedPageControl();
                var model = isSet ? new PageModel() : null;
                ((IViewFor)page).ViewModel = model;
                return ReferenceEquals(page.ViewModel, model);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new TypedPageControl().ViewModel).IsNull();
    }
}

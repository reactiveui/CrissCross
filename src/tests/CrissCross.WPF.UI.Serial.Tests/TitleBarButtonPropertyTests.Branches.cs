// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>TitleBarButton</c>.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>A button can go back to having no role.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonType_CanBeSetBackToUnknown()
    {
        TitleBarButton button = new() { ButtonType = TitleBarButtonType.Close };
        button.ButtonType = TitleBarButtonType.Unknown;
        await Assert.That(button.ButtonType == TitleBarButtonType.Unknown).IsTrue();
    }
}

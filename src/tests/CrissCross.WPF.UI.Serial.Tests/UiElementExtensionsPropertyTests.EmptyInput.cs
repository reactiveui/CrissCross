// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Markup;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Trigger = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Configuration.Trigger;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>UiElementExtensions</c>.</summary>
public sealed class UiElementExtensionsPropertyTests
{
    /// <summary>An element with no place on screen, or a message with no place, is never under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMouseOverElement_IsFalseWithoutAPlace()
    {
        var element = new Border();
        await Assert.That(!element.IsMouseOverElement(IntPtr.Zero) && !element.IsMouseOverElement(1)).IsTrue();
    }
}

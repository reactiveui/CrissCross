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

/// <summary>Checks <c>EmbeddedButtonStyle</c>.</summary>
public sealed class EmbeddedButtonStylePropertyTests
{
    /// <summary>A button style that cannot be read, or is not in its dictionary, is missing rather than a failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmbeddedButtonStyle_ReportsAMissingStyle()
    {
        const string Name = "Button";
        await Assert.That(EmbeddedButtonStyle.Load(Name, static _ => throw new IOException("gone"))).IsNull();
        await Assert.That(EmbeddedButtonStyle.Load(Name, static _ => throw new XamlParseException("broken"))).IsNull();
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var other = new ResourceDictionary { { typeof(Border), new Style() }, { "text", new Style() } };
            return EmbeddedButtonStyle.Find(other, Name) is null;
        }
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ParseException</c>.</summary>
public sealed class ParseExceptionPropertyTests
{
    /// <summary>Verifies the event data keeps its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventData_KeepsItsValues()
    {
        var source = new System.Windows.Controls.Border();
        var routed = AutoSuggestBox.TextChangedEvent;
        var color = new ColorRoutedEventArgs(PickerControlBase.ColorChangedEvent, Colors.Red);
        var query = new AutoSuggestBoxQuerySubmittedEventArgs(routed, source) { QueryText = "q" };
        var chosen = new AutoSuggestBoxSuggestionChosenEventArgs(routed, source) { SelectedItem = source };
        const AutoSuggestionBoxTextChangeReason Reason = AutoSuggestionBoxTextChangeReason.UserInput;
        var text = new AutoSuggestBoxTextChangedEventArgs(routed, source) { Text = "t", Reason = Reason };
        var link = new Uri("https://host/page");
        var error = new InvalidOperationException("boom");
        var external = new BBCodeExternalLinkRequestedEventArgs(link);
        var failed = new BBCodeNavigationFailedEventArgs(link, error);
        var parse = new Controls.BBCode.ParseException("bad", error);
        await Assert.That(color.Color).IsEqualTo(Colors.Red);
        await Assert.That(query.QueryText).IsEqualTo("q");
        await Assert.That(ReferenceEquals(query.Source, source)).IsTrue();
        await Assert.That(ReferenceEquals(chosen.SelectedItem, source)).IsTrue();
        await Assert.That(text.Text).IsEqualTo("t");
        await Assert.That(text.RoutedEvent).IsEqualTo(routed);
        await Assert.That(external.Uri).IsEqualTo(link);
        await Assert.That(failed.Uri).IsEqualTo(link);
        await Assert.That(ReferenceEquals(failed.Exception, error)).IsTrue();
        await Assert.That(parse.Message).IsEqualTo("bad");
        await Assert.That(ReferenceEquals(parse.InnerException, error)).IsTrue();
        await Assert.That(new Controls.BBCode.ParseException("bad").Message).IsEqualTo("bad");
        await Assert.That(new Controls.BBCode.ParseException().InnerException).IsNull();
    }
}

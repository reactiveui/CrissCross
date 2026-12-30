// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialogServiceExtensions</c>.</summary>
public sealed class ContentDialogServiceExtensionsPropertyTests
{
    /// <summary>The dialogs shown, as each builds a control.</summary>
    private const int Iterations = 10;

    /// <summary>Verifies the alert and the simple dialog carry the texts given, and end with no result when closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dialogs_CarryTheirTexts()
    {
        List<Task<ContentDialogResult>> showing = [];
        var carried = true;
        var text = Gen.String.AlphaNumeric;
        Gen.Select(text, text, text, text, text, Drawn.Of).Sample(
            (title, message, close, primary, secondary) =>
            {
                var presenter = new ContentPresenter();
                var service = new ContentDialogService();
                service.SetContentPresenter(presenter);
                showing.Add(service.ShowAlertAsync(title, message, close));
                var alert = (ContentDialog)presenter.Content;
                carried &= Equals(alert.Title, title) && Equals(alert.Content, message) && alert.CloseButtonText == close;
                alert.Hide(ContentDialogResult.None);

                var other = new ContentPresenter();
                service.SetContentPresenter(other);
                SimpleContentDialogCreateOptions options = new(title, message, close) { PrimaryButtonText = primary, SecondaryButtonText = secondary };
                showing.Add(service.ShowSimpleDialogAsync(options));
                var simple = (ContentDialog)other.Content;
                carried &= Equals(simple.Title, title) && Equals(simple.Content, message) && simple.CloseButtonText == close
                    && simple.PrimaryButtonText == primary && simple.SecondaryButtonText == secondary;
                simple.Hide(ContentDialogResult.None);
            },
            iter: Iterations,
            threads: 1);
        var results = await Task.WhenAll(showing);
        await Assert.That(carried && Array.TrueForAll(results, static result => result == ContentDialogResult.None)).IsTrue();
    }
}

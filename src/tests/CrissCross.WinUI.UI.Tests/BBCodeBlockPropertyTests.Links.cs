// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Markup;
using NativeContent = Microsoft.UI.Xaml.Controls.ContentPresenter;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the links, the decorations and the templating of <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>The handlers are asked about a web link exactly when external links are opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExternalLinkRequested_IsRaisedForAWebLinkThatMayBeOpened() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BBCodeBlock(),
            Gen.Select(Gen.OneOf("https://a.example", "http://b.example/x", "mailto:a@b.example", "file:///c:/x", "cmd:go"), Gen.Bool, Drawn.Of),
            static (block, input) =>
            {
                var (address, open) = input;
                List<Uri> asked = [];
                EventHandler<BBCodeExternalLinkRequestedEventArgs> handler = (_, args) =>
                {
                    args.Handled = true;
                    asked.Add(args.Uri);
                };
                Uri uri = new(address);
                block.OpenExternalLinks = open;
                block.ExternalLinkRequested += handler;
                block.Follow(uri);
                block.ExternalLinkRequested -= handler;
                var expected = open && uri.Scheme is "https" or "http" or "mailto";
                return asked.Count == (expected ? 1 : 0) && (!expected || asked[0] == uri);
            })).IsTrue();

    /// <summary>A link that is refused, or that fails to open, is reported with its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFailed_IsRaisedForALinkThatIsNotOpened() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BBCodeBlock(),
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of),
            static (block, input) =>
            {
                var (accepted, fails) = input;
                List<Uri> reported = [];
                EventHandler<BBCodeNavigationFailedEventArgs> handler = (_, args) => reported.Add(args.Uri);
                Uri uri = new("https://a.example");
                block.NavigationFailed += handler;
                var opening = block.OpenAsync(uri, _ => fails ? Task.FromException<bool>(new InvalidOperationException()) : Task.FromResult(accepted));
                block.NavigationFailed -= handler;
                return opening.IsCompletedSuccessfully && reported.Count == (accepted && !fails ? 0 : 1);
            })).IsTrue();

    /// <summary>The template part shows the text block, and the decorations are those of the property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndTextDecorationsProperty_ShowTheDecoratedText() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Bool,
            static (panel, underline) =>
            {
                var block = new BBCodeBlock
                {
                    Template = (NativeTemplate)XamlReader.Load(
                        "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
                        + "<ContentPresenter x:Name=\"PART_TextHost\" /></ControlTemplate>"),
                };
                _ = ShownSamples.Place(panel, block);
                var decorations = underline ? Windows.UI.Text.TextDecorations.Underline : Windows.UI.Text.TextDecorations.None;
                block.TextDecorations = decorations;
                return ShownSamples.Descendant<NativeContent>(block)!.Content is not null
                    && Equals(block.GetValue(BBCodeBlock.TextDecorationsProperty), decorations);
            })).IsTrue();
}

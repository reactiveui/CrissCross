// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Windows.UI.Text;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the access key that a shown <see cref="AccessText"/> gives to the control around it.</summary>
public sealed class AccessTextTests
{
    /// <summary>The control around the text gets the key and underlines it while keys are shown.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AccessKey_BelongsToTheControlAroundTheText()
    {
        var seen = string.Empty;
        var text = new AccessText { Text = "Save _as" };
        var button = new Button { Content = text };
        var keyed = new AccessText { Text = "_Own" };
        var other = new Button { Content = keyed, AccessKey = "Z" };
        var loose = new AccessText { Text = "_Loose" };
        var panel = new StackPanel();
        panel.Children.Add(button);
        panel.Children.Add(other);
        panel.Children.Add(loose);
        await TestWindow.Show(panel, async () =>
        {
            _ = await TestWindow.WaitUntil(() => button.AccessKey.Length > 0);
            var given = $"{button.AccessKey} {other.AccessKey} {text.AccessKeyText} {text.Inlines.Count} {loose.AccessKeyText}";
            AccessKeyManager.EnterDisplayMode(panel.XamlRoot);
            var underlined = await TestWindow.WaitUntil(() => IsUnderlined(text));
            AccessKeyManager.ExitDisplayMode();
            var cleared = await TestWindow.WaitUntil(() => !IsUnderlined(text));

            text.Text = "_Open now";
            var changed = $"{button.AccessKey} {text.Inlines.Count}";
            text.Text = "Plain";
            var plain = $"{button.AccessKey.Length} {text.Text}";
            text.Text = "E_xit";
            button.Content = null;
            var removed = await TestWindow.WaitUntil(() => button.AccessKey.Length == 0);
            other.Content = text;
            panel.UpdateLayout();
            var kept = other.AccessKey;
            other.Content = null;
            button.Content = text;
            var taken = await TestWindow.WaitUntil(() => button.AccessKey == "X");
            seen = $"{given}|{underlined} {cleared}|{changed}|{plain}|{removed}|{kept} {other.AccessKey} {taken}";
        });

        await Assert.That(seen).IsEqualTo("A Z A 3 L|True True|O 2|0 Plain|True|Z Z True");
    }

    /// <summary>Gets whether a run of the text is underlined.</summary>
    /// <param name="text">The text.</param>
    /// <returns>Whether a run is underlined.</returns>
    private static bool IsUnderlined(AccessText text)
    {
        foreach (var inline in text.Inlines)
        {
            if (inline is Run { TextDecorations: TextDecorations.Underline })
            {
                return true;
            }
        }

        return false;
    }
}

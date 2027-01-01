// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides hyperlink context menu input.</summary>
public partial class RichTextBox
{
    /// <summary>The address entry width.</summary>
    private const double HyperlinkAddressWidth = 260;

    /// <summary>Gets the hyperlink containing the selection start.</summary>
    private TextSegment? SelectedHyperlink => FindHyperlink(Document.Segments, Math.Min(SelectionStart, SelectionEnd));

    /// <summary>Creates an editable hyperlink address submenu.</summary>
    /// <returns>The hyperlink editing menu.</returns>
    private MenuItem CreateHyperlinkEditMenu()
    {
        global::Avalonia.Controls.TextBox? nextHyperlinkAddress = new() { Width = HyperlinkAddressWidth, PlaceholderText = "Hyperlink address" };
        _state = _state with { HyperlinkAddress = nextHyperlinkAddress, HyperlinkStatus = new() };
        return new()
        {
            Header = "Edit Hyperlink",
            ItemsSource = new object[]
            {
                new MenuItem { Header = _state.HyperlinkAddress, StaysOpenOnClick = true },
                new MenuItem
                {
                    Header = "Apply",
                    StaysOpenOnClick = true,
                    Command = new RichTextCommand(_ => ApplyHyperlinkAddress(), _ => !IsReadOnlyInternal && IsFormattingEnabled && SelectedHyperlink is not null),
                },
                new MenuItem { Header = _state.HyperlinkStatus, StaysOpenOnClick = true, IsEnabled = false },
            },
        };
    }

    /// <summary>Validates a new address without closing the menu on an error.</summary>
    private void ApplyHyperlinkAddress()
    {
        // This runs from the menu item beside the address box, so the menu and its controls exist.
        if (!Uri.TryCreate(_state.HyperlinkAddress!.Text, UriKind.Absolute, out var address) || !IsSupportedHyperlink(address))
        {
            _state.HyperlinkStatus!.Text = "Enter an absolute HTTP, HTTPS, or mail address.";
            return;
        }

        if (!TryEdit(() => EditHyperlink(address)))
        {
            _state.HyperlinkStatus!.Text = "The document is too large for this change.";
            return;
        }

        _state.HyperlinkStatus!.Text = string.Empty;
        _state.ContextMenu!.Close();
    }

    /// <summary>Opens the hyperlink at the current selection.</summary>
    private void OpenSelectedHyperlink()
    {
        // The command runs only while there is a hyperlink, and a hyperlink always has an address.
        var hyperlink = SelectedHyperlink!;
        OnDocumentHyperlinkActivated(this, new(hyperlink.HyperlinkNavigationUri!, hyperlink.HyperlinkTarget));
    }

    /// <summary>Refreshes the address displayed by the context menu.</summary>
    private void UpdateHyperlinkMenu()
    {
        _state.HyperlinkAddress!.SetCurrentValue(global::Avalonia.Controls.TextBox.TextProperty, SelectedHyperlink?.HyperlinkNavigationUri);
        _state.HyperlinkStatus!.SetCurrentValue(global::Avalonia.Controls.TextBlock.TextProperty, string.Empty);
    }
}

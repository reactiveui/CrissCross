// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Documents;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Finds the pictures a presenter draws.</summary>
internal static class ShownPictures
{
    /// <summary>Draws a presenter's document again and finds the first picture it loaded.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <returns>The picture, or <see langword="null"/> when none was loaded.</returns>
    internal static global::Avalonia.Controls.Image? Draw(FormattedTextPresenter presenter)
    {
        presenter.UpdateInlines();
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is InlineUIContainer { Child: global::Avalonia.Controls.Image image })
            {
                return image;
            }
        }

        return null;
    }

    /// <summary>Draws a picture from an address, whatever the HTML reader would make of it.</summary>
    /// <param name="source">The address of the picture.</param>
    /// <returns>The picture, or <see langword="null"/> when none was loaded.</returns>
    /// <exception cref="InvalidOperationException">The document has no picture to give the address to.</exception>
    internal static global::Avalonia.Controls.Image? From(string source)
    {
        var document = new FlowDocument();
        document.SetText("<img src=\"a.png\" />");
        foreach (var segment in document.Segments)
        {
            if (!segment.IsImage)
            {
                continue;
            }

            segment.ImageSource = source;
            return Draw(new() { Document = document });
        }

        throw new InvalidOperationException("The document has no picture.");
    }
}

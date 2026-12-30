// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Converters;
using Dock = CrissCross.Reactive.WinUI.UI.Controls.Dock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Converters;
using Dock = CrissCross.WinUI.UI.Controls.Dock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>IconSourceElementConverter</c> does.</summary>
public sealed partial class IconSourceElementConverterPropertyTests
{
    /// <summary>An icon source element gives a new icon, and any other value is left as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconSource_GivesAnIcon() =>
        await Assert.That(await UiProperty.Sample(
            static () => new IconSourceElementConverter(),
            UiValues.Text,
            static (converter, text) =>
            {
                var element = new IconSourceElement { IconSource = new Microsoft.UI.Xaml.Controls.FontIconSource { Glyph = text } };
                return converter.Convert(element, typeof(object), null!, string.Empty) is Microsoft.UI.Xaml.Controls.FontIcon icon
                    && icon.Glyph == text
                    && ReferenceEquals(converter.Convert(text, typeof(object), null!, string.Empty), text)
                    && IconSourceElementConverter.ConvertToIconElement(element, element) is Microsoft.UI.Xaml.Controls.FontIcon;
            })).IsTrue();
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
using Size = Avalonia.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>IconSourceElement</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class IconSourceElementPropertyTests
{
    /// <summary>Checks an icon source element creates the icon of its source, and icons are accepted as they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconSources_CreateTheirIcons()
    {
        var source = new TextIconSource { Foreground = Brushes.Red };
        var element = new IconSourceElement();
        await Assert.That(element.CreateIconElement()).IsNull();

        element.IconSource = source;

        await Assert.That(element.IconSource).IsSameReferenceAs(source);
        await Assert.That(element.CreateIconElement()!.Foreground).IsEqualTo(Brushes.Red);
        await Assert.That(IconElement.Coerce(element, element)).IsTypeOf<IconElement>();
        await Assert.That(IconElement.Coerce(element, null)).IsNull();
        var icon = new IconElement();
        await Assert.That(IconElement.Coerce(element, icon)).IsSameReferenceAs(icon);
        await Assert.That(() => IconElement.Coerce(element, "text")).Throws<ArgumentException>();
    }

    /// <summary>An icon source that creates a plain icon.</summary>
    private sealed class TextIconSource : IconSource
    {
        /// <inheritdoc/>
        public override IconElement CreateIconElement() => new() { Foreground = Foreground };
    }
}

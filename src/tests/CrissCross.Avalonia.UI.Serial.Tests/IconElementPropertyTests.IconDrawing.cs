// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Reactive.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Reactive.Avalonia.UI.Controls.IconElement;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Avalonia.UI.Controls.IconElement;
#endif
using static CrissCross.Avalonia.UI.Tests.IconDrawingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Control = Avalonia.Controls.Control;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>IconElement</c>.</summary>
public sealed partial class IconElementPropertyTests
{
    /// <summary>Checks only icons, sources of icons and nothing are accepted as an icon.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Coerce_AcceptsOnlyIcons()
    {
        Gen.Int[0, 3].Sample(
            static kind =>
            {
                var owner = new Border();
                var icon = new FontIcon();
                var source = new SourceElement { IconSource = new Source(icon) };
                object? value = kind switch
                {
                    0 => null,
                    1 => icon,
                    WithFill => source,
                    _ => "not an icon",
                };
                if (kind > WithFill)
                {
                    return IsRefused(owner, value);
                }

                var expected = kind == 0 ? null : (object)icon;
                return ReferenceEquals(IconElement.Coerce(owner, value), expected)
                    && ReferenceEquals(source.CreateIconElement(), icon)
                    && ReferenceEquals(new Source(icon).CreateIconElement(), icon)
                    && new SourceElement().CreateIconElement() is null
                    && !new IconElement().Focusable
                    && !new ExposedElement().Focusable;
            },
            iter: IconDrawingPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new Source(new FontIcon()).Foreground).IsEqualTo(Brushes.Black);
    }
}

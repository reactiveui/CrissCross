// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the typography metadata.</summary>
public sealed class TypographyTextTests
{
    /// <summary>The defaults are body text in the primary color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Metadata_HasTheDefaults()
    {
        await Assert.That(TypographyText.FontTypographyMetadata().DefaultValue).IsEqualTo(FontTypography.Body);
        await Assert.That(TypographyText.AppearanceMetadata().DefaultValue).IsEqualTo(TextColor.Primary);
    }
}

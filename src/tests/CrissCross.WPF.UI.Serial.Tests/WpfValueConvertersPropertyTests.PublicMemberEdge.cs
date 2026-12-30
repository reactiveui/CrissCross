// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Storage;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Storage;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>WpfValueConverters</c>.</summary>
public sealed class WpfValueConvertersPropertyTests
{
    /// <summary>The options that read saved window values.</summary>
    private static readonly JsonSerializerOptions OptionsForPublicMemberEdge = new();

    /// <summary>Initializes static members of the <see cref="WpfValueConvertersPropertyTests"/> class.</summary>
    static WpfValueConvertersPropertyTests()
    {
        List<JsonConverter> converters = [];
        WpfValueConverters.AddTo(converters);
        foreach (var converter in converters)
        {
            OptionsForPublicMemberEdge.Converters.Add(converter);
        }
    }

    /// <summary>Settings saved without a weight, stretch or style read as normal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedFontValues_ThatAreMissingReadAsNormal()
    {
        await Assert.That(JsonSerializer.Deserialize<FontWeight>("{\"FontWeight\":0}", OptionsForPublicMemberEdge)).IsEqualTo(FontWeights.Normal);
        await Assert.That(JsonSerializer.Deserialize<FontStretch>("{\"FontStretch\":0}", OptionsForPublicMemberEdge)).IsEqualTo(FontStretches.Normal);
        await Assert.That(JsonSerializer.Deserialize<FontStyle>("{}", OptionsForPublicMemberEdge)).IsEqualTo(FontStyles.Normal);
    }
}

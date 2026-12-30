// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;

#if REACTIVE_SHIM
using JsonFileStore = CrissCross.Reactive.WinUI.UI.Storage.JsonFileStore;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using JsonFileStore = CrissCross.WinUI.UI.Storage.JsonFileStore;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>JsonFileStore</c> reads enum values.</summary>
public sealed partial class JsonFileStoreTests
{
    /// <summary>An enum whose largest value does not fit a signed number.</summary>
    private enum Wide : ulong
    {
        /// <summary>No value.</summary>
        None = 0UL,

        /// <summary>The largest value.</summary>
        Largest = ulong.MaxValue,
    }

    /// <summary>A saved number above the signed range reads back as its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Deserialize_OfALargeEnumNumber_GivesTheValue()
    {
        using var document = JsonDocument.Parse("18446744073709551615");

        var value = JsonFileStore.Deserialize(document.RootElement, typeof(Wide), null);

        await Assert.That(value).IsEqualTo(Wide.Largest);
    }

    /// <summary>An enum saved as text has no type information, so it reads back as plain text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Deserialize_OfAnEnumSavedAsText_GivesTheText()
    {
        using var document = JsonDocument.Parse("\"Largest\"");

        var value = JsonFileStore.Deserialize(document.RootElement, typeof(Wide), null);

        await Assert.That(value?.ToString()).IsEqualTo("Largest");
    }
}

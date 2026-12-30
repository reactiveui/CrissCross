// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Text.Json;
using CrissCross.SettingsStorage;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="IPAddressJsonConverter"/>.</summary>
public sealed class IPAddressJsonConverterPropertyTests
{
    /// <summary>The options that use the converter.</summary>
    private static readonly JsonSerializerOptions Options = new() { Converters = { new IPAddressJsonConverter() } };

    /// <summary>Checks any IPv4 or IPv6 address comes back from its JSON form.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Addresses_RoundTrip() =>
        await Assert.That(static () => Gen.OneOf(Gen.Byte.Array[4], Gen.Byte.Array[16]).Sample(static bytes =>
        {
            IPAddress address = new(bytes);
            var json = JsonSerializer.Serialize(address, Options);
            return address.Equals(JsonSerializer.Deserialize<IPAddress>(json, Options));
        })).ThrowsNothing();
}

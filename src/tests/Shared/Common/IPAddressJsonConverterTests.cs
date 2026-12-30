// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using CrissCross.SettingsStorage;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="IPAddressJsonConverter"/>.</summary>
public sealed class IPAddressJsonConverterTests
{
    /// <summary>Checks only the text of an address is read as one.</summary>
    /// <param name="json">The JSON value.</param>
    /// <param name="expected">The address text, or null.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\"127.0.0.1\"", "127.0.0.1")]
    [Arguments("\"::1\"", "::1")]
    [Arguments("\"nonsense\"", null)]
    [Arguments("\"\"", null)]
    [Arguments("5", null)]
    public async Task Read_AcceptsOnlyAddressText(string json, string? expected) =>
        await Assert.That(Read(json)?.ToString()).IsEqualTo(expected);

    /// <summary>Checks an address is written as a string.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_GivesAString()
    {
        await using MemoryStream stream = new();
        await using (Utf8JsonWriter writer = new(stream))
        {
            new IPAddressJsonConverter().Write(writer, IPAddress.Loopback, JsonSerializerOptions.Default);
        }

        await Assert.That(Encoding.UTF8.GetString(stream.ToArray())).IsEqualTo("\"127.0.0.1\"");
    }

    /// <summary>Reads a JSON value with the converter.</summary>
    /// <param name="json">The JSON value.</param>
    /// <returns>The address, or null.</returns>
    private static IPAddress? Read(string json)
    {
        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json));
        _ = reader.Read();
        return new IPAddressJsonConverter().Read(ref reader, typeof(IPAddress), JsonSerializerOptions.Default);
    }
}

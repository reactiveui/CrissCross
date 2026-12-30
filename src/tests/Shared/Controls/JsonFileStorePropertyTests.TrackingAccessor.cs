// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>JsonFileStore</c>.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The name the saved value is stored under.</summary>
    private const string KeyForTrackingAccessor = "place";

    /// <summary>Verifies a value of the application's own type is written and read with its type information.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypeInformation_WritesAndReadsTheValue()
    {
        Gen.Select(Gen.Int, Gen.String, Drawn.Of).Sample(
            static (number, name) =>
            {
                var folder = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
                try
                {
                    var place = new Place(number, name);
                    var writer = new JsonFileStore(folder);
                    writer.AllowType(StorePlaceContext.Default.Place);
                    writer.SetData("one", new Dictionary<string, object?> { [KeyForTrackingAccessor] = place });
                    var reader = new JsonFileStore(folder);
                    reader.AllowType(StorePlaceContext.Default.Place);
                    var stranger = new JsonFileStore(folder);

                    // The camel case names show the type information wrote the value.
                    return File.ReadAllText(Path.Combine(folder, "one.json")).Contains("\"number\"", StringComparison.Ordinal)
                        && Equals(reader.GetData("one")[KeyForTrackingAccessor], place)
                        && stranger.GetData("one")[KeyForTrackingAccessor] is not Place;
                }
                finally
                {
                    Directory.Delete(folder, true);
                }
            },
            iter: 25);
        await Task.CompletedTask;
    }

    /// <summary>The type information of <see cref="Place"/>.</summary>
    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(Place))]
    internal sealed partial class StorePlaceContext : JsonSerializerContext;

    /// <summary>A type of the application's own.</summary>
    /// <param name="Number">A number.</param>
    /// <param name="Name">A name.</param>
    [DebuggerDisplay("Place: {Name}")]
    internal sealed record Place(int Number, string Name);
}

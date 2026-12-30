// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>WpfValueConverters</c>.</summary>
public sealed class WpfValueConvertersTests
{
    /// <summary>The empty size, which its constructor refuses, is read back as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_ReadsAndWritesTheEmptyValues()
    {
        var options = Options();

        await Assert.That(JsonSerializer.Deserialize<Size>(JsonSerializer.Serialize(Size.Empty, options), options)).IsEqualTo(Size.Empty);
        await Assert.That(JsonSerializer.Deserialize<Rect>(JsonSerializer.Serialize(Rect.Empty, options), options)).IsEqualTo(Rect.Empty);
    }

    /// <summary>Makes options that hold the converters.</summary>
    /// <returns>The options.</returns>
    internal static JsonSerializerOptions Options()
    {
        var options = Copy(JsonSerializerOptions.Default);
        WpfValueConverters.AddTo(options.Converters);
        return options;
    }

    /// <summary>Copies options so converters can be added to them.</summary>
    /// <param name="source">The options to copy.</param>
    /// <returns>The copy.</returns>
    private static JsonSerializerOptions Copy(JsonSerializerOptions source) => new(source);
}

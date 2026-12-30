// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>GifExtension</c>.</summary>
public sealed class GifExtensionPropertyTests
{
    /// <summary>Every extension label is read or refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_ReadsOrRefusesEveryLabel()
    {
        const int Length = 32;
        var handled = 0;
        for (var label = 0; label <= byte.MaxValue; label++)
        {
            var content = new byte[Length];
            content[0] = (byte)label;
            await using var stream = new MemoryStream(content);
            try
            {
                _ = await GifExtension.ReadAsync(stream, []);
            }
            catch (Exception exception) when (exception is IGifDecoderException)
            {
                // The label or what follows it is not a valid extension.
            }

            handled++;
        }

        await Assert.That(handled).IsEqualTo(byte.MaxValue + 1);
    }

    /// <summary>A plain text extension is read, and a kind the standard does not name is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_ReadsPlainTextAndRefusesAnUnknownKind()
    {
        const byte PlainTextLabel = 0x01;
        const byte HeaderLength = 12;
        const byte UnknownLabel = 0x42;
        byte[] plain = [PlainTextLabel, HeaderLength, 0, 0, 0, 0, 1, 0, 1, 0, 1, 1, 0, 1, 0];
        await using var text = new MemoryStream(plain);
        await using var unknown = new MemoryStream([UnknownLabel, 0]);

        await Assert.That(await GifExtension.ReadAsync(text, [])).IsNotNull();
        await Assert.That(async () => await GifExtension.ReadAsync(unknown, [])).Throws<UnknownExtensionTypeException>();
    }
}

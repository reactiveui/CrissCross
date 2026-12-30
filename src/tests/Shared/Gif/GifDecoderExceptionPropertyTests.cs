// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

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

/// <summary>Properties of the decoding errors.</summary>
public sealed class GifDecoderExceptionPropertyTests
{
    /// <summary>The longest generated message.</summary>
    private const int LongestMessage = 20;

    /// <summary>Verifies every error keeps its message and cause.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheMessageAndCause()
    {
        Gen.String[Gen.Char.AlphaNumeric, 0, LongestMessage].Sample(static message =>
        {
            var inner = new InvalidOperationException(message);
            Exception[] plain =
            [
                new GifDecoderException(), new InvalidBlockSizeException(), new InvalidSignatureException(), new UnknownBlockTypeException(),
                new UnknownExtensionTypeException(), new UnsupportedGifVersionException()
            ];
            Exception[] messages =
            [
                new GifDecoderException(message), new InvalidBlockSizeException(message), new InvalidSignatureException(message),
                new UnknownBlockTypeException(message), new UnknownExtensionTypeException(message), new UnsupportedGifVersionException(message)
            ];
            Exception[] wrapped =
            [
                new GifDecoderException(message, inner), new InvalidBlockSizeException(message, inner), new InvalidSignatureException(message, inner),
                new UnknownBlockTypeException(message, inner), new UnknownExtensionTypeException(message, inner),
                new UnsupportedGifVersionException(message, inner)
            ];
            for (var i = 0; i < plain.Length; i++)
            {
                if (plain[i] is not IGifDecoderException || plain[i].InnerException is not null || messages[i].Message != message || wrapped[i].Message != message
                    || !ReferenceEquals(wrapped[i].InnerException, inner))
                {
                    return false;
                }
            }

            return true;
        });
        await Task.CompletedTask;
    }
}

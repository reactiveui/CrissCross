// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ToLowerConverter = CrissCross.Reactive.WinUI.UI.Converters.ToLowerConverter;
using ToUpperConverter = CrissCross.Reactive.WinUI.UI.Converters.ToUpperConverter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ToLowerConverter = CrissCross.WinUI.UI.Converters.ToLowerConverter;
using ToUpperConverter = CrissCross.WinUI.UI.Converters.ToUpperConverter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the case converters with a value that has no text.</summary>
public sealed partial class ToLowerConverterPropertyTests
{
    /// <summary>A value whose text is null converts to null.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_OfAValueWithoutText_GivesNull()
    {
        var value = new TextlessValue();

        await Assert.That(new ToLowerConverter().Convert(value, typeof(string), null, string.Empty)).IsNull();
        await Assert.That(new ToUpperConverter().Convert(value, typeof(string), null, string.Empty)).IsNull();
    }

    /// <summary>A value that has no text.</summary>
    private sealed class TextlessValue
    {
        /// <summary>Gets the text, which a new value does not have.</summary>
        private string? Text { get; init; }

        /// <inheritdoc/>
        public override string? ToString() => Text;
    }
}

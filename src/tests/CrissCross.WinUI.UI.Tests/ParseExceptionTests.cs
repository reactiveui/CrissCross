// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ParseException</c>.</summary>
public sealed class ParseExceptionTests
{
    /// <summary>The exception keeps its message and its cause.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Exceptions_KeepTheMessageAndTheCause()
    {
        const string message = "message";
        var cause = new InvalidOperationException();
        var caused = new ParseException(message, cause);

        await Assert.That(new ParseException(message).Message).IsEqualTo(message);
        await Assert.That(caused.Message == message && ReferenceEquals(caused.InnerException, cause)).IsTrue();
        await Assert.That(new ParseException().InnerException).IsNull();
    }
}

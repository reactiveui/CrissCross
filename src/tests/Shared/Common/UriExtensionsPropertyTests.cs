// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>UriExtensions</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class UriExtensionsPropertyTests
#else
public sealed class UriExtensionsPropertyTests
#endif
{
    /// <summary>The longest generated path segment.</summary>
    private const int LongestSegment = 5;

    /// <summary>Verifies appending segments joins them with one slash each, and trimming takes the last one off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Append_ThenTrimLastSegment_ReturnsToTheStart()
    {
        var segment = Gen.String[Gen.Char['a', 'z'], 1, LongestSegment];
        Gen.Select(segment, segment, Drawn.Of).Sample(static (first, second) =>
        {
            var root = new Uri("https://host/base");
            var appended = root.Append($"/{first}", second);
            return appended.AbsoluteUri == $"https://host/base/{first}/{second}"
                && root.Append(new Uri($"/{first}", UriKind.Relative)).AbsoluteUri == $"https://host/base/{first}"
                && appended.TrimLastSegment().AbsoluteUri == $"https://host/base/{first}/";
        });
        await Task.CompletedTask;
    }

    /// <summary>A missing address ends with nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndsWith_WithoutAnAddress_IsFalse()
    {
        Uri address = null!;

        await Assert.That(address.EndsWith("x")).IsFalse();
    }
}

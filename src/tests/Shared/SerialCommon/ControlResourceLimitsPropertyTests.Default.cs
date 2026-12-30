// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Tests for <c>ControlResourceLimits</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ControlResourceLimitsPropertyTests
#else
public sealed partial class ControlResourceLimitsPropertyTests
#endif
{
    /// <summary>Verifies the default limits can be replaced but not removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Default_IsReplacedButNeverNull()
    {
        const long Raised = 80_000_000;
        var before = ControlResourceLimits.Default;
        var replacement = new ControlResourceLimits { MaximumImagePixels = Raised };
        try
        {
            ControlResourceLimits.Default = replacement;
            await Assert.That(ControlResourceLimits.Default).IsSameReferenceAs(replacement);
            await Assert.That(static () => ControlResourceLimits.Default = null!).Throws<ArgumentNullException>();
        }
        finally
        {
            ControlResourceLimits.Default = before;
        }
    }
}

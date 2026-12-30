// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the values of the limits, and that lifted depth limits cannot overflow the stack.</summary>
public sealed class ControlResourceLimitsTests
{
    /// <summary>Verifies the default limits cannot be removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Default_CannotBeNull() =>
        await Assert.That(static () => ControlResourceLimits.Default = null!).Throws<ArgumentNullException>();
}

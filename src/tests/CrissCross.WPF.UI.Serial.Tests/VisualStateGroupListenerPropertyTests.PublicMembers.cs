// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>VisualStateGroupListener</c>.</summary>
public sealed partial class VisualStateGroupListenerPropertyTests
{
    /// <summary>The read-only key writes the state name the listener reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentStateNamePropertyKey_WritesTheReportedName()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    VisualStateGroupListener listener = new();
                    listener.SetValue(VisualStateGroupListener.CurrentStateNamePropertyKey, name);
                    return listener.CurrentStateName == name;
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}

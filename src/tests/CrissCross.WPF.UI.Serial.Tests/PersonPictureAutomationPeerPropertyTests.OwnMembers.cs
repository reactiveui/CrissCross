// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Kind and class name of the person picture peer.</summary>
public sealed partial class PersonPictureAutomationPeerPropertyTests
{
    /// <summary>The peer says it is text and names the control it speaks for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoreAnswers_DescribeAPersonPicture()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    using PersonPicture picture = new() { DisplayName = name };
                    PersonPictureAutomationPeer peer = new(picture);
                    return KindOf(peer) == AutomationControlType.Text && ClassNameOf(peer) == nameof(PersonPicture);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>Reads the protected control kind.</summary>
    /// <param name="peer">The peer.</param>
    /// <returns>The kind.</returns>
    [System.Runtime.CompilerServices.UnsafeAccessor(System.Runtime.CompilerServices.UnsafeAccessorKind.Method, Name = "GetAutomationControlTypeCore")]
    private static extern AutomationControlType KindOf(PersonPictureAutomationPeer peer);

    /// <summary>Reads the protected class name.</summary>
    /// <param name="peer">The peer.</param>
    /// <returns>The name.</returns>
    [System.Runtime.CompilerServices.UnsafeAccessor(System.Runtime.CompilerServices.UnsafeAccessorKind.Method, Name = "GetClassNameCore")]
    private static extern string ClassNameOf(PersonPictureAutomationPeer peer);
}

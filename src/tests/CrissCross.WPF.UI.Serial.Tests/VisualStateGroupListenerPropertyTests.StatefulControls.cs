// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>VisualStateGroupListener</c>.</summary>
public sealed partial class VisualStateGroupListenerPropertyTests
{
    /// <summary>The largest number of requests made in one sample.</summary>
    internal const int MostRequests = 12;

    /// <summary>Verifies a listener follows the state its group is in until it is detached.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VisualStateGroupListener_FollowsTheState()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, 1].Array[0, MostRequests].Sample(
                static moves =>
                {
                    var element = new System.Windows.Controls.Grid();
                    var group = new VisualStateGroup { Name = "group" };
                    _ = group.States.Add(new VisualState { Name = "state0" });
                    _ = group.States.Add(new VisualState { Name = "state1" });
                    _ = VisualStateManager.GetVisualStateGroups(element).Add(group);
                    var listener = new VisualStateGroupListener();
                    VisualStateGroupListener.SetListener(group, listener);
                    if (!ReferenceEquals(VisualStateGroupListener.GetListener(group), listener)
                        || !ReferenceEquals(listener.Group, group))
                    {
                        return false;
                    }

                    foreach (var move in moves)
                    {
                        _ = VisualStateManager.GoToElementState(element, $"state{move}", false);
                        if (listener.CurrentStateName != $"state{move}")
                        {
                            return false;
                        }
                    }

                    VisualStateGroupListener.SetListener(group, new());
                    return listener.Group is null;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}

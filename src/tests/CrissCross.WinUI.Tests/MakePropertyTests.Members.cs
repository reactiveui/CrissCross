// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="Make"/>.</summary>
public sealed partial class MakePropertyTests
{
    /// <summary>Determines whether an action is rejected.</summary>
    /// <param name="action">The action.</param>
    /// <param name="alreadyRunning">Whether the rejection is for a running instance rather than a bad argument.</param>
    /// <returns>Whether the expected exception was thrown.</returns>
    private static bool Rejects(Action action, bool alreadyRunning = false)
    {
        try
        {
            action();
            return false;
        }
        catch (ArgumentException)
        {
            return !alreadyRunning;
        }
        catch (InvalidOperationException)
        {
            return alreadyRunning;
        }
    }
}

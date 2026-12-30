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
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class MakePropertyTests
{
    /// <summary>The first overload number that takes a window.</summary>
    private const int FirstWindowOverload = 2;

    /// <summary>Checks every overload rejects a blank application name.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task SingleInstance_BlankName_Throws() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.String[Gen.Char[" \t\r\n"], 0, 6], Gen.Bool, Drawn.Of),
            static input =>
                {
                    var (appName, perUser) = input;
                    var window = new Window();
                    try
                    {
                        return Rejects(() => Make.SingleInstance(appName))
                            && Rejects(() => Make.SingleInstance(appName, perUser))
                            && Rejects(() => Make.SingleInstance(appName, window))
                            && Rejects(() => Make.SingleInstance(appName, window, perUser));
                    }
                    finally
                    {
                        window.Close();
                    }
                },
            iterations: 10)).IsTrue();

    /// <summary>
    /// Checks any sequence of successful calls through any overload: the first call names the event, the first window
    /// supplied is attached, and releasing drops both.
    /// </summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SingleInstance_AnyOverloads_ClaimOnceAndAttachTheFirstWindow() =>
        Gen.Select(Gen.Int[0, 3], Gen.Bool, Drawn.Of).Array[1, 4]
            .SampleAsync(
                static calls => WinUiThread.Holds(async () =>
                {
                    Make.Shared.Dispose();
                    Window[] windows = [new(), new(), new(), new()];
                    var eventName = string.Empty;
                    Window? attached = null;
                    try
                    {
                        for (var i = 0; i < calls.Length; i++)
                        {
                            var (overload, perUser) = calls[i];
                            var appName = TestHosts.UniqueName();
                            var usesUser = perUser || overload is 0 or FirstWindowOverload;
                            Call(overload, appName, windows[i], perUser);
                            if (overload >= FirstWindowOverload)
                            {
                                attached ??= windows[i];
                            }

                            if (eventName.Length == 0)
                            {
                                eventName = Make.InstanceEventName(appName, usesUser, Environment.MachineName, Environment.UserDomainName, Environment.UserName);
                            }

                            if (!Exists(eventName))
                            {
                                return false;
                            }
                        }

                        // A later launch shows the attached window and no other.
                        if (attached is not null)
                        {
                            using (var laterLaunch = EventWaitHandle.OpenExisting(eventName))
                            {
                                _ = laterLaunch.Set();
                            }

                            await NativeWait.Until(() => attached.AppWindow.IsVisible);
                        }

                        var onlyAttachedShown = Array.TrueForAll(windows, window => window.AppWindow.IsVisible == ReferenceEquals(window, attached));
                        Make.Shared.Dispose();

                        // The thread pool lets go of the event on its own thread, shortly after the wait is unregistered.
                        await NativeWait.Until(() => !Exists(eventName));
                        return onlyAttachedShown;
                    }
                    finally
                    {
                        Make.Shared.Dispose();
                        foreach (var window in windows)
                        {
                            window.Close();
                        }
                    }
                }),
                iter: 20,
                threads: 1);

    /// <summary>Calls one public overload.</summary>
    /// <param name="overload">Which overload.</param>
    /// <param name="appName">The application name.</param>
    /// <param name="window">The window, for the overloads that take one.</param>
    /// <param name="perUser">The setting, for the overloads that take one.</param>
    private static void Call(int overload, string appName, Window window, bool perUser)
    {
        switch (overload)
        {
            case 0:
            {
                Make.SingleInstance(appName);
                break;
            }

            case 1:
            {
                Make.SingleInstance(appName, perUser);
                break;
            }

            case FirstWindowOverload:
            {
                Make.SingleInstance(appName, window);
                break;
            }

            default:
            {
                Make.SingleInstance(appName, window, perUser);
                break;
            }
        }
    }

    /// <summary>Determines whether a named event exists.</summary>
    /// <param name="eventName">The event name.</param>
    /// <returns>Whether the event exists.</returns>
    private static bool Exists(string eventName)
    {
        if (!EventWaitHandle.TryOpenExisting(eventName, out var handle))
        {
            return false;
        }

        handle.Dispose();
        return true;
    }
}

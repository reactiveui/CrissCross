// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the single instance guard.</summary>
public sealed class MakePropertyTests
{
    /// <summary>Kept small because every successful claim registers a wait that lasts for the test run.</summary>
    private const int ClaimIterations = 10;

    /// <summary>Generates the readable part of an application name.</summary>
    private static readonly Gen<string> Names = Gen.String[Gen.Char.AlphaNumeric, 0, 8];

    /// <summary>Verifies the event name always holds the application and machine, and the user only when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuildEventName_AnyParts_JoinsThePartsForTheScope()
    {
        var checkedInputs = 0;
        Gen.Select(Names, Names, Names, Names, Gen.Bool, Drawn.Of).Sample(
            (app, machine, domain, user, perUser) =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                string[] parts = perUser ? [app, machine, domain, user] : [app, machine];
                return Make.BuildEventName(app, perUser, machine, domain, user) == string.Join('-', parts);
            });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the first launch claims a name, may call again, and every later launch is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleInstance_AnyName_AdmitsOnlyTheFirstLaunch()
    {
        var checkedInputs = 0;
        Gen.Select(Names, Gen.Bool, Gen.Int[1, 3], Drawn.Of).Sample(
            (readable, perUser, laterLaunches) =>
            {
                checkedInputs++;
                var appName = $"{readable}-{Guid.NewGuid():N}";
                var firstLaunch = 0;
                Make.SingleInstance(ref firstLaunch, appName, perUser, null);
                Make.SingleInstance(ref firstLaunch, appName, perUser, null);
                for (var launch = 0; launch < laterLaunches; launch++)
                {
                    if (!IsRefused(appName, perUser))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: ClaimIterations,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the public overloads never refuse a process that calls them again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleInstance_AnyCallsInOneProcess_NeverRefuseThatProcess()
    {
        var checkedInputs = 0;
        Gen.Select(Names, Gen.OneOf<bool?>(null, false, true), Gen.Int[2, 4], Drawn.Of).Sample(
            (readable, perUser, calls) =>
            {
                checkedInputs++;
                var appName = $"{readable}-{Guid.NewGuid():N}";
                for (var call = 0; call < calls; call++)
                {
                    if (perUser is { } scope)
                    {
                        Make.SingleInstance(appName, scope);
                    }
                    else
                    {
                        Make.SingleInstance(appName);
                    }
                }

                return true;
            },
            iter: ClaimIterations,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Reports whether a new launch is turned away.</summary>
    /// <param name="appName">The application name.</param>
    /// <param name="uniquePerUser">Whether each user may run their own instance.</param>
    /// <returns>Whether the guard threw.</returns>
    private static bool IsRefused(string appName, bool uniquePerUser)
    {
        var launch = 0;
        try
        {
            Make.SingleInstance(ref launch, appName, uniquePerUser, null);
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Property tests for the public members of the MAUI navigation shell and the decisions behind them.</summary>
[TUnit.Core.Executors.TestExecutor<MauiShellLocatorTestExecutor>]
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The longest sequence of operations in one sample.</summary>
    private const int MaximumOperations = 20;

    /// <summary>The most disposal calls in one sample.</summary>
    private const int MaximumDisposals = 4;

    /// <summary>Generates a navigation parameter, or none.</summary>
    private static readonly Gen<object?> _parameter = Gen.OneOf(
        Gen.Const(static () => (object?)null),
        Gen.Int.Select(static number => (object?)number),
        Gen.String[Gen.Char.AlphaNumeric, 0, 12].Select(static text => (object?)text));

    /// <summary>Verifies any sequence of requests and disposals keeps everything the shell exposes in step with a simple list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_KeepHistoryInStepWithAList()
    {
        Steps().Array[0, MaximumOperations].Sample(HistoryModel.RunOnNewShell, threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies the name and host name are one value that registers the shell until it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndHostName_RegisterAndUnregisterTheShell()
    {
        Gen.Select(_text, Gen.Bool, Gen.Int[1, MaximumDisposals], Drawn.Of).Sample(
            static (suffix, useHostName, disposals) =>
            {
                var name = ShellHarness.NewShellName() + suffix;
                var shell = new NavigationShell();
                if (useHostName)
                {
                    shell.HostName = name;
                }
                else
                {
                    shell.Name = name;
                }

                var registered = ViewModelRoutedViewHostMixins.NavigationHost.TryGetValue(name, out var host) && ReferenceEquals(host, shell);
                var same = shell.Name == name
                    && shell.HostName == name
                    && (string)shell.GetValue(NavigationShell.NameProperty) == name
                    && !shell.RequiresSetup;
                for (var i = 0; i < disposals; i++)
                {
                    shell.Dispose();
                }

                return registered && same && !ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name);
            },
            threads: 1);

        await Task.CompletedTask;
    }
}

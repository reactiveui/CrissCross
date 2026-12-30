// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Splat;
using static CrissCross.Tests.NavigationDoubles;
using static CrissCross.Tests.SerialNavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks the navigation shorthands on a host pass their arguments on.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed class NavigationExtensionsPropertyTests
{
    /// <summary>The calls that code holding a host can make.</summary>
    private enum HostCall
    {
        /// <summary>Navigate without a contract.</summary>
        Navigate = 0,

        /// <summary>Navigate with a contract.</summary>
        NavigateContract = 1,

        /// <summary>Navigate and reset.</summary>
        Reset = 2,

        /// <summary>Navigate and reset with a contract.</summary>
        ResetContract = 3,

        /// <summary>Go back.</summary>
        Back = 4,

        /// <summary>Navigate from a request.</summary>
        Request = 5,

        /// <summary>Navigate and reset from a request.</summary>
        ResetRequest = 6,
    }

    /// <summary>Checks the host shorthands pass their arguments on, with no contract or parameter when none is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostShorthands_PassTheirArguments()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<HostCall>(), Gen.Bool, Drawn.Of), static input =>
        {
            var (kind, withContract) = input;
            using var services = Services.Register();
            using var host = new RecordingHost();
            var contract = withContract ? Contract : null;
            var expected = Make(host, kind, services.Target(contract), contract);
            IViewModelRoutedViewHost surface = host;
            return host.Calls.SequenceEqual([expected])
                && Rejects(() => surface.Navigate(new NavigationKeyRequest<NamedModel>()))
                && Rejects(() => surface.NavigateAndReset(new NavigationKeyRequest<NamedModel>()));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

/// <summary>Checks a request uses the registered pair when the locator has no view model, and refuses other keys.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_UseTheRegisteredPairWithoutALocatorEntry()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (reset, withContract) = input;
            using var services = Services.Register();
            var contract = withContract ? Contract : null;
            var parameter = new object();
            AppLocator.CurrentMutable.UnregisterAll<TargetModel>();
            AppLocator.CurrentMutable.UnregisterAll<TargetModel>(Contract);
            using var host = new RecordingHost();
            using var unresolved = new EngineHost();
            var request = new NavigationKeyRequest<TargetModel> { Options = new() { Contract = contract, Parameter = parameter } };
            var unknown = new NavigationKeyRequest<NamedModel>();
            if (reset)
            {
                host.NavigateAndReset(request);
            }
            else
            {
                host.Navigate(request);
            }

            return host.Calls.SequenceEqual([new(reset ? Reset : Resolved, services.Target(contract), contract, parameter)])
                && Rejects(() => host.Navigate(unknown))
                && Rejects(() => host.NavigateAndReset(unknown))
                && Rejects(() => unresolved.Navigate(request))
                && Rejects(() => unresolved.NavigateAndReset(request));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a key request is refused when the app registers neither a navigator nor a registry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_AreRefusedWithoutANavigatorOrRegistry()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static reset =>
        {
            using var services = Services.Register();
            AppLocator.CurrentMutable.UnregisterAll<TargetModel>();
            AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
            AppLocator.CurrentMutable.UnregisterAll<INavigationRegistry>();
            using var host = new RecordingHost();
            var request = new NavigationKeyRequest<TargetModel>();

            return Rejects(() =>
            {
                if (reset)
                {
                    host.NavigateAndReset(request);
                }
                else
                {
                    host.Navigate(request);
                }
            });
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks an error from the registered factory reaches the caller unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_PassOnFactoryErrors()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static message =>
        {
            using var services = Services.Register();
            var failure = new NotSupportedException(message);
            var registry = new NavigationRegistry();
            _ = registry.Register<TargetModel, TargetView>(_ => throw failure, static _ => new(), null);
            AppLocator.CurrentMutable.UnregisterAll<TargetModel>();
            AppLocator.CurrentMutable.UnregisterAll<INavigationRegistry>();
            AppLocator.CurrentMutable.RegisterConstant<INavigationRegistry>(registry);
            using var host = new RecordingHost();
            try
            {
                host.Navigate(new NavigationKeyRequest<TargetModel>());
                return false;
            }
            catch (NotSupportedException error)
            {
                return ReferenceEquals(error, failure) && host.Calls.Count == 0;
            }
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Makes one of the host shorthands.</summary>
    /// <param name="surface">The host.</param>
    /// <param name="kind">Which call.</param>
    /// <param name="model">The view model.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>What the host should have been asked to do.</returns>
    private static Call Make(IViewModelRoutedViewHost surface, HostCall kind, TargetModel model, string? contract)
    {
        var parameter = new object();
        var request = new NavigationKeyRequest<TargetModel> { Options = new() { Contract = contract, Parameter = parameter } };
        switch (kind)
        {
            case HostCall.Navigate:
            {
                surface.Navigate(model);
                return new(Navigated, model);
            }

            case HostCall.NavigateContract:
            {
                surface.Navigate(model, contract);
                return new(Navigated, model, contract);
            }

            case HostCall.Reset:
            {
                surface.NavigateAndReset(model);
                return new(Reset, model);
            }

            case HostCall.ResetContract:
            {
                surface.NavigateAndReset(model, contract);
                return new(Reset, model, contract);
            }

            case HostCall.Back:
            {
                _ = surface.NavigateBack();
                return new(WentBack);
            }

            case HostCall.Request:
            {
                surface.Navigate(request);
                return new(Navigated, model, contract, parameter);
            }

            default:
            {
                surface.NavigateAndReset(request);
                return new(Reset, model, contract, parameter);
            }
        }
    }

    /// <summary>Gets whether a request for an unregistered view model is refused.</summary>
    /// <param name="action">The request.</param>
    /// <returns>Whether it threw.</returns>
    private static bool Rejects(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}

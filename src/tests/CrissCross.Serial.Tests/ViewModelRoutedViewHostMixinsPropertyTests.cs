// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Splat;
using static CrissCross.Tests.NavigationDoubles;
using static CrissCross.Tests.SerialNavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks every navigation call reaches the host it names, with its arguments, and that hosts are found by their names.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>Checks calls from view models that name their host, or pick one for each call, reach that host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModelCalls_ReachTheNamedHost()
    {
        var call = Gen.Select(Gen.Enum<ModelCall>(), Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(call.Array[1, MaximumSteps], static calls =>
        {
            using var scope = new HostScope();
            var first = scope.Register(new());
            var second = scope.Register(new());
            using var services = Services.Register();
            foreach (var (kind, toSecond, ownName, withContract, viewKey) in calls)
            {
                var target = toSecond ? second : first;
                var other = toSecond ? first : second;
                var arguments = new CallArguments(kind, withContract ? Contract : null, new(), viewKey);
                var expected = Expect(services, arguments);
                target.Calls.Clear();
                other.Calls.Clear();
                if (ownName)
                {
                    using var model = new NamedModel(target.HostName);
                    CallAsNamed(model, arguments);
                }
                else
                {
                    using var model = new HostedModel();
                    CallAsHosted(model, target.HostName, arguments);
                }

                if (!target.Calls.SequenceEqual([expected]) || other.Calls.Count != 0)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a call that names no host reaches the first one registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnamedCalls_ReachTheFirstHost()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.OneOf(null, string.Empty, " "), Gen.Bool, Drawn.Of), static input =>
        {
            var (name, clearFirst) = input;
            using var scope = new HostScope();
            var host = scope.Register(new());
            using var model = new HostedModel();
            var parameter = new object();
            if (clearFirst)
            {
                model.ClearHistory();
                _ = model.NavigateBack();
                _ = model.NavigateBack(name);
                return host.Calls.SequenceEqual([new(Cleared), new(WentBack)]);
            }

            model.ClearHistory(name!);
            _ = model.NavigateBack(name, parameter);
            return host.Calls.SequenceEqual([new(Cleared), new(WentBack, Parameter: parameter)]);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a host is found by each of its names, is set up if it asks, and is forgotten when unregistered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hosts_AreFoundByEveryName()
    {
        var name = Gen.OneOf((string?)null, string.Empty, " ", "one", "two", "three");

        var checkedInputs = PropertyCheck.Holds(Gen.Select(name, name, name, Gen.Bool, Drawn.Of), static input =>
        {
            var (ownerName, hostName, viewName, requiresSetup) = input;
            using var scope = new HostScope();
            using var host = new RecordingHost { HostName = hostName!, Name = viewName!, RequiresSetup = requiresSetup };
            using var owner = new OwnerModel(ownerName);
            owner.SetMainNavigationHost(host);
            var names = new List<string>();
            foreach (var candidate in new[] { ownerName, hostName, viewName })
            {
                if (!string.IsNullOrWhiteSpace(candidate) && !names.Contains(candidate))
                {
                    names.Add(candidate);
                }
            }

            var key = host.HostName;
            var generated = names.Count == 0 && key.StartsWith("__crisscross_host_", StringComparison.Ordinal);
            var found = (names.Count == 0 ? generated : key == names[0])
                && host.Name == (string.IsNullOrWhiteSpace(viewName) ? key : viewName)
                && host.Setups == (requiresSetup ? 1 : 0)
                && names.TrueForAll(candidate => ViewModelRoutedViewHostMixins.TryGetNavigationHost(candidate, out var match) && ReferenceEquals(match, host));
            host.Name = "renamed";
            var aliased = ViewModelRoutedViewHostMixins.TryGetNavigationHost("renamed", out var renamed) && ReferenceEquals(renamed, host);
            ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);
            return found
                && aliased
                && ViewModelRoutedViewHostMixins.NavigationHost.Count == 0
                && !ViewModelRoutedViewHostMixins.TryGetNavigationHost(key, out _);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a setup stream reports once for each time its own host is registered, however many others register.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhenSetup_ReportsItsOwnHostOnly()
    {
        var inputs = Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool.Array[0, MaximumSteps], Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (ownName, unnamed, subscribeFirst, registrations) = input;
            AppLocator.CurrentMutable.SetupComplete();
            using var scope = new HostScope();
            using var host = new RecordingHost();
            using var named = new NamedModel(host.HostName);
            using var hosted = new HostedModel();

            // With no name, the stream follows the first host, which here is the one under test.
            var byHostName = unnamed ? hosted.WhenSetup() : hosted.WhenSetup(host.HostName);
            var setup = ownName ? named.WhenSetup() : byHostName;
            var reports = 0;
            IDisposable? subscription = null;
            if (subscribeFirst)
            {
                subscription = setup.Subscribe(_ => reports++);
            }

            _ = scope.Register(host);
            subscription ??= setup.Subscribe(_ => reports++);
            var expected = 1;
            foreach (var again in registrations)
            {
                AppLocator.CurrentMutable.SetupComplete();
                _ = scope.Register(again ? host : new());
                expected += again ? 1 : 0;
            }

            subscription.Dispose();
            _ = scope.Register(host);
            return reports == expected;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a back stream starts false and then reports each change of its host's answer, once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_FollowsTheHost()
    {
        var answer = Gen.OneOf((bool?)null, false, true);
        var inputs = Gen.Select(Gen.Bool, Gen.Bool, answer, Gen.Select(answer, Gen.Bool, Drawn.Of).Array[0, MaximumSteps], Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (ownName, subscribeFirst, initial, changes) = input;
            AppLocator.CurrentMutable.SetupComplete();
            using var scope = new HostScope();
            using var host = new RecordingHost();
            host.Back.OnNext(initial);
            using var named = new NamedModel(host.HostName);
            using var hosted = new HostedModel();
            var back = ownName ? named.CanNavigateBack() : hosted.CanNavigateBack(host.HostName);
            var reported = new List<bool>();
            IDisposable? subscription = null;
            if (subscribeFirst)
            {
                subscription = back.Subscribe(reported.Add);
            }

            _ = scope.Register(host);
            subscription ??= back.Subscribe(reported.Add);
            List<bool> expected = [false];
            Report(expected, initial);
            foreach (var (value, registerOther) in changes)
            {
                if (registerOther)
                {
                    _ = scope.Register(new());
                }

                host.Back.OnNext(value);
                Report(expected, value);
            }

            subscription.Dispose();
            host.Back.OnNext(!expected[^1]);
            return reported.SequenceEqual(expected);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the unnamed back stream follows the first host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_WithoutANameFollowsTheFirstHost()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static answer =>
        {
            using var scope = new HostScope();
            var host = scope.Register(new());
            host.Back.OnNext(answer);
            using var model = new HostedModel();
            var reported = new List<bool>();
            using var subscription = model.CanNavigateBack().Subscribe(reported.Add);
            return reported.SequenceEqual(answer ? [false, true] : [false]);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a view's handlers run for its own view model only, and the view model hears too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewHandlers_RunForTheirViewModel()
    {
        var name = Gen.OneOf((string?)null, "mine", "other");

        var checkedInputs = PropertyCheck.Holds(Gen.Select(name, name, Gen.Bool, Drawn.Of), static input =>
        {
            var (fromName, toName, hasHost) = input;
            using var scope = new HostScope();
            var hostName = hasHost ? scope.Register(new()).HostName : Guid.NewGuid().ToString();
            using var mine = new RecordingViewModel("mine");
            using var view = new RecordingView { ViewModel = mine };
            using var from = fromName is null ? null : new RecordingViewModel(fromName);
            using var to = toName is null ? null : new RecordingViewModel(toName);
            var departed = 0;
            var arrived = 0;
            var leaving = 0;
            var passedOn = 0;
            view.WhenNavigatedFrom(_ => departed++);
            view.WhenNavigatedTo((_, _) => arrived++);
            view.WhenNavigating(args =>
            {
                leaving++;
                return args;
            });
            using var listener = ViewModelRoutedViewHostMixins.TryGetResultNavigating(hostName, out var results)
                ? results.Subscribe(_ => passedOn++)
                : null;

            var args = new ViewModelNavigatingEventArgs(from, to, NavigationType.New, view, hostName);
            ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(args);
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(args);
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(null!);
            ViewModelRoutedViewHostMixins.GetCurrentViewDisposable(args).Dispose();

            var isFrom = fromName == "mine";
            var isTo = toName == "mine";
            var fromMatches = fromName is null || isFrom;
            var counted = departed == (isFrom ? 1 : 0)
                && arrived == (isTo ? 1 : 0)
                && leaving == (isFrom ? 1 : 0)
                && passedOn == (fromMatches && hasHost ? 1 : 0)
                && view is { ISetupNavigatedFrom: true, ISetupNavigatedTo: true, ISetupNavigating: true };
            var expectedFrom = new List<string>();
            if (isFrom)
            {
                expectedFrom.AddRange(["from", "navigating"]);
            }

            return counted
                && (from?.Events.SequenceEqual(expectedFrom) ?? true)
                && (to?.Events.SequenceEqual(isTo ? ["to"] : []) ?? true);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BreadcrumbTrail"/>.</summary>
public sealed class BreadcrumbTrailTests
{
    /// <summary>The number of crumbs of a bar that can go back.</summary>
    private const int Crumbs = 2;

    /// <summary>Checks a bar with no host name cannot navigate.</summary>
    /// <param name="hostName">The host name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    public async Task RequireHostName_WithoutAName_Throws(string? hostName) =>
        await Assert.That(() => BreadcrumbTrail.RequireHostName(hostName)).Throws<InvalidOperationException>();

    /// <summary>Checks a given host name comes back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireHostName_WithAName_ReturnsIt() =>
        await Assert.That(BreadcrumbTrail.RequireHostName("main")).IsEqualTo("main");

    /// <summary>Checks a type with no crumb is not found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOf_WithoutACrumbOfTheType_IsMinusOne()
    {
        Type[] trail = [typeof(int)];

        await Assert.That(BreadcrumbTrail.IndexOf(trail, trail.Length, static (items, i) => items[i], typeof(string))).IsEqualTo(-1);
    }

    /// <summary>Checks a new type gets a crumb with the given content or the type name.</summary>
    /// <param name="content">The content given.</param>
    /// <param name="expected">The content of the crumb.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("home", "home")]
    [Arguments(null, "String")]
    public async Task Show_ANewType_AddsACrumb(string? content, string expected)
    {
        List<Crumb> trail = [new(typeof(int), "Int32")];

        BreadcrumbTrail.Show(
            trail,
            trail.Count,
            typeof(string),
            content,
            static (items, i) => items[i].Type,
            static (items, i) => items.RemoveAt(i),
            static (items, type, text) => items.Add(new(type, text)));

        await Assert.That(trail[^1]).IsEqualTo(new(typeof(string), expected));
        await Assert.That(trail.Count).IsEqualTo(Crumbs);
    }

    /// <summary>Checks a bar shows the type in its trail before it opens the view in its host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_ShowsThenOpensInTheHost()
    {
        List<string> calls = [];

        BreadcrumbTrail.Open(
            calls,
            "main",
            typeof(int),
            new NavigationRequestOptions { Contract = "edit", Parameter = 1 },
            "one",
            static (log, type, content) => log.Add($"show {type.Name} {content}"),
            static (log, type, options) => log.Add($"open {type.Name} {options.HostName} {options.Contract} {options.Parameter}"));

        await Assert.That(string.Join(';', calls)).IsEqualTo("show Int32 one;open Int32 main edit 1");
    }

    /// <summary>Checks nothing is shown or opened without a host name or a type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_WithoutAHostOrType_DoesNothing()
    {
        List<string> calls = [];
        Action<List<string>, Type, string?> show = static (log, _, _) => log.Add("show");
        Action<List<string>, Type, NavigationRequestOptions> start = static (log, _, _) => log.Add("open");

        await Assert.That(() => BreadcrumbTrail.Open(calls, null, typeof(int), new(), null, show, start)).Throws<InvalidOperationException>();
        await Assert.That(() => BreadcrumbTrail.Open(calls, "main", null!, new(), null, show, start)).Throws<ArgumentNullException>();
        await Assert.That(calls).IsEmpty();
    }

    /// <summary>Checks a request is shown by its key and sent to the host of the bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenRequest_ShowsTheKeyAndSendsTheRequest()
    {
        List<string> calls = [];
        NavigationKeyRequest<string> request = new() { Options = new() { Contract = "edit" } };

        BreadcrumbTrail.OpenRequest(
            calls,
            "main",
            request,
            null,
            static (log, type, content) => log.Add($"show {type.Name} {content}"),
            static (log, aimed) => log.Add($"open {aimed.Options.HostName} {aimed.Options.Contract}"));

        await Assert.That(string.Join(';', calls)).IsEqualTo("show String ;open main edit");
    }

    /// <summary>Checks a missing request is refused by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenRequest_WithoutARequest_Throws() =>
        await Assert.That(static () => BreadcrumbTrail.OpenRequest<List<string>, string>(
            [],
            "main",
            null!,
            null,
            static (_, _, _) => { },
            static (_, _) => { })).Throws<ArgumentNullException>();

    /// <summary>Checks going back does nothing without crumbs or when the host cannot go back.</summary>
    /// <param name="count">The number of crumbs.</param>
    /// <param name="expectedCalls">The number of times the host is asked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 0)]
    [Arguments(Crumbs, 1)]
    public async Task Back_WithNowhereToGo_ShowsNothing(int count, int expectedCalls)
    {
        List<string> calls = [];

        var viewModel = BreadcrumbTrail.Back(
            calls,
            "main",
            count,
            null,
            static (log, host, _) =>
            {
                log.Add(host);
                return null;
            },
            static (log, _, _) => log.Add("show"));

        await Assert.That(viewModel).IsNull();
        await Assert.That(calls.Count).IsEqualTo(expectedCalls);
    }

    /// <summary>Checks going back shows the view model gone back to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Back_ShowsTheViewModelGoneBackTo()
    {
        List<string> calls = [];
        using var target = new Screen { DisplayName = "Start" };

        var viewModel = BreadcrumbTrail.Back(
            new Return(calls, target),
            "main",
            Crumbs,
            null,
            static (bar, _, _) => bar.Target,
            static (bar, type, content) => bar.Calls.Add($"{type.Name} {content}"));

        await Assert.That(viewModel).IsSameReferenceAs(target);
        await Assert.That(string.Join(';', calls)).IsEqualTo("Screen Start");
    }

    /// <summary>Checks a copied request is aimed at the host and leaves the caller's request alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForHost_DoesNotChangeTheRequest()
    {
        NavigationKeyRequest<string> request = new() { Options = new() { Contract = "edit", Parameter = 1 } };

        var copy = BreadcrumbTrail.ForHost(request, "main");

        await Assert.That(copy.Options.HostName).IsEqualTo("main");
        await Assert.That(copy.Options.Contract).IsEqualTo("edit");
        await Assert.That(copy.Options.Parameter).IsEqualTo(1);
        await Assert.That(request.Options.HostName).IsNull();
    }

    /// <summary>A crumb of a plain list trail.</summary>
    /// <param name="Type">The type it opens.</param>
    /// <param name="Content">What it shows.</param>
    private readonly record struct Crumb(Type Type, string Content);

    /// <summary>A bar that goes back to one view model.</summary>
    /// <param name="Calls">What the bar was asked to show.</param>
    /// <param name="Target">The view model gone back to.</param>
    private readonly record struct Return(List<string> Calls, Screen Target);

    /// <summary>A view model to go back to.</summary>
    private sealed class Screen : RxObject;
}

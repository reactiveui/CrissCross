// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks that a call rejects a missing argument.</summary>
internal static class Nulls
{
    /// <summary>The <c>navigator</c> parameter.</summary>
    internal const string Navigator = "navigator";

    /// <summary>The <c>request</c> parameter.</summary>
    internal const string Request = "request";

    /// <summary>The <c>viewHost</c> parameter.</summary>
    internal const string ViewHost = "viewHost";

    /// <summary>The <c>viewModel</c> parameter.</summary>
    internal const string ViewModel = "viewModel";

    /// <summary>The <c>view</c> parameter.</summary>
    internal const string View = "view";

    /// <summary>The <c>journal</c> parameter.</summary>
    internal const string Journal = "journal";

    /// <summary>The <c>entryId</c> parameter.</summary>
    internal const string EntryId = "entryId";

    /// <summary>The <c>target</c> parameter.</summary>
    internal const string Target = "target";

    /// <summary>The <c>action</c> parameter.</summary>
    internal const string Action = "action";

    /// <summary>The <c>resolver</c> parameter.</summary>
    internal const string Resolver = "resolver";

    /// <summary>The <c>sourceList</c> parameter.</summary>
    internal const string SourceList = "sourceList";

    /// <summary>The <c>predicate</c> parameter.</summary>
    internal const string Predicate = "predicate";

    /// <summary>The <c>source</c> parameter.</summary>
    internal const string Source = "source";

    /// <summary>The <c>steps</c> parameter.</summary>
    internal const string Steps = "steps";

    /// <summary>The <c>items</c> parameter.</summary>
    internal const string Items = "items";

    /// <summary>The <c>chips</c> parameter.</summary>
    internal const string Chips = "chips";

    /// <summary>The <c>options</c> parameter.</summary>
    internal const string Options = "options";

    /// <summary>The <c>key</c> parameter.</summary>
    internal const string Key = "key";

    /// <summary>The <c>displayName</c> parameter.</summary>
    internal const string DisplayName = "displayName";

    /// <summary>The <c>message</c> parameter.</summary>
    internal const string Message = "message";

    /// <summary>The <c>navigation</c> parameter.</summary>
    internal const string Navigation = "navigation";

    /// <summary>The <c>handler</c> parameter.</summary>
    internal const string Handler = "handler";

    /// <summary>The <c>rxObject</c> parameter.</summary>
    internal const string RxObject = "rxObject";

    /// <summary>The <c>navigationKey</c> parameter.</summary>
    internal const string NavigationKey = "navigationKey";

    /// <summary>The <c>handlerFactory</c> parameter.</summary>
    internal const string HandlerFactory = "handlerFactory";

    /// <summary>The <c>addHandler</c> parameter.</summary>
    internal const string AddHandler = "addHandler";

    /// <summary>The <c>removeHandler</c> parameter.</summary>
    internal const string RemoveHandler = "removeHandler";

    /// <summary>The <c>serviceType</c> parameter.</summary>
    internal const string ServiceType = "serviceType";

    /// <summary>The <c>createViewModel</c> parameter.</summary>
    internal const string CreateViewModel = "createViewModel";

    /// <summary>The <c>createView</c> parameter.</summary>
    internal const string CreateView = "createView";

    /// <summary>The <c>registration</c> parameter.</summary>
    internal const string Registration = "registration";

    /// <summary>The <c>registry</c> parameter.</summary>
    internal const string Registry = "registry";

    /// <summary>The <c>sourceKey</c> parameter.</summary>
    internal const string SourceKey = "sourceKey";

    /// <summary>The <c>knownContracts</c> parameter.</summary>
    internal const string KnownContracts = "knownContracts";

    /// <summary>The <c>host</c> parameter.</summary>
    internal const string Host = "host";

    /// <summary>The <c>surface</c> parameter.</summary>
    internal const string Surface = "surface";

    /// <summary>The <c>type</c> parameter.</summary>
    internal const string Type = "type";

    /// <summary>The <c>accessors</c> parameter.</summary>
    internal const string Accessors = "accessors";

    /// <summary>Runs a call and reports whether it named the missing argument.</summary>
    /// <param name="call">The call that is given a null argument.</param>
    /// <param name="parameterName">The parameter that was null.</param>
    /// <returns><c>true</c> when the call threw for that parameter.</returns>
    internal static bool Rejected(Action call, string parameterName)
    {
        try
        {
            call();
            return false;
        }
        catch (ArgumentNullException error)
        {
            return error.ParamName == parameterName;
        }
    }
}

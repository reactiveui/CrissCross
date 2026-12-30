// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.NavigationDoubles;
using static CrissCross.Tests.SerialNavigationDoubles;

namespace CrissCross.Tests;

/// <summary>The calls that a view model can make.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>The calls a view model can make.</summary>
    private enum ModelCall
    {
        /// <summary>Clear the history.</summary>
        ClearHistory = 0,

        /// <summary>Go back.</summary>
        Back = 1,

        /// <summary>Navigate to a view model type given as a type argument.</summary>
        ViewGeneric = 2,

        /// <summary>Navigate to a view model type.</summary>
        ViewType = 3,

        /// <summary>Resolve a key given as a type argument.</summary>
        KeyGeneric = 4,

        /// <summary>Resolve a key type.</summary>
        KeyType = 5,

        /// <summary>Navigate and clear the history.</summary>
        ViewAndClear = 6,

        /// <summary>Navigate to a view model type without options.</summary>
        BareViewType = 7,

        /// <summary>Resolve a key type without options.</summary>
        BareKeyType = 8,
    }

    /// <summary>Gets what the host should be asked to do.</summary>
    /// <param name="services">The registered view models.</param>
    /// <param name="call">The call.</param>
    /// <returns>What the host records. A repeated navigation back is recorded once.</returns>
    private static Call Expect(Services services, in CallArguments call) => call.Kind switch
    {
        ModelCall.ClearHistory => new(Cleared),
        ModelCall.Back => new(WentBack, Parameter: call.Parameter),
        ModelCall.ViewGeneric or ModelCall.ViewType => new(Navigated, services.Target(call.Contract), call.Contract, call.Parameter),
        ModelCall.KeyGeneric or ModelCall.KeyType => new(Resolved, services.Target(call.Contract), call.Contract, call.Parameter),
        ModelCall.ViewAndClear => new(Reset, services.Target(call.Contract), call.Contract, call.Parameter),
        ModelCall.BareViewType => new(Navigated, services.Plain),
        _ => new(Resolved, services.Plain),
    };

    /// <summary>Makes one of the calls through the overloads that use the view model's own host name.</summary>
    /// <param name="model">The calling view model.</param>
    /// <param name="call">The call to make.</param>
    private static void CallAsNamed(NamedModel model, in CallArguments call)
    {
        var options = new NavigationRequestOptions { Contract = call.Contract, Parameter = call.Parameter };
        var request = new NavigationKeyRequest<TargetModel> { Options = options };
        var key = call.ViewKey ? typeof(TargetView) : typeof(TargetModel);
        switch (call.Kind)
        {
            case ModelCall.ClearHistory:
            {
                model.ClearHistory();
                break;
            }

            case ModelCall.Back:
            {
                model.NavigateBack(call.Parameter);
                model.NavigateBack();
                break;
            }

            case ModelCall.ViewGeneric:
            {
                model.NavigateToView(request);
                break;
            }

            case ModelCall.ViewType:
            {
                model.NavigateToView(typeof(TargetModel), options);
                break;
            }

            case ModelCall.KeyGeneric:
            {
                model.NavigateTo(new NavigationKeyRequest<TargetModel> { Options = options });
                break;
            }

            case ModelCall.KeyType:
            {
                model.NavigateTo(key, options);
                break;
            }

            case ModelCall.ViewAndClear:
            {
                model.NavigateToViewAndClearHistory(request);
                break;
            }

            case ModelCall.BareViewType:
            {
                model.NavigateToView(typeof(TargetModel));
                break;
            }

            default:
            {
                model.NavigateTo(key);
                break;
            }
        }
    }

    /// <summary>Makes one of the calls through the overloads that take a host name each time.</summary>
    /// <param name="model">The calling view model.</param>
    /// <param name="hostName">The host to call.</param>
    /// <param name="call">The call to make.</param>
    private static void CallAsHosted(HostedModel model, string hostName, in CallArguments call)
    {
        var options = new NavigationRequestOptions { HostName = hostName, Contract = call.Contract, Parameter = call.Parameter };
        var bare = new NavigationRequestOptions { HostName = hostName };
        var request = new NavigationKeyRequest<TargetModel> { Options = options };
        var key = call.ViewKey ? typeof(TargetView) : typeof(TargetModel);
        switch (call.Kind)
        {
            case ModelCall.ClearHistory:
            {
                model.ClearHistory(hostName);
                break;
            }

            case ModelCall.Back:
            {
                _ = model.NavigateBack(hostName, call.Parameter);
                _ = model.NavigateBack(hostName);
                break;
            }

            case ModelCall.ViewGeneric:
            {
                model.NavigateToView(request);
                break;
            }

            case ModelCall.ViewType:
            {
                model.NavigateToView(typeof(TargetModel), options);
                break;
            }

            case ModelCall.KeyGeneric:
            {
                model.NavigateTo(new NavigationKeyRequest<TargetModel> { Options = options });
                break;
            }

            case ModelCall.KeyType:
            {
                model.NavigateTo(key, options);
                break;
            }

            case ModelCall.ViewAndClear:
            {
                model.NavigateToViewAndClearHistory(request);
                break;
            }

            case ModelCall.BareViewType:
            {
                // The overload without options names no host, so it reaches the first one.
                model.NavigateToView(typeof(TargetModel), bare);
                break;
            }

            default:
            {
                model.NavigateTo(key, bare);
                break;
            }
        }
    }

    /// <summary>What a call was asked to do.</summary>
    /// <param name="Kind">Which call.</param>
    /// <param name="Contract">The contract.</param>
    /// <param name="Parameter">The parameter.</param>
    /// <param name="ViewKey">Whether a key navigation names the view rather than the view model.</param>
    private readonly record struct CallArguments(ModelCall Kind, string? Contract, object Parameter, bool ViewKey);
}

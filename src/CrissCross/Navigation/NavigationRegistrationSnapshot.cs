// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>The registrations as they were when a navigator was asked for.</summary>
/// <param name="ViewModels">The registrations keyed by view model type and contract.</param>
/// <param name="Views">The registrations keyed by view type and contract.</param>
internal sealed record NavigationRegistrationSnapshot(
    Dictionary<NavigationLookupKey, NavigationRegistrationDescriptor> ViewModels,
    Dictionary<NavigationLookupKey, NavigationRegistrationDescriptor> Views);

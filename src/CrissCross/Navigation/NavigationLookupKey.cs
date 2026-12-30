// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Identifies one side of a navigation registration by source kind, service type, and contract.</summary>
/// <param name="SourceKind">The navigation source kind.</param>
/// <param name="ServiceType">The registered service type.</param>
/// <param name="Contract">The optional navigation contract, compared by ordinal.</param>
internal readonly record struct NavigationLookupKey(NavigationSourceKind SourceKind, Type ServiceType, string? Contract);

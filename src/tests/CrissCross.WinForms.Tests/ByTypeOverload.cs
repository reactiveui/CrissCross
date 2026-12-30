// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The navigation overloads that resolve a view for a view model.</summary>
internal enum ByTypeOverload
{
    /// <summary>Navigate by compile-time type.</summary>
    Typed = 0,

    /// <summary>Navigate by compile-time type and reset history.</summary>
    TypedReset = 1,

    /// <summary>Navigate by runtime type.</summary>
    Runtime = 2,

    /// <summary>Navigate by runtime type and reset history.</summary>
    RuntimeReset = 3,
}

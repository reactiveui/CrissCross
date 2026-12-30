// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET
namespace System.Runtime.CompilerServices;

/// <summary>Stops the compiler from zeroing locals. The LibraryImport generator puts it on the methods it writes.</summary>
[AttributeUsage(
    AttributeTargets.Module
    | AttributeTargets.Class
    | AttributeTargets.Struct
    | AttributeTargets.Constructor
    | AttributeTargets.Method
    | AttributeTargets.Property
    | AttributeTargets.Event
    | AttributeTargets.Interface,
    Inherited = false)]
internal sealed class SkipLocalsInitAttribute : Attribute;
#endif

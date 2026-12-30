// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET
using System.ComponentModel;

namespace System.Runtime.CompilerServices;

/// <summary>Ranks an overload above the others that accept the same arguments, on older .NET versions.</summary>
[System.Diagnostics.DebuggerDisplay("OverloadResolutionPriorityAttribute: {Priority}")]
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
internal sealed class OverloadResolutionPriorityAttribute : Attribute
{
    /// <summary>Initializes a new instance of the <see cref="OverloadResolutionPriorityAttribute"/> class.</summary>
    /// <param name="priority">The rank; a higher one wins and the default is zero.</param>
    public OverloadResolutionPriorityAttribute(int priority) => Priority = priority;

    /// <summary>Gets the rank of the overload.</summary>
    public int Priority { get; }
}
#endif

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET
namespace System.Runtime.InteropServices;

/// <summary>Marks a method whose native call the source generator writes. .NET Framework does not have it.</summary>
/// <param name="libraryName">The native library that exports the function.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class LibraryImportAttribute(string libraryName) : Attribute
{
    /// <summary>Gets the native library that exports the function.</summary>
    public string LibraryName { get; } = libraryName;

    /// <summary>Gets or sets the exported name of the function.</summary>
    public string? EntryPoint { get; set; }
}
#endif

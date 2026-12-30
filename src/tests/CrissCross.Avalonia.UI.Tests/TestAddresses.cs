// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes file addresses that are right for the system the tests run on.</summary>
internal static class TestAddresses
{
    /// <summary>Gets the address of a file in the temporary folder. The file is not made.</summary>
    /// <param name="name">The name of the file.</param>
    /// <returns>The address.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string ForFile(string name) => new Uri(Path.Combine(Path.GetTempPath(), name)).AbsoluteUri;
}

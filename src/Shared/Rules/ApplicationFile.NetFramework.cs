// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>The file of the running application, which holds its company and title.</summary>
[ExcludeFromCodeCoverage]
internal static class ApplicationFile
{
    /// <summary>Gets the file of the running application. On the .NET Framework the application domain is named after it.</summary>
    /// <returns>The path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Current() =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppDomain.CurrentDomain.FriendlyName);
}
#endif

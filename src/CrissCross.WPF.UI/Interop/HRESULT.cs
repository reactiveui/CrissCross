// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>Result codes that Windows functions return.</summary>
internal static class HRESULT
{
    /// <summary>The operation succeeded.</summary>
    public const int S_OK = 0;

    /// <summary>One or more arguments are not valid.</summary>
    public const int E_INVALIDARG = unchecked((int)0x80070057);

    /// <summary>The object does not support the interface.</summary>
    public const int E_NOINTERFACE = unchecked((int)0x80004002);
}

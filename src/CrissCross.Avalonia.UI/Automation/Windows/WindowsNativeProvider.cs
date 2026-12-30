// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Moves a provider between its public side and its native side.</summary>
internal static class WindowsNativeProvider
{
    /// <summary>Gets the native side of a provider.</summary>
    /// <typeparam name="T">The native interface.</typeparam>
    /// <param name="provider">The provider.</param>
    /// <returns>The same object, or for a provider of Windows the object Windows gave.</returns>
    /// <exception cref="InvalidCastException">The provider has no such native side.</exception>
    internal static T? Native<T>(object? provider)
        where T : class => (T?)Unwrap(provider);

    /// <summary>Gets the object that crosses into native code for a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value, or for a wrapped provider of Windows the object Windows gave.</returns>
    internal static object? Unwrap(object? value) => value is WindowsHostProvider host ? host.Native : value;

    /// <summary>Gets the public side of an object that native code passed back.</summary>
    /// <typeparam name="T">The public interface.</typeparam>
    /// <param name="native">The object.</param>
    /// <returns>The provider.</returns>
    /// <exception cref="ArgumentException">The object is not such a provider.</exception>
    internal static T Public<T>(object native)
        where T : class
    {
        if (native is T provider)
        {
            return provider;
        }

        return native is INativeRawElementProviderSimple foreign && new WindowsHostProvider(foreign) is T wrapped
            ? wrapped
            : throw new ArgumentException("The object did not come from this provider.", nameof(native));
    }
}

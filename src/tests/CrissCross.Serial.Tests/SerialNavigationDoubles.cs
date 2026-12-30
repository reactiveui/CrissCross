// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>The doubles of the navigation call properties that change the registered hosts.</summary>
internal static class SerialNavigationDoubles
{
    /// <summary>Removes every host for the length of one input, then restores the ones other tests registered.</summary>
    internal sealed class HostScope : IDisposable
    {
        /// <summary>The hosts that were registered before.</summary>
        private readonly Dictionary<string, IViewModelRoutedViewHost> _earlier = new(ViewModelRoutedViewHostMixins.NavigationHost, StringComparer.Ordinal);

        /// <summary>The hosts registered by this input.</summary>
        private readonly List<RecordingHost> _hosts = [];

        /// <summary>Initializes a new instance of the <see cref="HostScope"/> class.</summary>
        public HostScope() => ViewModelRoutedViewHostMixins.NavigationHost.Clear();

        /// <inheritdoc/>
        public void Dispose()
        {
            foreach (var host in _hosts)
            {
                ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);
            }

            foreach (var pair in _earlier)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[pair.Key] = pair.Value;
            }
        }

        /// <summary>Registers a host under its own host name.</summary>
        /// <param name="host">The host.</param>
        /// <returns>The same host.</returns>
        internal RecordingHost Register(RecordingHost host)
        {
            _hosts.Add(host);
            using var owner = new OwnerModel(host.HostName);
            owner.SetMainNavigationHost(host);
            return host;
        }
    }

    /// <summary>A view model that names the host it navigates.</summary>
    /// <param name="hostName">The host name.</param>
    [System.Diagnostics.DebuggerDisplay("NamedModel: {Name}")]
    internal sealed class NamedModel(string hostName) : RxObject, IUseNavigation
    {
        /// <inheritdoc/>
        string? IUseNavigation.Name => hostName;
    }

    /// <summary>A view model that names a host on each call.</summary>
    [System.Diagnostics.DebuggerDisplay("HostedModel: {Name}")]
    internal sealed class HostedModel : RxObject;

    /// <summary>A view model that owns a navigation host.</summary>
    /// <param name="hostName">The owner's name.</param>
    [System.Diagnostics.DebuggerDisplay("OwnerModel: {Name}")]
    internal sealed class OwnerModel(string? hostName) : RxObject, ISetNavigation
    {
        /// <inheritdoc/>
        string? ISetNavigation.Name => hostName;
    }
}

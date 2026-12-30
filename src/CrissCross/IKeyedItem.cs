// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>An item that a shared state model finds by its key.</summary>
public interface IKeyedItem
{
    /// <summary>Gets the key that identifies the item.</summary>
    string Key { get; }
}

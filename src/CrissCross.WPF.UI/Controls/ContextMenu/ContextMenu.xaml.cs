// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Styles.Controls;
#else
namespace CrissCross.WPF.UI.Styles.Controls;
#endif

/// <summary>Applies the CrissCross context menu style to WPF text editors such as rich text boxes.</summary>
/// <remarks>
/// WPF creates these menus using an internal type. The dictionary looks up that type at runtime because XAML cannot name it.
/// Based on the approach at https://stackoverflow.com/a/56736232/9759874.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public partial class ContextMenu : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ContextMenu"/> class.</summary>
    /// <remarks>The dictionary queues style registration on the current dispatcher so other dictionaries can load first.</remarks>
    public ContextMenu()
    {
        // Run asynchronously so the other resource dictionaries are loaded before adding entries.
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(OnResourceDictionaryLoaded));
    }

    /// <summary>Adds the editor menu style only when both the internal type and the base style are available.</summary>
    /// <param name="dictionary">The dictionary holding the base style.</param>
    /// <param name="currentAssembly">The WPF assembly to search for the internal editor context menu type.</param>
    internal static void AddEditorContextMenuDefaultStyle(ResourceDictionary dictionary, Assembly currentAssembly)
    {
        var editorContextMenuType = Type.GetType(
            $"System.Windows.Documents.TextEditorContextMenu+EditorContextMenu, {currentAssembly}");

        if (editorContextMenuType is null || dictionary["UiContextMenu"] is not Style contextMenuStyle)
        {
            return;
        }

        var editorContextMenuStyle = new Style(editorContextMenuType, contextMenuStyle);
        dictionary.Add(editorContextMenuType, editorContextMenuStyle);
    }

    /// <summary>Looks for the editor context menu type in WPF's application assembly.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnResourceDictionaryLoaded() => AddEditorContextMenuDefaultStyle(this, typeof(Application).Assembly);
}

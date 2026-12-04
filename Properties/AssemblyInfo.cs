using Frosty.Core;
using Frosty.Core.Attributes;
using System.Runtime.InteropServices;
using System.Windows;
using YamlExportPlugin;

[assembly: ComVisible(false)]
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
[assembly: Guid("7d0c2f3a-5b8e-4c61-9a57-2e4f1b9d8c30")]

[assembly: PluginDisplayName("YAML Export")]
[assembly: PluginAuthor("Backport of J-Lyt's EbxYamlWriter")]
[assembly: PluginVersion("1.0.0.0")]

[assembly: RegisterMenuExtension(typeof(YamlExportMenuExtension))]
[assembly: RegisterDataExplorerContextMenu(typeof(YamlExportContextMenuItem))]

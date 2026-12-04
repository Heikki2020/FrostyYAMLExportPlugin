using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Windows;
using FrostySdk.Managers;
using System;
using System.Windows.Media;

namespace YamlExportPlugin
{
    public class YamlExportContextMenuItem : DataExplorerContextMenuExtension
    {
        public override string ContextItemName => "Export as YAML";

        public override ImageSource Icon => null;

        public override RelayCommand ContextItemClicked => new RelayCommand((o) =>
        {
            EbxAssetEntry entry = App.SelectedAsset as EbxAssetEntry;
            if (entry == null)
                return;

            FrostySaveFileDialog sfd = new FrostySaveFileDialog("Export as YAML", "YAML File (*.yaml)|*.yaml", "Yaml", entry.Filename);
            if (!sfd.ShowDialog())
                return;

            string path = sfd.FileName;
            Exception error = null;

            FrostyTaskWindow.Show("Exporting YAML", entry.Filename, (task) =>
            {
                try
                {
                    YamlExporter.Export(entry, path);
                }
                catch (Exception e)
                {
                    error = e;
                }
            });

            if (error == null)
                App.Logger.Log("Exported {0} to {1}", entry.Name, path);
            else
                App.Logger.LogError("Failed to export {0}: {1}", entry.Name, error.Message);
        });
    }
}

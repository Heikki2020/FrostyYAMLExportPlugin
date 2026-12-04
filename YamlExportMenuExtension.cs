using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Windows;
using FrostySdk.Managers;
using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Media;

namespace YamlExportPlugin
{
    public class YamlExportMenuExtension : MenuExtension
    {
        public override string TopLevelMenuName => "Tools";
        public override string SubLevelMenuName => null;
        public override string MenuItemName => "Export EBX to YAML";
        public override ImageSource Icon => null;

        public override RelayCommand MenuItemClicked => new RelayCommand((o) =>
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() != DialogResult.OK)
                    return;

                string outDir = fbd.SelectedPath;
                int failed = 0;

                FrostyTaskWindow.Show("Exporting EBX", "", (task) =>
                {
                    uint totalCount = App.AssetManager.GetEbxCount();
                    uint idx = 0;

                    foreach (EbxAssetEntry entry in App.AssetManager.EnumerateEbx())
                    {
                        task.Update(entry.Name, (idx++ / (double)totalCount) * 100.0d);

                        try
                        {
                            string fullPath = Path.Combine(outDir, entry.Path);
                            string filename = string.Concat(entry.Filename.Split(Path.GetInvalidFileNameChars())) + ".yaml";
                            string filePath = Path.Combine(fullPath, filename);

                            // existing files are skipped, so an interrupted export can be resumed
                            if (File.Exists(filePath))
                                continue;

                            Directory.CreateDirectory(fullPath);
                            YamlExporter.Export(entry, filePath);
                        }
                        catch (Exception e)
                        {
                            failed++;
                            App.Logger.Log("Failed to export {0}: {1}", entry.Name, e.Message);
                        }
                    }
                });

                FrostyMessageBox.Show("Exported EBX to " + outDir + (failed > 0 ? "\n\n" + failed + " assets failed. See the log." : ""), "Frosty Editor");
            }
        });
    }
}

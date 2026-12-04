using Frosty.Core;
using FrostySdk.IO;
using FrostySdk.Managers;
using System.IO;
using YamlExportPlugin.IO;

namespace YamlExportPlugin
{
    internal static class YamlExporter
    {
        public static void Export(EbxAssetEntry entry, string path)
        {
            EbxAsset asset = App.AssetManager.GetEbx(entry);
            int tabSize = Config.Get<int>("ExportTabSize", 2);

            // build in memory first, so a failed export never leaves a partial file behind
            using (MemoryStream ms = new MemoryStream())
            {
                using (EbxYamlWriter writer = new EbxYamlWriter(asset, ms, App.AssetManager, tabSize, inLeaveStreamOpen: true))
                    writer.WriteObjects();

                File.WriteAllBytes(path, ms.ToArray());
            }
        }
    }
}

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SysTimeExplorer
{
    public class FileService
    {
        public async Task GetRecentFilesAsync(string directoryPath, IProgress<string> progress)
        {
            if (string.IsNullOrEmpty(directoryPath) || !Directory.Exists(directoryPath)) return;

            int currentYear = DateTime.Now.Year;

            await Task.Run(() =>
            {
                var files = Directory.EnumerateFiles(directoryPath)
                    .Select(path => new FileInfo(path))
                    .Where(info => info.CreationTime.Year == currentYear);

                foreach (var file in files)
                {
                    progress.Report($"{file.Name} | {file.CreationTime}");
                }
            });
        }
    }
}
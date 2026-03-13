using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace SysTimeExplorer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            _ = ExecuteTaskDemosAsync();
        }

        private async Task ExecuteTaskDemosAsync()
        {
            Task task1 = new Task(() => Dispatcher.Invoke(() => Title = $"Start Method: {DateTime.Now}"));
            task1.Start();

            _ = Task.Factory.StartNew(() =>
            {
                string msg = $"Factory: {DateTime.Now}";
                System.Diagnostics.Debug.WriteLine(msg);
            });

            await Task.Run(() =>
            {
                string msg = $"Task.Run: {DateTime.Now}";
                System.Diagnostics.Debug.WriteLine(msg);
            });

            await DisplayDateTimeAsync();
            await GetDateTimeValueAsync();
        }

        private async Task DisplayDateTimeAsync()
        {
            await Task.Delay(100);
            System.Diagnostics.Debug.WriteLine($"Task 2.1 Display: {DateTime.Now}");
        }

        private async Task<string> GetDateTimeValueAsync()
        {
            await Task.Delay(100);
            return DateTime.Now.ToString();
        }

        private async void OnScanFolderClick(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();

            if (dialog.ShowDialog() == true)
            {
                FilesListBox.Items.Clear();
                string path = dialog.FolderName;

                var progress = new Progress<string>(fileInfo =>
                {
                    FilesListBox.Items.Add(fileInfo);
                });

                await RunFileScanAsync(path, progress).ContinueWith(t =>
                {
                    MessageBox.Show("Files defined", "Notification");
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
        }

        private async Task RunFileScanAsync(string path, IProgress<string> progress)
        {
            if (string.IsNullOrEmpty(path)) return;

            int currentYear = DateTime.Now.Year;

            await Task.Run(() =>
            {
                var files = Directory.EnumerateFiles(path)
                    .Select(f => new FileInfo(f))
                    .Where(fi => fi.CreationTime.Year == currentYear);

                foreach (var file in files)
                {
                    progress.Report($"{file.Name} | Created: {file.CreationTime}");
                }
            });
        }
    }
}
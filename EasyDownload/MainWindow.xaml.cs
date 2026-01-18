using EasyDownload.Services;
using EasyDownload.ViewModels;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace EasyDownload
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm = new MainViewModel();
        private CancellationTokenSource _cts;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _vm;
        }

        private async void PickExcel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Multiselect = false
            };

            var ok = dlg.ShowDialog(this);
            if (ok != true)
                return;

            _vm.ExcelPath = dlg.FileName;

            try
            {
                _vm.SetBusy(true, "Loading excel");
                _vm.Rows.Clear();

                var rows = await Task.Run(() => ExcelLoader.Load(_vm.ExcelPath));
                foreach (var r in rows)
                    _vm.Rows.Add(r);

                _vm.FooterText = $"Loaded {_vm.Rows.Count} rows";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Failed to load excel. " + ex.Message);
            }
            finally
            {
                _vm.SetBusy(false, "");
            }
        }

        private void PickFolder_Click(object sender, RoutedEventArgs e)
        {
            using var dlg = new System.Windows.Forms.FolderBrowserDialog();
            dlg.Description = "Select download folder";

            var result = dlg.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                _vm.DownloadFolder = dlg.SelectedPath;
            }
        }

        private async void Start_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _vm.SetBusy(true, "Preparing download");

                if (_vm.Rows.Count == 0)
                {
                    System.Windows.MessageBox.Show("Load an Excel first");
                    return;
                }

                if (string.IsNullOrWhiteSpace(_vm.DownloadFolder) || !Directory.Exists(_vm.DownloadFolder))
                {
                    System.Windows.MessageBox.Show("Pick a download folder");
                    return;
                }

                _cts?.Cancel();
                _cts = new CancellationTokenSource();

                _vm.OverallPercent = 0;
                _vm.OverallText = "";
                _vm.FooterText = "";

                int okCount = 0;
                int failCount = 0;
                int total = _vm.Rows.Count;

                for (int i = 0; i < total; i++)
                {
                    _vm.BusyText = $"Downloading {i + 1} of {total}";

                    var row = _vm.Rows[i];
                    if (_cts.IsCancellationRequested)
                        break;

                    if (string.IsNullOrWhiteSpace(row.Url))
                    {
                        row.Status = "Skipped empty url";
                        failCount++;
                        UpdateOverall(i + 1, total);
                        continue;
                    }

                    try
                    {
                        row.Status = "Downloading";

                        var finalPath = FileNameUtil.BuildUniquePdfPath(_vm.DownloadFolder, row.FileName);
                        await FileDownloader.DownloadAsync(row.Url, finalPath, _cts.Token);

                        row.Status = "Done";
                        okCount++;
                    }
                    catch (OperationCanceledException)
                    {
                        row.Status = "Canceled";
                        break;
                    }
                    catch (Exception ex)
                    {
                        row.Status = "Failed";
                        row.Error = ex.Message;
                        failCount++;
                    }

                    UpdateOverall(i + 1, total);
                }

                _vm.FooterText = $"Done. Success {okCount}. Failed {failCount}.";
            }
            finally
            {
                _vm.SetBusy(false, "");
            }
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
        }

        private void UpdateOverall(int done, int total)
        {
            _vm.OverallPercent = total == 0 ? 0 : (done * 100.0) / total;
            _vm.OverallText = $"{done}/{total}";
        }
    }
}

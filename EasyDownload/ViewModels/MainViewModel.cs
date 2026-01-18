using EasyDownload.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace EasyDownload.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DownloadRow> Rows { get; } = new();

        private string _excelPath = "";
        public string ExcelPath
        {
            get => _excelPath;
            set { _excelPath = value; OnPropertyChanged(nameof(ExcelPath)); }
        }

        private string _downloadFolder = "";
        public string DownloadFolder
        {
            get => _downloadFolder;
            set { _downloadFolder = value; OnPropertyChanged(nameof(DownloadFolder)); }
        }

        private double _overallPercent;
        public double OverallPercent
        {
            get => _overallPercent;
            set { _overallPercent = value; OnPropertyChanged(nameof(OverallPercent)); }
        }

        private string _overallText = "";
        public string OverallText
        {
            get => _overallText;
            set { _overallText = value; OnPropertyChanged(nameof(OverallText)); }
        }

        private string _footerText = "";
        public string FooterText
        {
            get => _footerText;
            set { _footerText = value; OnPropertyChanged(nameof(FooterText)); }
        }

        private string _busyText = "";
        public string BusyText
        {
            get => _busyText;
            set { _busyText = value; OnPropertyChanged(nameof(BusyText)); }
        }

        private Visibility _isBusyVisible = Visibility.Collapsed;
        public Visibility IsBusyVisible
        {
            get => _isBusyVisible;
            set { _isBusyVisible = value; OnPropertyChanged(nameof(IsBusyVisible)); }
        }

        public void SetBusy(bool busy, string text)
        {
            BusyText = text ?? "";
            IsBusyVisible = busy ? Visibility.Visible : Visibility.Collapsed;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string prop) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}

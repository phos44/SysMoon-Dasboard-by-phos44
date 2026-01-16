using System;

namespace SysMonDashboard.Models
{
    /// Модель системной информации
    public class SystemInfo : NotifyPropertyChanged
    {
        private string _computerName = string.Empty;
        private string _userName = string.Empty;
        private string _osVersion = string.Empty;
        private DateTime _lastUpdate = DateTime.Now;

        public string ComputerName
        {
            get => _computerName;
            set => SetProperty(ref _computerName, value);
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string OsVersion
        {
            get => _osVersion;
            set => SetProperty(ref _osVersion, value);
        }

        public DateTime LastUpdate
        {
            get => _lastUpdate;
            set => SetProperty(ref _lastUpdate, value);
        }
    }
}


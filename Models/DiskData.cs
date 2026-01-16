using System.Collections.ObjectModel;

namespace SysMonDashboard.Models
{
    /// Модель данных диска
    public class DiskData : NotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _label = string.Empty;
        private double _freeSpaceGB;
        private double _totalGB;
        private double _percentage;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Label
        {
            get => _label;
            set => SetProperty(ref _label, value);
        }

        public double FreeSpaceGB
        {
            get => _freeSpaceGB;
            set
            {
                if (SetProperty(ref _freeSpaceGB, value))
                {
                    CalculatePercentage();
                }
            }
        }

        public double TotalSpaceGB
        {
            get => _totalGB;
            set
            {
                if (SetProperty(ref _totalGB, value))
                {
                    CalculatePercentage();
                }
            }
        }

        public double Percentage
        {
            get => _percentage;
            private set
            {
                if (SetProperty(ref _percentage, value))
                {
                    OnPropertyChanged(nameof(ProgressColor));
                    OnPropertyChanged(nameof(UsedSpaceGB));
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        public double UsedSpaceGB => _totalGB - _freeSpaceGB;

        public string DisplayText => $"Свободно: {_freeSpaceGB:F1} ГБ из {_totalGB:F1} ГБ";

        public string ProgressColor => _percentage > 85 ? "#F44336" : "#4CAF50";

        private void CalculatePercentage()
        {
            if (_totalGB > 0)
            {
                Percentage = ((_totalGB - _freeSpaceGB) / _totalGB) * 100;
            }
            else
            {
                Percentage = 0;
            }
        }
    }

    /// Коллекция дисков
    public class DiskDataCollection : ObservableCollection<DiskData>
    {
    }
}


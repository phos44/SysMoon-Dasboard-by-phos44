using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;

namespace SysMonDashboard.Models
{
    /// Модель данных RAM
    public class RamData : NotifyPropertyChanged
    {
        private double _usedGB;
        private double _totalGB;
        private double _percentage;
        private readonly ObservableCollection<ISeries> _series;

        public RamData()
        {
            _series = new ObservableCollection<ISeries>
            {
                new PieSeries<double>
                {
                    Values = new ObservableCollection<double> { 0 },
                    InnerRadius = 60
                },
                new PieSeries<double>
                {
                    Values = new ObservableCollection<double> { 100 },
                    InnerRadius = 60
                }
            };
        }

        public double UsedGB
        {
            get => _usedGB;
            set
            {
                if (SetProperty(ref _usedGB, value))
                {
                    CalculatePercentage();
                }
            }
        }

        public double TotalGB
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
                    OnPropertyChanged(nameof(RemainingPercentage));
                    UpdateSeries();
                }
            }
        }

        public double RemainingPercentage => 100 - _percentage;

        public ObservableCollection<ISeries> Series => _series;

        public string DisplayText => $"{_usedGB:F1} ГБ / {_totalGB:F1} ГБ";

        private void UpdateSeries()
        {
            if (_series.Count >= 2)
            {
                if (_series[0] is PieSeries<double> usedSeries && usedSeries.Values is ObservableCollection<double> usedValues)
                {
                    usedValues.Clear();
                    usedValues.Add(_percentage);
                }
                if (_series[1] is PieSeries<double> remainingSeries && remainingSeries.Values is ObservableCollection<double> remainingValues)
                {
                    remainingValues.Clear();
                    remainingValues.Add(RemainingPercentage);
                }
            }
        }

        private void CalculatePercentage()
        {
            if (_totalGB > 0)
            {
                Percentage = (_usedGB / _totalGB) * 100;
            }
            else
            {
                Percentage = 0;
            }
            OnPropertyChanged(nameof(DisplayText));
        }
    }
}

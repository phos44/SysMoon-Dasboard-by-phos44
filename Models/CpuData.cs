using System;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;

namespace SysMonDashboard.Models
{
    public class CpuData : NotifyPropertyChanged
    {
        private double _currentUsage;
        private readonly ObservableCollection<ISeries> _series;
        private readonly ObservableCollection<double> _values;
        private readonly DateTime[] _labels;

        public CpuData()
        {
            _values = new ObservableCollection<double>();
            _labels = new DateTime[60];
            _series = new ObservableCollection<ISeries>
            {
                new LineSeries<double>
                {
                    Values = _values,
                    GeometrySize = 0,
                    Fill = null,
                    LineSmoothness = 0.5
                }
            };
        }

        public double CurrentUsage
        {
            get => _currentUsage;
            set
            {
                if (SetProperty(ref _currentUsage, value))
                {
                    OnPropertyChanged(nameof(UsageColor));
                }
            }
        }

        public ObservableCollection<ISeries> Series => _series;

        public string UsageColor
        {
            get
            {
                if (_currentUsage < 50) return "#4CAF50"; // Зеленый
                if (_currentUsage < 80) return "#FFC107"; // Желтый
                return "#F44336"; // Красный
            }
        }

        /// Добавляет новое значение в историю (максимум 60 точек)
        public void AddValue(double value, DateTime timestamp)
        {
            _values.Add(value);
            
            // Ограничиваем до 60 точек
            if (_values.Count > 60)
            {
                _values.RemoveAt(0);
            }

            // Обновляем метки времени
            for (int i = 0; i < _values.Count; i++)
            {
                _labels[i] = timestamp.AddSeconds(-(_values.Count - i));
            }
        }

        /// Очистка истории данных
        public void Clear()
        {
            _values.Clear();
        }
    }
}


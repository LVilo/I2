using Models;
using ReactiveUI;
using ReactiveUI.Primitives;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;

namespace DialogViewModels
{
    public class EditViewModel : DialogViewModel
    {
        public List<Calibrate> Parameters1 { get; set; } = new List<Calibrate>();

        private bool Flag { get; set; } = true;
        private ObservableCollection<string> _Points;
        public ObservableCollection<string> Points
        {
            get => _Points;
            set
            {
                this.RaiseAndSetIfChanged(ref _Points, value);
            }
        }
        private string _SelectedPoints;
        public string SelectedPoints
        {
            get => _SelectedPoints;
            set
            {
                this.RaiseAndSetIfChanged(ref _SelectedPoints, value);
            }
        }
        private double step;
        private string _Step;
        public string Step
        {
            get => _Step;
            set
            {
                step = Convert.ToDouble(value);
                double[] points = Getpoints(SelectedPoints);
                double difference = points[1] - points[0];
                int countpoints = (int)(difference / step);
                if (Flag) { Flag = false; CountPoints = countpoints.ToString(); }
                this.RaiseAndSetIfChanged(ref _Step, value);
                Flag = true;
            }
        }
        private int countPoints;
        private string _CountPoints;
        public string CountPoints
        {
            get => _CountPoints;
            set
            {
                countPoints = Convert.ToInt32(value);
                double[] points = Getpoints(SelectedPoints);
                double difference = points[1] - points[0];
                double step = Math.Round(difference / countPoints, 4);
                if (Flag) { Flag = false; Step = step.ToString(); }
                this.RaiseAndSetIfChanged(ref _CountPoints, value);
                Flag = true;
            }
        }
        public EditViewModel(List<Calibrate> parameters)
        {
            Parameters1 = parameters;
            Points = Getpoints(Parameters1);
            SelectedPoints = Points.First();

        }
        public ObservableCollection<string> Getpoints(List<Calibrate> parameters)
        {
            List<Calibrate> list = parameters.ToList();
            ObservableCollection<string> Points = new ObservableCollection<string>();
            int count = list.Count;
            for (var i = 0; i < count - 1; i++)
            {
                Points.Add($"{list[0].Freq} - {list[1].Freq}");
                list.RemoveAt(0);
            }
            return Points;
        }
        public double[] Getpoints(string points)
        {
            string[] text = points.Replace(" ", "").Split('-');
            double d1 = Convert.ToDouble(text[0]);
            double d2 = Convert.ToDouble(text[1]);
            return [d1, d2];
        }
        protected override async Task<bool> MethodAfterClickConfirm()
        {
            try
            {
                double[] points = Getpoints(SelectedPoints);
                int index = Parameters1.FindIndex(f => f.Freq == points[0]);
                double dbm1 = Parameters1[index].Amplitude;
                double dbm2 = Parameters1[index + 1].Amplitude;
                double dbmStep = (dbm2 - dbm1) / countPoints;

                List<Calibrate> calibrates = new List<Calibrate>();

                // Вычисляем количество шагов (можно взять countPoints, если оно соответствует)
                //int steps = (int)Math.Round((points[1] - points[0]) / step);

                // Цикл по целочисленному счётчику
                for (int i = 1; i <= countPoints-1; i++) // Если нужно включить конечную точку points[1], иначе i < steps
                {
                    double f = points[0] + i * step;          // вычисляем частоту
                    double amp = dbm1 + i * dbmStep;          // вычисляем амплитуду

                    // Округляем до 6 знаков, чтобы убрать мусор
                    f = Math.Round(f, 6);
                    amp = Math.Round(amp, 6);

                    calibrates.Add(new Calibrate { Freq = f, Amplitude = amp });
                }

                Parameters1.InsertRange(index + 1, calibrates);
            }
            catch (Exception ex)
            {
                LogerViewModel.Instance.Write(ex.Message);
            }
            return true;
        }
    }
}

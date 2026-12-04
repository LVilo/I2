using I2_TIK.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WPF;
using LSI_CS_Controls.Production;
using Models;
using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using Service;
using SkiaSharp;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reactive.Linq;
using System.Text.Json;
using System.Xml.Linq;
using ViewModels;

namespace I2_TIK.ViewModels
{
    public class LiveChartViewModel : ViewModelBase
    {
        private static string Path = $"C:\\Users\\{Environment.UserName}\\AppData\\Roaming\\{nameof(I2_TIK)}\\Files";
        public ReactiveCommand<RxVoid,RxVoid> OpenParametersCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> StartCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> StopCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> TestCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> EditCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> LoadFileCommand { get; set; }
        public ReactiveCommand<RxVoid,RxVoid> SaveFileCommand { get; set; }

        private const double GeometrySize = 0;
        private const float StrokeSize = 2;
        private ObservableCollection<ISeries> _series;
        public ObservableCollection<ISeries> Series
        {
            get => _series;
            set => this.RaiseAndSetIfChanged(ref _series, value);
        }

        // Коллекция для первой линии
        private ObservableCollection<double> _valuesLine1 = new();
        public ObservableCollection<double> ValuesLine1
        {
            get => _valuesLine1;
            set => this.RaiseAndSetIfChanged(ref _valuesLine1, value);
        }

        private ObservableCollection<double> _valuesLine2 = new();
        public ObservableCollection<double> ValuesLine2
        {
            get => _valuesLine2;
            set => this.RaiseAndSetIfChanged(ref _valuesLine2, value);
        }
        private ObservableCollection<double> _valuesLine3 = new();
        public ObservableCollection<double> ValuesLine3
        {
            get => _valuesLine3;
            set => this.RaiseAndSetIfChanged(ref _valuesLine3, value);
        }
        private ObservableCollection<double> _valuesLine4 = new();
        public ObservableCollection<double> ValuesLine4
        {
            get => _valuesLine4;
            set => this.RaiseAndSetIfChanged(ref _valuesLine4, value);
        }
        private ObservableCollection<double> _valuesLine5 = new();
        public ObservableCollection<double> ValuesLine5
        {
            get => _valuesLine5;
            set => this.RaiseAndSetIfChanged(ref _valuesLine5, value);
        }
        private List<string> _labels = new List<string>();
        public List<string> Labels
        {
            get => _labels;
            set => this.RaiseAndSetIfChanged(ref _labels, value);
        }

        public static double Amplitude  { get ; set ; } = -36d;

        public static double StartingFreq {get ; set ; } = 1d;
        public static double EndingFreq { get;   set; } = 100d;
        public static double Step { get;set ;} = 1d;
        public static double V_0 { get; set; } = DevicesViewModel.PW1.PW.V0_RMS * 2 * Math.Sqrt(2);
        public static int Delay { get; set; } = 500;
        public static TimeSpan Time { get; set; }

        private bool _IsCalibrateFile = false;
        public bool IsCalibrateFile
        { 
            get=> _IsCalibrateFile;
            set { this.RaiseAndSetIfChanged(ref _IsCalibrateFile, value); }
        }
        
        private string _RemainingTime;
        public string RemainingTime
        {
            get => _RemainingTime;
            set => this.RaiseAndSetIfChanged(ref _RemainingTime, value);
        }
        private bool Flag { get; set; }
        private bool _Enabled = true;
        public bool Enabled
        {
            get=>_Enabled;
            set=> this.RaiseAndSetIfChanged(ref _Enabled,value);
        }


        
        private double V { get; set; } = 0d;
        public List<Calibrate> Parameters { get; set; } = new List<Calibrate>();
        private string _FileName;
        public string FileName
        {
            get => _FileName;
            set => this.RaiseAndSetIfChanged(ref _FileName, value);
        }
        public LiveChartViewModel()
        {
            var canWhenEnabled = this.WhenAnyValue(x => x.Enabled);

            // Enabled || IsCalibrateFile
            var canWhenEnabledOrCalibrate = Observable.CombineLatest(
    this.WhenAnyValue(x => x.Enabled),
    this.WhenAnyValue(x => x.IsCalibrateFile),
    (enabled, calibrate) => enabled || calibrate);
            ConfigStorage.Load();

            OpenParametersCommand = ReactiveCommand.CreateFromTask(OpenParameters, canWhenEnabled);
            StartCommand = ReactiveCommand.CreateFromTask(Start, canWhenEnabled);
            EditCommand = ReactiveCommand.CreateFromTask(Edit, canWhenEnabled);
            LoadFileCommand = ReactiveCommand.CreateFromTask(LoadFile, canWhenEnabled);
            TestCommand = ReactiveCommand.CreateFromTask(Test, canWhenEnabledOrCalibrate);
            SaveFileCommand = ReactiveCommand.CreateFromTask(SaveFile, canWhenEnabledOrCalibrate);
            StopCommand = ReactiveCommand.CreateFromTask(Stop, Observable.Return(true));

            Series = new ObservableCollection<ISeries>
            {
                new XamlLineSeries<double>
                {
                    Name = "dBm",
                    SeriesName = "dBm",
                    Values = ValuesLine1, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Yellow },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW1_dBm",
                    SeriesName = "PW1_dBm",
                    Values = ValuesLine2, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Red },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_dBm",
                    SeriesName = "PW2_dBm",
                    Values = ValuesLine3, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Purple },
                },

                new XamlLineSeries<double>
                {
                    Name = "PW1_V_RMS",
                    SeriesName = "PW1_V_RMS",
                    Values = ValuesLine4, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 1,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Green },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_V_RMS",
                    SeriesName = "PW2_V_RMS",
                    Values = ValuesLine5, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 1,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.DarkGreen },
                },
            };
            Flag = true;
            double freq = StartingFreq;
            while (Flag)
            {
                AddDataPoint(freq, Amplitude);
                if (freq == EndingFreq) Flag = false;
                freq = freq + Step >= EndingFreq ? EndingFreq : freq + Step;
            }

            Time = TimeSpan.FromSeconds(((EndingFreq - StartingFreq) / Step + 1d) * (Delay * 2d / 1000d));
            UpdateTime();
        }
        public void UpdateTime()
        {
            RemainingTime = $"{(int)Time.TotalHours:00}ч:{Time.Minutes:00}м:{Time.Seconds:00}с";
        }
        // Метод для добавления новой точки в ОБЕ линии одновременно
        public void AddDataPoint(double freq, double dbm, double dbm1 = 0d, double dbm2 = 0d)
        {
            Labels.Add(freq.ToString("F3"));
            ValuesLine1.Add(dbm);
            ValuesLine2.Add(dbm1);
            ValuesLine3.Add(dbm2);
            ValuesLine4.Add(Devices.PW1.V0_RMS* Math.Pow(10,dbm1 / 20d));
            ValuesLine5.Add(Devices.PW2.V0_RMS * Math.Pow(10, dbm2 / 20d));
            Parameters.Add(new Calibrate { Freq = freq, Amplitude = dbm});
        }
        public void ResetPoint()
        {
            Labels.Clear();
            ValuesLine1.Clear();
            ValuesLine2.Clear();
            ValuesLine3.Clear();
            ValuesLine4.Clear();
            ValuesLine5.Clear();
            Parameters.Clear();
        }
        public async Task OpenParameters()
        {
            try
            {
                if (Flag) return;
                await Dialog.ShowParameters();
                Flag = true;
                double freq = StartingFreq;
                while (Flag)
                {
                    AddDataPoint(freq, Amplitude);
                    if (freq == EndingFreq) Flag = false;
                    freq = freq + Step >= EndingFreq ? EndingFreq : freq + Step;
                }
                UpdateTime();
            }
            catch (TaskCanceledException ex){ }
            catch (Exception ex){ Dialog.ShowMessage(ex.Message); }
        }
        public async Task Start()
        {
            try
            {
                if (await Devices.sg.IsOpened() is false) throw new Exception("Генератор не подключен");
                if (await Devices.Fan.IsOpened() is false) throw new Exception("Усилитель не подключен");
                if (await DevicesViewModel.PW1.PW.IsOpened() is false) throw new Exception("Измеритель мощности 1 не подключен");
                if (await DevicesViewModel.PW2.PW.IsOpened() is false) throw new Exception("Измеритель мощности 2 не подключен");
                //await Dialog.ShowSaveFile($"n_{DateTime.Now:dd.MM.yy_HH:mm:ss}.csv");
                //Parameters = new List<Calibrate>();
                NewLiveChart(new List<Calibrate>());
                Flag = true;
                Enabled = false;
                double freq = StartingFreq;
                Devices.sg.VISA_USER_Set_Amplitude(-40);
                Devices.sg.VISA_USER_Set_RF_En(true);
                Devices.Fan.SetModeOutput(true);

                while (Flag)
                {
                    await Calibrate(freq);
                    Time = Time - TimeSpan.FromSeconds(Delay * 2 / 1000);
                    UpdateTime();
                    if (freq == EndingFreq) Flag = false;
                    freq = freq + Step >= EndingFreq ? EndingFreq : freq + Step;
                }
                await SaveFile();
                //NewLiveChart(Parameters);
            }
            catch (TaskCanceledException ex) { }
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
            finally { if (await Devices.sg.IsOpened() is true)  Devices.sg.VISA_USER_Set_RF_En(false); Devices.Fan.SetModeOutput(false); Flag = false; Enabled = true; }
        }
        public async Task Calibrate(double freq)
        {
            Devices.sg.VISA_USER_Set_Freq(freq);
            DevicesViewModel.PW1.PW.Set_Freq(freq);
            DevicesViewModel.PW2.PW.Set_Freq(freq);

            GetValues(DevicesViewModel.PW1.PW, out double dBm1);
            double a =  Devices.sg.VISA_USER_Get_Amplitude_Value();
            double setdbm = a + (Amplitude - dBm1);
            Devices.sg.VISA_USER_Set_Amplitude(setdbm);
            for (int i = 0; i < 30; i++)
            {
                if (Flag is false) return;
                Devices.sg.VISA_USER_Set_Amplitude(Math.Round(setdbm,4));
                await Task.Delay(Delay);
                GetValues(DevicesViewModel.PW1.PW, out dBm1);
                GetValues(DevicesViewModel.PW2.PW, out double dBm2);
                if (Math.Abs(Amplitude - dBm1) <= 0.2)
                {
                    AddDataPoint(freq, setdbm, dBm1, dBm2);
                    return;
                }
                setdbm = setdbm + (Amplitude - dBm1);
            }
        }
        public async Task Stop()
        {
            Flag = false;
            Time = TimeSpan.FromSeconds(0);
        }
        private void GetValues(LSI_PowerMeter pw,out double dBm)
        {
            dBm = pw.Get_dBm();
        }
        public async Task Test()
        {
            try
            {
                if (await Devices.sg.IsOpened() is false) throw new Exception("Генератор не подключен");
                if (await Devices.Fan.IsOpened() is false) throw new Exception("Усилитель не подключен");
                if (await DevicesViewModel.PW1.PW.IsOpened() is false) throw new Exception("Измеритель мощности 1 не подключен");
                if (await DevicesViewModel.PW2.PW.IsOpened() is false) throw new Exception("Измеритель мощности 2 не подключен");
                Time = TimeSpan.FromSeconds(Parameters.Count * (Delay / 1000));
                List<Calibrate> test = new List<Calibrate>();
                test.AddRange(Parameters);
                //Parameters = await GetObjectCSV();
                //ResetPoint();
                Flag = true;
                Enabled = false;
                Devices.sg.VISA_USER_Set_RF_En(true);
                Devices.Fan.SetModeOutput(true);
                NewLiveChart(new List<Calibrate>());

                foreach (var item in test)
                {
                    if (Flag is false) return;
                    Devices.sg.VISA_USER_Set_Freq(item.Freq);
                    Devices.sg.VISA_USER_Set_Amplitude(item.Amplitude);
                    
                    DevicesViewModel.PW1.PW.Set_Freq(item.Freq);
                    DevicesViewModel.PW2.PW.Set_Freq(item.Freq);
                    await Task.Delay(Delay);
                    Time = Time - TimeSpan.FromSeconds(Delay / 1000);
                    UpdateTime();
                    GetValues(DevicesViewModel.PW1.PW, out double dbm);
                    GetValues(DevicesViewModel.PW2.PW, out double dbm2);
                    //V = Math.Round(V_0 * Math.Pow(10, dbm / 20.0),6);
                    //await LogerViewModel.Instance.Write($"{V}");
                    //DevicesViewModel.PW1.PW.Set_Unit(1);
                    //string result = DevicesViewModel.PW1.PW.Get_Power_Average();
                    //LogerViewModel.Instance.Write($"{result}");
                    AddDataPoint(item.Freq, item.Amplitude, dbm, dbm2);
                }
            }
            catch (TaskCanceledException ex) { }
            catch (Exception ex) { await Dialog.ShowMessage(ex.Message); }
            finally { Devices.sg.VISA_USER_Set_RF_En(false); Devices.Fan.SetModeOutput(false); Flag = false; Enabled = true; }
        }
        private async Task<List<Calibrate>> GetObjectCSV()
        {
            string? data = null;
            data = await Dialog.ShowReadFile(); 
            if (string.IsNullOrEmpty(data))
            {
                throw new Exception("Файл пуст");
            }
            string[] lines = data.Split("\r\n");
            if (lines.Last() is "") lines = lines.Where(x => x != "").ToArray();
            if (lines.First().Count(c=>c is ';') is not 1)
            {
                throw new Exception("Неправильный формат файла");
            }
            List<Calibrate> param = new List<Calibrate>();
            foreach(string line in lines)
            {
                string[] items = line.Replace(" ","").Split(';');
                try
                {
                    param.Add(new Calibrate
                    {
                        Freq = Convert.ToDouble(items[0]),
                        Amplitude =  Convert.ToDouble(items[1])
                    });
                }
                catch (Exception ex){ throw new Exception("Неправильный формат файла"); }
            }
            return param;
        }
        private string? GetDataCSV()
        {
            string? data = ""; 
            foreach(var item in Parameters)
            {
                data += $"{item.Freq};{item.Amplitude}\r\n";
            }
            return data;
        }
        //private string? GetDataJson()
        //{
        //    return JsonSerializer.Serialize(Parameters, new JsonSerializerOptions
        //    {
        //        WriteIndented = true
        //    });
        //}
        //private async Task SaveFile()
        //{
        //    if (!Directory.Exists(Path))
        //    {
        //        Directory.CreateDirectory(Path);
        //    }
        //    string name = Path + $"\\A__{Amplitude}dBm_F__{StartingFreq}MHz_{EndingFreq}MHz_{DateTime.Now:HH:mm:ss}.json";

        //    var data = Parameters;

        //    var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        //    {
        //        WriteIndented = true
        //    });
        //    if (!File.Exists(name))
        //    {
        //        File.WriteAllText(name, json);
        //    }
        //}
        private void NewLiveChart(List<Calibrate> calibrates)
        {
            ResetPoint();
            calibrates.ForEach(f => AddDataPoint(f.Freq, f.Amplitude));
            Series = new ObservableCollection<ISeries>
           {
                new XamlLineSeries<double>
                {
                    Name = "dBm",
                    SeriesName = "dBm",
                    Values = ValuesLine1, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Yellow },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW1_dBm",
                    SeriesName = "PW1_dBm",
                    Values = ValuesLine2, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Red },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_dBm",
                    SeriesName = "PW2_dBm",
                    Values = ValuesLine3, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Purple },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW1_V_RMS",
                    SeriesName = "PW1_V_RMS",
                    Values = ValuesLine2, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 1,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Red },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_V_RMS",
                    SeriesName = "PW2_V_RMS",
                    Values = ValuesLine3, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 1,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = GeometrySize,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = StrokeSize,Color=SKColors.Purple },
                },
           };
        }
        private async Task LoadFile()
        {
            try
            {
                List<Calibrate> result = await GetObjectCSV();
                NewLiveChart(result);
            }
            catch (TaskCanceledException ex){ }
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
        }
        private async Task SaveFile()
        {
            try
            {
                string name = $"A__{Amplitude}dBm_F__{StartingFreq}MHz_{EndingFreq}MHz_{DateTime.Now:HH.mm.ss}.csv";
                string? data = GetDataCSV();
                await Dialog.ShowSaveFile(name, data);
            }
            catch (TaskCanceledException ex){}
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
        }
        private async Task Edit()
        {
            try
            {
                List<Calibrate> c = new List<Calibrate>();
                c.AddRange(Parameters);
                List<Calibrate> result = await Dialog.ShowEditLiveChart(c);
                NewLiveChart(result);
            }
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
        }
    }
}
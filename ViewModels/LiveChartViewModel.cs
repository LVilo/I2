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


        private IEnumerable<ISeries> _series;
        public IEnumerable<ISeries> Series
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

        private bool Flag { get; set; }
        private bool _Enabled = true;
        public bool Enabled
        {
            get=>_Enabled;
            set=> this.RaiseAndSetIfChanged(ref _Enabled,value);
        }


        public static double V_0 { get; set; } = 10.4d;
        public static int Delay { get; set; } = 500;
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

            ConfigStorage.Load();
            OpenParametersCommand = ReactiveCommand.CreateFromTask(OpenParameters);
            StartCommand = ReactiveCommand.CreateFromTask(Start);
            StopCommand = ReactiveCommand.CreateFromTask(Stop);
            TestCommand = ReactiveCommand.CreateFromTask(Test);
            EditCommand = ReactiveCommand.CreateFromTask(Edit);
            LoadFileCommand = ReactiveCommand.CreateFromTask(LoadFile);
            SaveFileCommand = ReactiveCommand.CreateFromTask(SaveFile);
            Series = new ISeries[]
            {
                new XamlLineSeries<double>
                {
                    Name = "dBm",
                    SeriesName = "dBm",
                    Values = ValuesLine1, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 0.1f,Color=SKColors.Yellow },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW1_dBm",
                    SeriesName = "PW1_dBm",
                    Values = ValuesLine2, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 0.1f,Color=SKColors.Red },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_dBm",
                    SeriesName = "PW2_dBm",
                    Values = ValuesLine3, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 0.1f,Color=SKColors.Purple },
                },
            };

            // (Опционально) начальные данные
            //AddDataPoint(1d, -45d);
            //AddDataPoint(1d, -40d);
            //AddDataPoint(2d, -35d);
            //AddDataPoint(3d, -30d);
            //AddDataPoint(4d, -25d);
            //AddDataPoint(5d, -20d);
            //AddDataPoint(6d, -15d);
            //AddDataPoint(7d, -10d);
            //AddDataPoint(8d, -5d);
            //AddDataPoint(9d, 0d);
            for (double f = 40; f < 60; f += 1d)
            {
                AddDataPoint(f, -20d);
            }

            //AddDataPoint(10d, 5d);
            //AddDataPoint(11d, 10d);
            //AddDataPoint(12d, 15d);
        }

        // Метод для добавления новой точки в ОБЕ линии одновременно
        public void AddDataPoint(double freq, double dbm, double dbm1 = 0d, double dbm2 = 0d)
        {
            Labels.Add(freq.ToString("F3"));
            ValuesLine1.Add(dbm);
            ValuesLine2.Add(dbm1);
            //ValuesLine3.Add(dbm2);
            Parameters.Add(new Calibrate { Freq = freq, Amplitude = Amplitude - dbm});
        }
        public void ResetPoint()
        {
            Labels.Clear();
            ValuesLine1.Clear();
            ValuesLine2.Clear();
            ValuesLine3.Clear();
            Parameters.Clear();
        }
        public async Task OpenParameters()
        {
            try
            {
                if (Flag) return;
                await Dialog.ShowParameters();
            }
            catch (TaskCanceledException ex){ }
            catch (Exception ex){ Dialog.ShowMessage(ex.Message); }
        }
        public async Task Start()
        {
            try
            {
                if (Devices.sg.IsOpened() is false) throw new Exception("Генератор не подключен");
                //if (await Devices.Fan.IsOpened() is false) throw new Exception("Усилитель не подключен");
                if (await DevicesViewModel.PW1.PW.IsOpened() is false) throw new Exception("Измеритель мощности 1 не подключен");
                //if (await DevicesViewModel.PW2.PW.IsOpened() is false) throw new Exception("Измеритель мощности 2 не подключен");
                //await Dialog.ShowSaveFile($"n_{DateTime.Now:dd.MM.yy_HH:mm:ss}.csv");
                //Parameters = new List<Calibrate>();
                NewLiveChart(new List<Calibrate>());
                Flag = true;
                Enabled = false;
                double freq = StartingFreq;
               await Devices.sg.VISA_USER_Set_Amplitude(-40);
                await Devices.sg.VISA_USER_Set_RF_En(true);
                //Devices.Fan.SetModeOutput(true);

                while (Flag)
                {
                    await Calibrate(freq);
                    if (freq == EndingFreq) Flag = false;
                    freq = freq + Step >= EndingFreq ? EndingFreq : freq + Step;
                }
                await SaveFile();
                //NewLiveChart(Parameters);
            }
            catch (TaskCanceledException ex) { }
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
            finally { await Devices.sg.VISA_USER_Set_RF_En(false); /*Devices.Fan.SetModeOutput(false);*/ Flag = false; Enabled = true; }
        }
        public async Task Calibrate(double freq)
        {
            await Devices.sg.VISA_USER_Set_Freq(freq);
            DevicesViewModel.PW1.PW.Set_Freq(freq);

            GetValues(DevicesViewModel.PW1.PW, out double dBm1);
            double a = await Devices.sg.VISA_USER_Get_Amplitude_Value();
            double setdbm = a + (Amplitude - dBm1);
            //Devices.sg.VISA_USER_Set_Amplitude(setdbm);
            for (int i = 0; i < 30; i++)
            {
               await Devices.sg.VISA_USER_Set_Amplitude(Math.Round(setdbm,4));
                await Task.Delay(Delay);
                GetValues(DevicesViewModel.PW1.PW, out dBm1);
                //GetValues(DevicesViewModel.PW2.PW, out double dBm2);
                if (Math.Abs(Amplitude - dBm1) <= 0.2)
                {
                    AddDataPoint(freq, setdbm, dBm1,0);
                    return;
                }
                setdbm = setdbm + (Amplitude - dBm1);
            }
        }
        public async Task Stop()
        {
            Flag = false;
        }
        private void GetValues(LSI_PowerMeter pw,out double dBm)
        {
            dBm = pw.Get_dBm();
        }
        public async Task Test()
        {
            try
            {
                if (Devices.sg.IsOpened() is false) throw new Exception("Генератор не подключен");
                //if (await Devices.Fan.IsOpened() is false) throw new Exception("Усилитель не подключен");
                if (await DevicesViewModel.PW1.PW.IsOpened() is false) throw new Exception("Измеритель мощности 1 не подключен");
                //if (await DevicesViewModel.PW2.PW.IsOpened() is false) throw new Exception("Измеритель мощности 2 не подключен");
                List<Calibrate> test = new List<Calibrate>();
                test.AddRange(Parameters);
                //Parameters = await GetObjectCSV();
                //ResetPoint();
                Flag = true;
                Enabled = false;
                await Devices.sg.VISA_USER_Set_RF_En(true);
                //Devices.Fan.SetModeOutput(true);
                NewLiveChart(new List<Calibrate>());

                foreach (var item in test)
                {
                    if (Flag is false) return;
                    await Devices.sg.VISA_USER_Set_Freq(item.Freq);
                   await Devices.sg.VISA_USER_Set_Amplitude(Amplitude - item.Amplitude);
                    
                    DevicesViewModel.PW1.PW.Set_Freq(item.Freq);
                    await Task.Delay(Delay);
                    GetValues(DevicesViewModel.PW1.PW, out double dbm);
                    //GetValues(DevicesViewModel.PW2.PW, out double dbm2);
                    //V = Math.Round(V_0 * Math.Pow(10, dbm / 20.0),6);
                    //await LogerViewModel.Instance.Write($"{V}");
                    //DevicesViewModel.PW1.PW.Set_Unit(1);
                    //string result = DevicesViewModel.PW1.PW.Get_Power_Average();
                    //LogerViewModel.Instance.Write($"{result}");
                    AddDataPoint(item.Freq, item.Amplitude, dbm, 0);
                }
            }
            catch (TaskCanceledException ex){ }
            catch (Exception ex) { Dialog.ShowMessage(ex.Message); }
            finally { await Devices.sg.VISA_USER_Set_RF_En(false); /*Devices.Fan.SetModeOutput(false);*/ Flag = false; Enabled = true; }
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
            Series = new ISeries[]
           {
                new XamlLineSeries<double>
                {
                    Name = "dBm",
                    SeriesName = "dBm",
                    Values = ValuesLine1, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 1,Color=SKColors.Yellow },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW1_dBm",
                    SeriesName = "PW1_dBm",
                    Values = ValuesLine2, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 1,Color=SKColors.Red },
                },
                new XamlLineSeries<double>
                {
                    Name = "PW2_dBm",
                    SeriesName = "PW2_dBm",
                    Values = ValuesLine3, // Ваша коллекция ChartValues<double>
                    ScalesYAt = 0,        // Привязка к первой оси Y (индекс 0)
                    Fill = null,          // Убираем заливку
                    GeometrySize = 5,
                    LineSmoothness = 0,
                    
                   
                    // Форматирование подписи в тултипе
                    Stroke = new SolidColorPaint { StrokeThickness = 1,Color=SKColors.Purple },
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
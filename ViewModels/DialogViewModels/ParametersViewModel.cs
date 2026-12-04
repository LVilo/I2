using I2_TIK.ViewModels;
using LSI_CS_Controls.Production;
using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;
using static OpenTK.Graphics.OpenGL.GL;

namespace DialogViewModels
{
    public class ParametersViewModel : DialogViewModel
    {
        private string _Amplitude = "-20";
        public string Amplitude
        {
            get => _Amplitude;
            set
            {
                this.RaiseAndSetIfChanged(ref _Amplitude, value);
                V = Math.Round(LiveChartViewModel.V_0 * Math.Pow(10, Convert.ToDouble(value) / 20.0), 6).ToString();
            }
        }
        private string _V = Math.Round(LiveChartViewModel.V_0 * Math.Pow(10, -20 / 20.0), 6).ToString();
        public string V
        {
            get => _V;
            set => this.RaiseAndSetIfChanged(ref _V, value);
        }
        private string _StartingFreq = LSI_SG_Base.MinFrequency.ToString();
        public string StartingFreq
        {
            get => _StartingFreq;
            set
            {
                if (Convert.ToDouble(value) < LSI_SG_Base.MinFrequency) value = LSI_SG_Base.MinFrequency.ToString();
                this.RaiseAndSetIfChanged(ref _StartingFreq, value);
                CalcTime();
            }
        }
        private string _EndingFreq = "100";
        public string EndingFreq
        {
            get => _EndingFreq;
            set
            {
                if (Convert.ToDouble(value) > LSI_SG_Base.MaxFrequency) value = LSI_SG_Base.MaxFrequency.ToString();
                this.RaiseAndSetIfChanged(ref _EndingFreq, value);
                CalcTime();
            }
        }
        private string _Step = "0,1";
        public string Step
        {
            get => _Step;
            set
            {
                if (Convert.ToDouble(value) is 0) value = value.Contains(',') ? value + '1' : value + ",1";
                else if (Convert.ToDouble(value) > Convert.ToDouble(StartingFreq) + Convert.ToDouble(EndingFreq)) value = (Convert.ToDouble(StartingFreq) + Convert.ToDouble(EndingFreq)).ToString();
                this.RaiseAndSetIfChanged(ref _Step, value);
                CalcTime();
            }
        }
        private TimeSpan Time;
        private string _TimeCalibrate;
        public string TimeCalibrate
        {
            get => _TimeCalibrate;
            set => this.RaiseAndSetIfChanged(ref _TimeCalibrate, value);
        }

        public ParametersViewModel()
        {
            Amplitude = LiveChartViewModel.Amplitude.ToString();
            StartingFreq = LiveChartViewModel.StartingFreq.ToString();
            EndingFreq = LiveChartViewModel.EndingFreq.ToString();
            Step = LiveChartViewModel.Step.ToString();
            CalcTime();
        }
        private void CalcTime()
        {
            double totalSeconds = ((Convert.ToDouble(EndingFreq) - Convert.ToDouble(StartingFreq)) / Convert.ToDouble(Step) + 1d) * (LiveChartViewModel.Delay * 2d / 1000d);
            Time = TimeSpan.FromSeconds(totalSeconds);
            TimeCalibrate = $"{(int)Time.TotalHours:00}ч:{Time.Minutes:00}м:{Time.Seconds:00}с";

        }
        protected override async Task<bool> MethodAfterClickConfirm()
        {
            LiveChartViewModel.Amplitude = Convert.ToDouble(Amplitude);
            LiveChartViewModel.StartingFreq = Convert.ToDouble(StartingFreq);
            LiveChartViewModel.EndingFreq = Convert.ToDouble(EndingFreq);
            LiveChartViewModel.Step = Convert.ToDouble(Step);
            LiveChartViewModel.Time = Time;
            return true;
        }
    }
}

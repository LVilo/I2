using I2_TIK.ViewModels;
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
        private string _StartingFreq = "0,1";
        public string StartingFreq
        {
            get=>_StartingFreq;
            set=>this.RaiseAndSetIfChanged(ref _StartingFreq,value);
        }
        private string _EndingFreq="100";
        public string EndingFreq
        {
            get => _EndingFreq;
            set => this.RaiseAndSetIfChanged(ref _EndingFreq, value);
        }
        private string _Step="0,1";
        public string Step
        {
            get => _Step;
            set => this.RaiseAndSetIfChanged(ref _Step, value);
        }
        public ParametersViewModel()
        {
            Amplitude = LiveChartViewModel.Amplitude.ToString();
            StartingFreq = LiveChartViewModel.StartingFreq.ToString();
            EndingFreq = LiveChartViewModel.EndingFreq.ToString();
            Step = LiveChartViewModel.Step.ToString();
        }
        protected override bool MethodAfterClickConfirm()
        {
            LiveChartViewModel.Amplitude = Convert.ToDouble(Amplitude);
            LiveChartViewModel.StartingFreq = Convert.ToDouble(StartingFreq);
            LiveChartViewModel.EndingFreq = Convert.ToDouble(EndingFreq);
            LiveChartViewModel.Step = Convert.ToDouble(Step);
            return true;
        }
    }
}

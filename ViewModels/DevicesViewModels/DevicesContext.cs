using ReactiveUI;
using ReactiveUI.Primitives;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reactive;
using System.Text.Json.Serialization;

namespace ViewModels.DevicesViewModels
{
    public abstract partial class DevicesContext : ViewModelBase
    {
        [JsonIgnore]
        public ReactiveCommand<RxVoid, RxVoid> OpenPortCommand { get; }
        [JsonIgnore]
        public ReactiveCommand<RxVoid, RxVoid> ClosePortCommand { get; }

        public string _HeaderText = "Заголовок";
        [JsonIgnore]
        public string HeaderText
        {
            get=> _HeaderText;
            set { this.RaiseAndSetIfChanged(ref _HeaderText,value); }
        }

        [JsonIgnore]
        public string CloseText { get; } = "Отключить";
        [JsonIgnore]
        public string OpenText { get; } = "Подключить";

        public const string ClosedText = "Отключено";
        public const string OpenedText = "Подключено";
        [JsonIgnore]
        public int WidthControl { get; } = 100;
        [JsonIgnore]
        public int HeightControl { get; } = 25;
        [JsonIgnore]
        public int WidthBorder { get; } = 220;

        

        public bool _IsEnabled = true;
        [JsonIgnore]
        public bool IsEnabled
        {
            get => _IsEnabled;
            set { this.RaiseAndSetIfChanged(ref _IsEnabled, value); }
        }
        protected string? _PortItem;
        public string? PortItem
        {
            get { return _PortItem; }
            set { this.RaiseAndSetIfChanged(ref _PortItem, value); }
        }

        protected string?[] _Ports = null;
        public string?[] Ports
        {
            get { return _Ports; }
            set
            {
                if (value is null) return;
                if (value.Contains(PortItem) is false) { PortItem = null; }
                if (string.IsNullOrEmpty(PortItem) && value is not null) { PortItem = value.FirstOrDefault(); }
                this.RaiseAndSetIfChanged(ref _Ports, value);
            }
        }
        private ObservableCollection<CommandItem> _commands;
        [JsonIgnore]
        public ObservableCollection<CommandItem> Commands
        {
            get => _commands;
            set => this.RaiseAndSetIfChanged(ref _commands, value);
        }
        public DevicesContext()
        {
            OpenPortCommand = ReactiveCommand.CreateFromTask(OpenPort);
            ClosePortCommand = ReactiveCommand.CreateFromTask(ClosePort);
            Commands = new ObservableCollection<CommandItem>();
        }
        protected abstract Task<bool> OpenPort_abstract();
        protected abstract Task ClosePort_abstract();
        public abstract Task<bool> IsOpened();

        public async Task OpenPort()
        {
            try
            {
                IsEnabled = false;
                if (string.IsNullOrEmpty(PortItem))
                {
                    throw new Exception($"Выбранный порт \"{PortItem}\" пуст. Повторно выберите порт для подключения устройства");
                }

                if (await IsOpened())
                {
                    await LogerViewModel.Instance.Write($"{PortItem} уже подключен.");
                    return;
                }
                if (await OpenPort_abstract() is true)
                {
                    //DeviceStateColor = "#1DEC1D";
                    await LogerViewModel.Instance.Write($"{PortItem} подключен.");
                    HeaderText = HeaderText.Replace(ClosedText, OpenedText);
                }
                else
                {
                    await ClosePort_abstract();
                    HeaderText = HeaderText.Replace(OpenedText, ClosedText);
                    //DeviceStateColor = "#F0F0F0";
                    await LogerViewModel.Instance.Write($"Не удалось подключиться к {PortItem}.");
                }
            }
            catch (Exception ex)
            {
                await ClosePort_abstract();
                await LogerViewModel.Instance.Write("❗" + ex.Message);
            }
            finally
            {
                IsEnabled = true;
            }
        }
        public async Task ClosePort()
        {
            try
            {
                IsEnabled = false;
                if(await IsOpened())
                {
                    await ClosePort_abstract();
                    await LogerViewModel.Instance.Write($"{PortItem} отключен.");
                }
                HeaderText = HeaderText.Replace(OpenedText, ClosedText);
                //DeviceStateColor = "#F0F0F0";
            }
            catch (Exception ex)
            {
                await LogerViewModel.Instance.Write(ex.Message);
            }
            finally
            {
                IsEnabled = true;
            }
        }
    }
}

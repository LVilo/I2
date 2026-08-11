using ReactiveUI;


namespace ViewModels
{
    public partial class LogerViewModel : ViewModelBase
    {
        private static readonly Lazy<LogerViewModel> _instance = new Lazy<LogerViewModel>(() => new LogerViewModel());

        public static LogerViewModel Instance => _instance.Value;

        private string? _logText;

        public string? LogText
        {
            get { return _logText; }
            set { this.RaiseAndSetIfChanged(ref _logText, value); }
        }

        /// <summary>
        /// запись в лог
        /// </summary>
        /// <param name="msg">Строка сообщения</param>
        public async Task Write(string msg)
        {
            LogText += $"{DateTime.Now:HH:mm:ss} {msg}\r\n";
        }
        /// <summary>
        /// Очистка лога
        /// </summary>
        public async Task ClearLog()
        {
            LogText = null;
        }
        public void UpdateLastLine(string lastmes,string newmes) => LogText = LogText.Replace(lastmes, newmes);
    }
}

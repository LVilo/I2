namespace ViewModels.DevicesViewModels
{
    public class ExampleViewModel :DevicesContext
    {
        public ExampleViewModel()
        {
            HeaderText = $"Устройство - {ClosedText}";
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            return true;
        }

        protected override async Task ClosePort_abstract()
        {
            return;
        }
        public override async Task<bool> IsOpened() => true;
    }
}

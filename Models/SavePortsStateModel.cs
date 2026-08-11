using ViewModels.DevicesViewModels;

namespace Models
{
    public class  SavePortsStateModel
    {
        public SGViewModel SG { get; set; }
        public PWViewModel PW { get; set; }
        public FanViewModel Fan { get; set; }
        //public SG004ViewModel SG004ViewModel { get; set; }
        //public TIK_BISViewModel TIK_BISViewModel { get; set; }
        //public MY210_402ViewModel MY210_402ViewModel { get; set; }
        //public CNVViewModel CNVViewModel { get; set; }
    }
}

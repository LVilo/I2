using Service;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ViewModels;

namespace I2_TIK
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Closing += MainWindow_Closing;
            Dialog.DialogService = new DialogService(this);

        }
        private void WriteTextCommand(object? sender, TextChangedEventArgs e)
        {
            var len = LogTextBox.Text?.Length ?? 0;
            LogTextBox.CaretIndex = len;
        }
        private async void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await MainWindowViewModel.Closing();
        }
    }
}
using DialogViewModels;
using I2_TIK.Views;
using Models;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Service
{
    public class DialogService
    {
        private readonly Window _mainWindow;

        public static int X { get; set; }
        public static int Y { get; set; }
        public static double W { get; set; }
        public static double H { get; set; }

        public DialogService(Window mainWindow)
        {
            _mainWindow = mainWindow;
        }

        public async Task ShowMessageAsync(DialogViewModel vm)
        {
            var dialog = new MessageView(); // должно быть WPF-окно
            await Show(dialog, vm);
        }
        public async Task ShowParametersAsync(DialogViewModel vm)
        {
            var dialog = new ParametersView(); // должно быть WPF-окно
            await Show(dialog, vm);
        }
        public async Task ShowEditLiveChartAsync(DialogViewModel vm)
        {
            var dialog = new EditLiveChartView(); // должно быть WPF-окно
            await Show(dialog, vm);
        }
        public async Task ShowPasswordAsync(DialogViewModel vm)
        {
            var dialog = new PasswordView(); // должно быть WPF-окно
            await Show(dialog, vm);
        }
        private async Task Show(Window dialog, DialogViewModel vm)
        {
            // Устанавливаем владельца и начальное позиционирование
            dialog.Owner = _mainWindow;

            // Если нужно явное позиционирование с учетом сохраненных координат
            if (X != 0 || Y != 0)
            {
                dialog.WindowStartupLocation = WindowStartupLocation.Manual;
                dialog.Left = X;
                dialog.Top = Y;
            }
            else
            {
                // Если координаты не заданы, центрируем относительно владельца
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }

            // Восстанавливаем размер, если сохранен
            if (W > 0 && H > 0)
            {
                dialog.Width = W;
                dialog.Height = H;
            }

            // Сохраняем позицию при перемещении
            dialog.LocationChanged += (_, _) =>
            {
                X = (int)dialog.Left;
                Y = (int)dialog.Top;
            };

            // Делегат для закрытия с результатом (аналог CloseAction из Avalonia)
            vm.CloseAction = result =>
            {
                dialog.DialogResult = result;
                dialog.Close();
            };

            // DataContext
            dialog.DataContext = vm;

            // Фокусируем окно
            dialog.Focus();

            // Асинхронное ожидание закрытия через TaskCompletionSource
            var tcs = new TaskCompletionSource<bool>();
            dialog.Closed += (_, _) =>
            {
                // Если DialogResult == true, считаем подтвержденным
                bool confirmed = dialog.DialogResult == true;
                vm.Confirmed = confirmed;
                tcs.SetResult(confirmed);
            };

            // Показываем модальное окно (блокирующее)
            dialog.ShowDialog();

            // Ожидаем завершения (закрытия)
            bool result = await tcs.Task;

            // Если результат false, бросаем исключение (как в исходном коде)
            if (!result)
            {
                throw new TaskCanceledException();
            }
        }
    }
}
using DialogViewModels;
using Microsoft.Win32;
using Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public static class Dialog
    {
        public static DialogService DialogService;
        public static async Task ShowMessage(string mes)
        {
            var vm = new ConfirmDialogViewModel();
            vm.Messege = mes;
            await DialogService.ShowMessageAsync(vm);
        }
        public static async Task ShowParameters()
        {
            var vm = new ParametersViewModel();
            await DialogService.ShowParametersAsync(vm);
        }
        public static async Task ShowSaveFile(string filename,string? data)
        {
            var dialog = new SaveFileDialog
            { 
                Title = "Сохранить файл",
                Filter="CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                DefaultExt = ".csv",
                FileName = filename,
                AddExtension = true,
                
            };
            if(dialog.ShowDialog() is true)
            {
                string path = dialog.FileName;
                File.WriteAllText(path, data);
            }
        }
        public static async Task<string?> ShowReadFile()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Открыть файл",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
            };
            if (dialog.ShowDialog() is true)
            {
                return File.ReadAllText(dialog.FileName);
            }
            else return null;
        }
        public static async Task<List<Calibrate>> ShowEditLiveChart(List<Calibrate> calibrates)
        {
            var vm = new EditViewModel(calibrates);
            await DialogService.ShowEditLiveChartAsync(vm);
            return vm.Parameters1;
        }
        public static async Task<string> ShowPassword()
        {
            var vm = new PasswordViewModel();
            try
            {
                await DialogService.ShowPasswordAsync(vm);
            }
            catch (Exception ex) { }
            return vm.Password;
        }
    }
}


using DialogViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    }
}


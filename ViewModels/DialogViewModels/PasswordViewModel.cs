using DialogViewModels;
using ReactiveUI;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogViewModels
{
    public class PasswordViewModel : DialogViewModel
    {
        private string _Password = "";
        public string Password
        {
            get => _Password;
            set {this.RaiseAndSetIfChanged(ref _Password, value); }
        }
        protected override async Task<bool> MethodAfterClickConfirm()
        {
            if (string.IsNullOrEmpty(Password))
            {
                await Dialog.ShowMessage("Введите пароль");
                return false;
            }
            else return true;
        }
    }
}

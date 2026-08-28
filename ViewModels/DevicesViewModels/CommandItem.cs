using ReactiveUI;
using ReactiveUI.Primitives;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.DevicesViewModels;

namespace ViewModels.DevicesViewModels
{
    public class CommandItem : ReactiveObject
    {
        private string _name;
        private ObservableCollection<CommandParameter> _parameters;
        private ReactiveCommand<RxVoid, RxVoid> _executeCommand;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public ObservableCollection<CommandParameter> Parameters { get; }

        public ReactiveCommand<RxVoid, RxVoid> ExecuteCommand => _executeCommand;

        public CommandItem(string name, Action<CommandItem> executeFunc)
        {
            Name = name;
            Parameters = new ObservableCollection<CommandParameter>();

            // Создаём ReactiveCommand, который при выполнении вызывает переданный делегат
            _executeCommand = ReactiveCommand.CreateFromTask(async () => executeFunc(this));
        }
    }
}

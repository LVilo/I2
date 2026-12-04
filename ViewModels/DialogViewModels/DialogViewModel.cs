using ReactiveUI;
using ReactiveUI.Primitives;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace DialogViewModels
{
    public class DialogViewModel : ReactiveObject
    {
        private string _confirmText = "ОК";
        public string ConfirmText
        {
            get { return _confirmText; }
            set { this.RaiseAndSetIfChanged(ref _confirmText, value); }
        }
        private string _cancelText = "Отмена";
        public string CancelText
        {
            get { return _cancelText; }
            set { this.RaiseAndSetIfChanged(ref _cancelText, value); }
        }

        protected TaskCompletionSource<bool?> _closeTask =
            new TaskCompletionSource<bool?>();

        public Task<bool?> WaitAsync() => _closeTask.Task;

        public Action<bool>? CloseAction { get; set; }

        public bool? Confirmed { get; set; }
        // Команды

        public ReactiveCommand<RxVoid, RxVoid> ConfirmCommand { get; }
        public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; }

        public DialogViewModel()
        {
            ConfirmCommand = ReactiveCommand.CreateFromTask(Confirm);
            CancelCommand = ReactiveCommand.CreateFromTask(Cancel);
        }
        protected virtual async Task<bool> MethodAfterClickConfirm()
        {
            return true;
        }
        public async Task Close(bool result)
        {
            Confirmed = result;
            _closeTask.TrySetResult(result);

            CloseAction?.Invoke(result);
        }
        public async Task Confirm()
        {
            //было создано для валидации значений в ParamCNVDialogViewModel
            if (await MethodAfterClickConfirm() is true) await Close(true);
        }
        public async Task Cancel()
        {
            await Close(false);
        }
    }
}
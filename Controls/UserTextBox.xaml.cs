using Converters;
using System;
using System.Windows;
using System.Windows.Controls;
using static Models.FilterTextModel; // предположим, что это ваш класс с фильтрами
// using Converters; // если нужен, добавьте

namespace Controls
{
    public partial class UserTextBox : UserControl
    {
        public UserTextBox()
        {
            InitializeComponent();
        }

        // ========== DependencyProperty для Header ==========
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(nameof(Header), typeof(string), typeof(UserTextBox),
                new PropertyMetadata("Header:"));

        public string Header
        {
            get => (string)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        // ========== DependencyProperty для Text (TwoWay по умолчанию) ==========
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(UserTextBox),
                new FrameworkPropertyMetadata("Пример текста", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ========== Регистрация собственного маршрутизируемого события TextChanged ==========
        public static readonly RoutedEvent UserTextChangedEvent =
    EventManager.RegisterRoutedEvent(
        nameof(UserTextChanged),
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(UserTextBox));

        public event RoutedEventHandler UserTextChanged
        {
            add => AddHandler(UserTextChangedEvent, value);
            remove => RemoveHandler(UserTextChangedEvent, value);
        }

        // ========== DependencyProperty для типа фильтра ==========
        public enum FilterType
        {
            None,
            OnlyFloat,
            OnlyDigits,
            OnlyLetterOrDigit,
            OnlyLetterOrDigit3S,
            OnlyFloatAndSignMinus,
            OnlyHex,
            OnlyUInt16,
            OnlyStr
        }

        public static readonly DependencyProperty TextFilterTypeProperty =
            DependencyProperty.Register(nameof(TextFilterType), typeof(FilterType), typeof(UserTextBox),
                new PropertyMetadata(FilterType.None));

        public FilterType TextFilterType
        {
            get => (FilterType)GetValue(TextFilterTypeProperty);
            set => SetValue(TextFilterTypeProperty, value);
        }

        // ========== Обработчик события TextChanged от встроенного TextBox ==========
        private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            switch (TextFilterType)
            {
                case FilterType.OnlyFloat:
                    FiltersTexts.FilterTextCore(sender, OnlyFloat);
                    break;

                case FilterType.OnlyDigits:
                    FiltersTexts.FilterTextCore(sender, OnlyDigits);
                    break;

                case FilterType.OnlyLetterOrDigit:
                    FiltersTexts.FilterTextCore(sender, OnlyLetterOrDigit);
                    break;

                case FilterType.OnlyLetterOrDigit3S:
                    FiltersTexts.FilterTextCore(sender, OnlyLetterOrDigit3S);
                    break;

                case FilterType.OnlyFloatAndSignMinus:
                    FiltersTexts.FilterTextCore(sender, OnlyFloatAndSignMinus);
                    break;

                case FilterType.OnlyHex:
                    FiltersTexts.FilterTextCore(sender, OnlyHex);
                    break;

                case FilterType.OnlyUInt16:
                    FiltersTexts.FilterTextCore(sender, OnlyUInt16);
                    break;

                case FilterType.OnlyStr:
                    FiltersTexts.FilterTextCore(sender, OnlyStr);
                    break;
            }
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            RaiseEvent(new RoutedEventArgs(UserTextChangedEvent, this));
        }
    }
}
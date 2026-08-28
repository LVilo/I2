using System.Windows;
using System.Windows.Controls;
using System.Collections;

namespace Controls
{
    public partial class UserComboBox : UserControl
    {
        public UserComboBox()
        {
            InitializeComponent();
        }

        // Свойство заголовка
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(nameof(Header), typeof(string), typeof(UserComboBox),
                new PropertyMetadata("Header:"));

        public string Header
        {
            get => (string)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        // Свойство для элементов списка
        public static readonly DependencyProperty UserItemsProperty =
            DependencyProperty.Register(nameof(UserItems), typeof(IEnumerable), typeof(UserComboBox),
                new PropertyMetadata(null));

        public IEnumerable? UserItems
        {
            get => (IEnumerable?)GetValue(UserItemsProperty);
            set => SetValue(UserItemsProperty, value);
        }

        // Выбранный элемент – двусторонняя привязка по умолчанию
        public static readonly DependencyProperty UserSelectedItemProperty =
            DependencyProperty.Register(nameof(UserSelectedItem), typeof(string), typeof(UserComboBox),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string UserSelectedItem
        {
            get => (string)GetValue(UserSelectedItemProperty);
            set => SetValue(UserSelectedItemProperty, value);
        }

        // Ширина – двусторонняя привязка по умолчанию
        //public static readonly DependencyProperty UserWidthProperty =
        //    DependencyProperty.Register(nameof(UserWidth), typeof(double), typeof(UserComboBox),
        //        new FrameworkPropertyMetadata(70d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        //public double UserWidth
        //{
        //    get => (double)GetValue(UserWidthProperty);
        //    set => SetValue(UserWidthProperty, value);
        //}
    }
}
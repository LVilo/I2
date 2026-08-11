using System.Windows;
using System.Windows.Controls;

namespace Controls
{
    public partial class GroupBox : UserControl
    {
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(string),
                typeof(GroupBox),
                new PropertyMetadata("Header"));

        public string Header
        {
            get => (string)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }


        public static readonly DependencyProperty ColorProperty =
            DependencyProperty.Register(
                nameof(Color),
                typeof(string),
                typeof(GroupBox),
                new PropertyMetadata("#F0F0F0"));

        public string Color
        {
            get => (string)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }


        public static readonly DependencyProperty ContentControlProperty =
            DependencyProperty.Register(
                nameof(ContentControl),
                typeof(object),
                typeof(GroupBox),
                new PropertyMetadata(null));

        public object? ContentControl
        {
            get => GetValue(ContentControlProperty);
            set => SetValue(ContentControlProperty, value);
        }


        public GroupBox()
        {
            InitializeComponent();
        }
    }
}
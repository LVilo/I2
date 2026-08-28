using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ViewModels.DevicesViewModels
{
    public class CommandParameter : ReactiveObject
    {
        private string _name;
        private object _value;
        private Type _type;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public object Value
        {
            get => _value;
            set => this.RaiseAndSetIfChanged(ref _value, value);
        }

        public Type Type
        {
            get => _type;
            set => this.RaiseAndSetIfChanged(ref _type, value);
        }

        public CommandParameter(string name, object defaultValue, Type type)
        {
            Name = name;
            Value = defaultValue;
            Type = type;
        }
    }
    public class DoubleParameter : CommandParameter { public DoubleParameter(string name, double defaultValue) : base(name, defaultValue, typeof(double)) { } }
    public class BoolParameter : CommandParameter { public BoolParameter(string name, bool defaultValue) : base(name, defaultValue, typeof(bool)) { } }
    public class StringParameter : CommandParameter { public StringParameter(string name, string defaultValue) : base(name, defaultValue, typeof(string)) { } }
    public class ParameterTemplateSelector : DataTemplateSelector
    {
        public DataTemplate DoubleTemplate { get; set; }
        public DataTemplate BoolTemplate { get; set; }
        public DataTemplate StringTemplate { get; set; }
        public DataTemplate DefaultTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is CommandParameter param)
            {
                if (param.Type == typeof(double)) return DoubleTemplate;
                if (param.Type == typeof(bool)) return BoolTemplate;
                if (param.Type == typeof(string)) return StringTemplate;
            }
            return DefaultTemplate;
        }
    }
}

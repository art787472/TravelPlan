using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;
using static GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract;

namespace 旅遊景點規劃.Components
{
    /// <summary>
    /// AutoComplete.xaml 的互動邏輯
    /// </summary>
    public partial class AutoComplete : UserControl
    {
        private AutoCompleteTextBoxBase _autoCompleteTextBox;
        public AutoComplete()
        {
            InitializeComponent();

            _autoCompleteTextBox = App.serviceProvider.GetService<AutoCompleteTextBoxBase>();
            var tb = (TextBox)_autoCompleteTextBox;
            tb.Background = (System.Windows.Media.Brush)FindResource("CardBrush");
            tb.Foreground = (System.Windows.Media.Brush)FindResource("TextPrimaryBrush");
            tb.CaretBrush = (System.Windows.Media.Brush)FindResource("PrimaryBrush");
            tb.SelectionBrush = (System.Windows.Media.Brush)FindResource("PrimaryBrush");
            tb.BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrush");
            tb.BorderThickness = new Thickness(1);
            tb.Padding = new Thickness(6, 5, 6, 5);
            tb.FontSize = 14;
            tb.VerticalContentAlignment = VerticalAlignment.Center;
            tb.Template = (ControlTemplate)FindResource("AutoCompleteTextBoxTemplate");
            textboxPanel.Children.Add(tb);

            this._autoCompleteTextBox.PlaceSelected += (sender, place) => 
            {
                if (_autoCompleteTextBox != null)
                {
                    SearchFinishedCommand.Execute(place);
                }

            };
        }
        public static readonly DependencyProperty MyUserValueProperty = DependencyProperty.Register(
    nameof(MyUserValue),
    typeof(double),
    typeof(AutoComplete),
    new PropertyMetadata((d, e) => // callback
    {
      AutoComplete autoComplete = (AutoComplete)d;
      
       // autoComplete.DataContext.Number = e.NewValue
    }));
        public double MyUserValue
        {
            get => (double)GetValue(MyUserValueProperty);
            set => SetValue(MyUserValueProperty, value);
        }

        private static void OnMyUserValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Debugger.Break();
        }
        private static object CoerceMyUserValue(DependencyObject d, object baseValue)
        {
            Debugger.Break();
            return baseValue;
        }

        public static readonly DependencyProperty SearchFinishedCommandProperty = DependencyProperty.Register(
            nameof(SearchFinishedCommand),
            typeof(ICommand),
            typeof(AutoComplete),
            new PropertyMetadata(null)
            );
            

        public ICommand SearchFinishedCommand 
        {
            get => (ICommand)GetValue(SearchFinishedCommandProperty);
            set => SetValue (SearchFinishedCommandProperty, value);
        }

        
    }
}

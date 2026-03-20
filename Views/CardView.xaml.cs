using System.Windows.Input;

namespace MemoryMatch2.Views
{
    public partial class CardView : ContentView
    {
        public static readonly BindableProperty DisplayTextProperty =
            BindableProperty.Create(
                nameof(DisplayText),
                typeof(string),
                typeof(CardView),
                "?");

        public static readonly BindableProperty TapCommandProperty =
            BindableProperty.Create(
                nameof(TapCommand),
                typeof(ICommand),
                typeof(CardView));

        public static readonly BindableProperty TapCommandParameterProperty =
            BindableProperty.Create(
                nameof(TapCommandParameter),
                typeof(object),
                typeof(CardView));

        public string DisplayText
        {
            get => (string)GetValue(DisplayTextProperty);
            set => SetValue(DisplayTextProperty, value);
        }

        public ICommand TapCommand
        {
            get => (ICommand)GetValue(TapCommandProperty);
            set => SetValue(TapCommandProperty, value);
        }

        public object TapCommandParameter
        {
            get => GetValue(TapCommandParameterProperty);
            set => SetValue(TapCommandParameterProperty, value);
        }

        public CardView()
        {
            InitializeComponent();
        }
    }
}
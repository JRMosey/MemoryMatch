using MemoryMatch2.ViewModels;

namespace MemoryMatch2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new GameViewModel();
        }
    }
}
using Lab8.ViewModels;

namespace Lab8.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            this.BindingContext = vm;
        }

        //public MainPage(CatListViewModel clvm)
        //{
        //    InitializeComponent();
        //    BindingContext = clvm;
        //}
    }
}

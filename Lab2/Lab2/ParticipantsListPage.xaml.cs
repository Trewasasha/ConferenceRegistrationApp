using Lab2.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Lab2
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ParticipantsListPage : ContentPage
    {
        public ParticipantsListPage()
        {
            InitializeComponent();
            BindingContext = new ParticipantsListViewModel();
        }
    }
}

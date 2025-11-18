using Gestion_de_citas_medicas.Models;
using Gestion_de_citas_medicas.PageModels;

namespace Gestion_de_citas_medicas.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}
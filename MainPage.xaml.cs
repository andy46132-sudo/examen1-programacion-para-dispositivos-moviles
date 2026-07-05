using CRUDMaui.View;
using CRUDMaui.Data;
using CRUDMaui.Models;
namespace CRUDMaui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnClicked(object? sender, EventArgs e)
        {
            var page = App.Services.GetService<ProductosPage>();
            await Navigation.PushAsync(page);
        }

        private async void OnClickedClientes(object? sender, EventArgs e)
        {
            var page = App.Services.GetService<ClientesPage>();
            await Navigation.PushAsync(page);
        }
    }
}
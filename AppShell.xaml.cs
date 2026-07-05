using CRUDMaui.View;

namespace CRUDMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ClientesPage), typeof(ClientesPage));
            Routing.RegisterRoute(nameof(EditClientePage), typeof(EditClientePage));
        }
    }
}

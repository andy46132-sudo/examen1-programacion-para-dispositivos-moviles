using CRUDMaui.Data;
using CRUDMaui.Models;
using System.Collections.ObjectModel;

namespace CRUDMaui.View;

public partial class ClientesPage : ContentPage
{
    private readonly appContext _context;
    public ObservableCollection<Cliente> Clientes { get; set; } = new();

    public ClientesPage(appContext context)
    {
        InitializeComponent();
        _context = context;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarClientes();
    }

    private void CargarClientes()
    {
        Clientes.Clear();
        foreach (var c in _context.Clientes.ToList())
            Clientes.Add(c);

        ClientesCollection.ItemsSource = Clientes;
    }

    private async void OnAddCliente(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditClientePage(_context));
    }

    private async void OnEditCliente(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var cliente = (Cliente)btn.CommandParameter;
        await Navigation.PushAsync(new EditClientePage(_context, cliente));
    }

    private void OnDeleteCliente(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var cliente = (Cliente)btn.CommandParameter;

        _context.Clientes.Remove(cliente);
        _context.SaveChanges();
        CargarClientes();
    }
}
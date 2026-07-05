using CRUDMaui.Data;
using CRUDMaui.Models;

namespace CRUDMaui.View;

public partial class EditClientePage : ContentPage
{
    private readonly appContext _context;
    private Cliente _cliente;

    // Constructor para CREAR
    public EditClientePage(appContext context)
    {
        InitializeComponent();
        _context = context;
        _cliente = new Cliente();
    }

    // Constructor para EDITAR
    public EditClientePage(appContext context, Cliente cliente)
    {
        InitializeComponent();
        _context = context;
        _cliente = cliente;

        NombreEntry.Text = _cliente.Nombre;
        ApellidoEntry.Text = _cliente.Apellido;
        EmailEntry.Text = _cliente.Email;
        TelefonoEntry.Text = _cliente.Telefono;
        DireccionEntry.Text = _cliente.Direccion;
        EstadoCheck.IsChecked = _cliente.Estado;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        _cliente.Nombre = NombreEntry.Text;
        _cliente.Apellido = ApellidoEntry.Text;
        _cliente.Email = EmailEntry.Text;
        _cliente.Telefono = TelefonoEntry.Text;
        _cliente.Direccion = DireccionEntry.Text;
        _cliente.Estado = EstadoCheck.IsChecked;

        if (_cliente.IdCliente == 0)
            _context.Clientes.Add(_cliente);
        else
            _context.Clientes.Update(_cliente);

        _context.SaveChanges();
        await Navigation.PopAsync();
    }
}
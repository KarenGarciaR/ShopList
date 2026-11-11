using Microsoft.Extensions.DependencyInjection;
using ShopList.Maui.Views;

namespace ShopList.Maui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Registrar las rutas de las paginas de la aplicacion
        Routing.RegisterRoute(nameof(EditItemPage), typeof(EditItemPage));
    }

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }
}
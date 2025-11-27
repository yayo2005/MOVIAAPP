using Microsoft.Maui.Platform;

namespace MoviaApp.Views;

public partial class MapaPage : ContentPage
{
    public MapaPage()
    {
        InitializeComponent();
        RequestLocationPermission();
    }

    // Constructor opcional para recibir coordenadas
    public MapaPage(double latitude, double longitude)
    {
        InitializeComponent();
        LoadLocalHtml(latitude, longitude);
    }

    private async void RequestLocationPermission()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert(
                "Permiso requerido",
                "La app necesita acceso a tu ubicación para mostrar el mapa correctamente.",
                "OK"
            );
            return;
        }

        // Permiso concedido → carga el mapa
        LoadLocalHtml();
    }

    private async void LoadLocalHtml(double lat = 0, double lon = 0)
    {
        var file = await FileSystem.OpenAppPackageFileAsync("Mapa.html");
        string target = Path.Combine(FileSystem.CacheDirectory, "Mapa.html");

        using (var dest = File.Create(target))
            await file.CopyToAsync(dest);

        // Si se mandaron coordenadas…
        if (lat != 0 && lon != 0)
        {
            MapWebView.Source = $"{target}?lat={lat}&lon={lon}";
        }
        else
        {
            MapWebView.Source = target;
        }
    }
}

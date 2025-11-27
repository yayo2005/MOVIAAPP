using System;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;
using MoviaApp.Models;

namespace MoviaApp.Views
{
    public partial class HomePage : ContentPage
    {
        private const string MapboxToken =
            "pk.eyJ1IjoieWF5bzg1IiwiYSI6ImNtaDV1dnF4YzBjanAybG9lbTYyZXJxdTUifQ.CzX-g67-XRtZzMig8ujCFQ";

        public string UsernameDisplay { get; set; }
        public string Saldo { get; set; }
        public string ViajesCountText { get; set; }
        public string Temperature { get; set; }

        public HomePage()
        {
            InitializeComponent();

            UsernameDisplay = "tenerte de vuelta @yayo";
            Saldo = "$85 MXN";
            ViajesCountText = "Cantidad de viajes: 10";
            Temperature = "25°";

            BindingContext = this;
        }

        // ================================
        //        AUTOCOMPLETE MAPBOX
        // ================================
        private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue) || e.NewTextValue.Length < 3)
            {
                SuggestionsList.IsVisible = false;
                return;
            }

            string url =
                $"https://api.mapbox.com/geocoding/v5/mapbox.places/{e.NewTextValue}.json" +
                $"?autocomplete=true&language=es&access_token={MapboxToken}";

            try
            {
                using var client = new HttpClient();
                var response = await client.GetFromJsonAsync<MapboxGeocodeResponse>(url);

                if (response?.Features?.Count > 0)
                {
                    SuggestionsList.ItemsSource = response.Features;
                    SuggestionsList.IsVisible = true;
                }
                else
                {
                    SuggestionsList.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mapbox autocomplete error: {ex.Message}");
            }
        }

        private async void OnSuggestionSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Feature feature)
                return;

            SuggestionsList.IsVisible = false;
            SearchEntry.Text = feature.Place_name;

            double destLat = feature.Center[1];
            double destLon = feature.Center[0];

            // Navega a MapaPage pasando coordenadas
            await Navigation.PushAsync(new MapaPage(destLat, destLon));
        }

        // ================================
        //           NAVEGACIÓN
        // ================================
        private async void OnTopUpClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Saldo", "Abrir pantalla de recarga.", "OK");
        }

        private async void OnNavHome(object sender, EventArgs e)
            => await DisplayAlert("Nav", "Home", "OK");

        private async void OnNavRoutes(object sender, EventArgs e)
            => await DisplayAlert("Nav", "Rutas", "OK");

        private async void OnNavMap(object sender, EventArgs e)
            => await Navigation.PushAsync(new MapaPage());

        private async void OnNavTicket(object sender, EventArgs e)
            => await DisplayAlert("Nav", "Boletos", "OK");

        private async void OnNavSettings(object sender, EventArgs e)
            => await DisplayAlert("Nav", "Ajustes", "OK");
    }
}
using System;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;

namespace MoviaApp.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly HttpClient _httpClient = new();
        // usa la URL pública de tu API (la que obtuviste al publicar)
        private const string ApiUrl = "https://moviaconnect-f9gkcbg8f9dzh0g2.westus2-01.azurewebsites.net/api/Usuarios";

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(NombresEntry.Text) ||
                    string.IsNullOrWhiteSpace(ApellidosEntry.Text) ||
                    string.IsNullOrWhiteSpace(EdadEntry.Text) ||
                    string.IsNullOrWhiteSpace(MunicipioEntry.Text) ||
                    string.IsNullOrWhiteSpace(CorreoEntry.Text) ||
                    string.IsNullOrWhiteSpace(UsuarioEntry.Text) ||
                    string.IsNullOrWhiteSpace(ContrasenaEntry.Text) ||
                    string.IsNullOrWhiteSpace(ConfirmarContrasenaEntry.Text))
                {
                    await DisplayAlert("Error", "Por favor completa todos los campos.", "Aceptar");
                    return;
                }

                if (ContrasenaEntry.Text != ConfirmarContrasenaEntry.Text)
                {
                    await DisplayAlert("Error", "Las contraseñas no coinciden.", "Aceptar");
                    return;
                }

                if (!int.TryParse(EdadEntry.Text, out var edad))
                {
                    await DisplayAlert("Error", "Edad inválida.", "Aceptar");
                    return;
                }

                // Construye el objeto que espera tu API (ajusta nombres si tu API usa otros)
                var usuario = new 
                {
                    Nombres = NombresEntry.Text,
                    Apellidos = ApellidosEntry.Text,
                    Edad = edad,
                    MunicipioResidencia = MunicipioEntry.Text,
                    CorreoElectronico = CorreoEntry.Text,
                    UsuarioNombre = UsuarioEntry.Text,
                    ContrasenaHash = ContrasenaEntry.Text
                };

                // Enviar como JSON directamente
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, usuario);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Éxito", "Tu cuenta ha sido creada correctamente 🎉", "Aceptar");
                    await Navigation.PopAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Error", $"No se pudo registrar. {response.StatusCode}: {error}", "Aceptar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "Aceptar");
            }
        }
    }
}

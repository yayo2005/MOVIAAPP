using System;
using Microsoft.Maui.Controls;
using MoviaApp.Services;

namespace MoviaApp.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly ApiService _apiService;

        public LoginPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string correo = CorreoEntry.Text;
            string contrasena = ContrasenaEntry.Text;

            bool loginExitoso = await _apiService.LoginAsync(correo, contrasena);

            if (loginExitoso)
            {
                // Redirige directo al HomePage y borra el stack para que no regrese al login.
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await DisplayAlert("Error", "Correo o contraseña incorrectos 😕", "Aceptar");
            }
        }


        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }

        private async void OnDriverLoginClicked(object sender, EventArgs e)
        {
            await DisplayAlert("MOVIA Conductor", "Modo conductor próximamente", "Ok");
        }
    }
}

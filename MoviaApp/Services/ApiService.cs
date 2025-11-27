using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MoviaApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://moviaconnect-f9gkcbg8f9dzh0g2.westus2-01.azurewebsites.net/api/Usuarios";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        // 🔹 Registro de usuario
        public async Task<bool> RegistrarUsuarioAsync(object usuario)
        {
            try
            {
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(BaseUrl, content);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 🔹 Login con nombres correctos según tu API
        public async Task<bool> LoginAsync(string correo, string contrasena)
        {
            try
            {
                var loginData = new
                {
                    correoElectronico = correo,
                    contrasenaHash = contrasena
                };

                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{BaseUrl}/login", content);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}

using ConsumirApi.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsumirAPI.ControllerAPI
{
    internal class ControllerPokemon
    {
        private readonly HttpClient _httpClient;

        public ControllerPokemon()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7286/");
        }

        // 1. Obtener token JWT
        public async Task<string> GetTokenAsync(string user, string pass)
        {
            var loginData = new
            {
                Username = user,
                Password = pass
            };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Auth/Login", content);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Login failed: " + response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();

            dynamic data = JsonConvert.DeserializeObject(result);
            string token = data.access_token;  // <- AQUÍ EL ARREGLO

            return token;
        }


        // 2. Consumir Pokémon usando el token y devolver lista tipada
        public async Task<List<PokemonModel>> GetPokemonsAsync(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Pokemon");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Error: " + response.StatusCode);

            var resultJson = await response.Content.ReadAsStringAsync();

            // Convertir el JSON en una lista de PokemonModel
            var lista = JsonConvert.DeserializeObject<List<PokemonModel>>(resultJson);

            return lista!;
        }

        public async Task<bool> CreatePokemonAsync(string token, PokemonModel pokemon)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(pokemon);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Pokemon", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdatePokemonAsync(string token, int id, PokemonModel pokemon)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(pokemon);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/Pokemon/{id}", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeletePokemonAsync(string token, int id)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.DeleteAsync($"api/Pokemon/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}

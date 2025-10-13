using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class PokeService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly HttpClient _httpClient;

        public PokeService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _httpClient = _httpClientFactory.CreateClient("pokeClient");
        }

        public async Task<string> GetPokemonDataAsync(string pokemonName)
        {
            var response = await _httpClient.GetAsync($"pokemon/{pokemonName.ToLower()}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            else
            {
                throw new Exception($"Error fetching data for Pokémon {pokemonName}: {response.ReasonPhrase}");
            }
        }
    }
}

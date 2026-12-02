using Business.Interfaces;
using Microsoft.Extensions.Configuration;
using Model.DTOs;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class MapyCzService : IMapyCzService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public MapyCzService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Mapy:ApiKey"];

        }

        public async Task<List<PlaceSuggestionDto>> AutocompleteAsync(string input)
        {
            var url =
                $"https://api.mapy.cz/v1/suggest" +
                $"?query={Uri.EscapeDataString(input)}" +
                $"&count=2" +
                $"&lang=cs";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Mapy-Api-Key", _apiKey);

            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(json);

            using var doc = JsonDocument.Parse(json);
            var items = doc.RootElement.GetProperty("items");
            var result = new List<PlaceSuggestionDto>();

            foreach (var item in items.EnumerateArray())
            {
                // Základní hodnoty z JSONu
                string name = item.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : "";
                string locationText = item.TryGetProperty("location", out var locationProp) ? locationProp.GetString() : "";
                string zip = item.TryGetProperty("zip", out var zipProp) ? zipProp.GetString() : "";
                string type = item.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : "";

                string street = name; // Výchozí předpoklad pro běžnou adresu
                string fullDescription = "";
                string cleanLocation = locationText; // Výchozí hodnota pro parsování města
                bool isCompany = false;

                // Formátování PSČ
                string formattedZip = zip;
                if (!string.IsNullOrEmpty(zip) && zip.Length == 5 && !zip.Contains(" "))
                {
                    formattedZip = zip.Insert(3, " ");
                }

                // KONTROLA: Jedná se o firmu / POI?
                if (type.StartsWith("poi") && item.TryGetProperty("regionalStructure", out var regionalStructure))
                {
                    isCompany = true;
                    // U firmy musíme najít ulici a číslo domu uvnitř regionalStructure
                    string poiStreet = "";
                    string poiHouseNumber = "";

                    foreach (var structureItem in regionalStructure.EnumerateArray())
                    {
                        var structType = structureItem.TryGetProperty("type", out var t) ? t.GetString() : "";
                        var structName = structureItem.TryGetProperty("name", out var n) ? n.GetString() : "";

                        if (structType == "regional.street")
                        {
                            poiStreet = structName;
                        }
                        else if (structType == "regional.address")
                        {
                            poiHouseNumber = structName;
                        }
                    }

                    // Spojíme ulici a číslo
                    street = !string.IsNullOrEmpty(poiHouseNumber) ? $"{poiStreet} {poiHouseNumber}".Trim() : poiStreet;

                    // ČIŠTĚNÍ: Pokud 'locationText' začíná stejnou ulicí, uřízneme ji pryč
                    if (!string.IsNullOrEmpty(street) && !string.IsNullOrEmpty(locationText) && locationText.StartsWith(street))
                    {
                        cleanLocation = locationText.Substring(street.Length).TrimStart(',', ' ');
                    }

                    // Sestavení popisu pro firmu
                    fullDescription = $"{name}, {street}";
                    if (!string.IsNullOrEmpty(cleanLocation))
                    {
                        fullDescription = !string.IsNullOrEmpty(formattedZip)
                            ? $"{name}, {street}, {formattedZip} {cleanLocation}"
                            : $"{name}, {street}, {cleanLocation}";
                    }
                }
                else
                {
                    // Klasická adresa: Beskydská 1460, 738 01 Frýdek-Místek - Místek, Česko
                    fullDescription = name;
                    if (!string.IsNullOrEmpty(locationText))
                    {
                        fullDescription = !string.IsNullOrEmpty(formattedZip)
                            ? $"{name}, {formattedZip} {locationText}"
                            : $"{name}, {locationText}";
                    }
                }

                // Vytáhnutí souřadnic
                double lat = 0;
                double lon = 0;
                if (item.TryGetProperty("position", out var position))
                {
                    lat = position.TryGetProperty("lat", out var latProp) ? latProp.GetDouble() : 0;
                    lon = position.TryGetProperty("lon", out var lonProp) ? lonProp.GetDouble() : 0;
                }

                // Rozsekání lokality na Město a Stát
                // Použijeme cleanLocation, pokud existuje (pro firmy), jinak locationText (pro běžné adresy)
                string locationToParse = type.StartsWith("poi") ? cleanLocation : locationText;

                string city = locationToParse;
                string country = "Česko";

                if (!string.IsNullOrEmpty(locationToParse) && locationToParse.Contains(","))
                {
                    var parts = locationToParse.Split(',');
                    city = parts[0].Trim(); // Vezme první část

                    if (parts.Length > 1)
                    {
                        country = parts[1].Trim(); // Vezme druhou část
                    }
                }

                result.Add(new PlaceSuggestionDto
                {
                    Description = fullDescription,
                    Street = street,
                    City = city,
                    PostalCode = formattedZip,
                    Country = country,
                    Latitude = lat,
                    Longitude = lon,
                    Name = isCompany ? name : null,
                });
            }

            return result;
        }
    }
};
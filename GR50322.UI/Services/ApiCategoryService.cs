using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using System.Net.Http.Json;

namespace GR50322.UI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            // Делаем GET-запрос к API
            var result = await _httpClient.GetAsync(_httpClient.BaseAddress);

            if (result.IsSuccessStatusCode)
            {
                // Читаем JSON и превращаем в объект ResponseData<List<Category>>
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Category>>>();
            }

            return new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };
        }
    }
}
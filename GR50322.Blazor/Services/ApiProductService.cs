using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace GR50322.Blazor.Services
{
    public class ApiProductService : IProductService<Dish>
    {
        private readonly HttpClient _http;
        private List<Dish>? _dishes;
        private int _currentPage = 1;
        private int _totalPages = 1;

        public ApiProductService(HttpClient http)
        {
            _http = http;
        }

        public IEnumerable<Dish> Products => _dishes ?? new List<Dish>();
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;

        public event Action? ListChanged;

        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            // Url сервиса API
            var uri = _http.BaseAddress!.AbsoluteUri;

            // Данные для Query запроса
            var queryData = new Dictionary<string, string>
            {
                { "pageNo", pageNo.ToString() },
                { "pageSize", pageSize.ToString() }
            };

            var query = QueryString.Create(queryData);

            // Отправить запрос http
            var result = await _http.GetAsync(uri + query.Value);

            // В случае успешного ответа
            if (result.IsSuccessStatusCode)
            {
                // Получить данные из ответа
                var responseData = await result.Content
                    .ReadFromJsonAsync<ResponseData<ProductListModel<Dish>>>();

                if (responseData?.Data != null)
                {
                    // Обновить параметры
                    _currentPage = responseData.Data.CurrentPage;
                    _totalPages = responseData.Data.TotalPages;
                    _dishes = responseData.Data.Items;
                    ListChanged?.Invoke();
                }
            }
            else
            {
                _dishes = null;
                _currentPage = 1;
                _totalPages = 1;
            }
        }
    }
}
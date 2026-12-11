using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace GR50322.UI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var uri = _httpClient.BaseAddress;

            // Формируем query-параметры
            var queryData = new Dictionary<string, string>
            {
                { "pageNo", pageNo.ToString() }
            };

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                queryData.Add("category", categoryNormalizedName);
            }

            var query = QueryString.Create(queryData);

            // Запрос к API
            var result = await _httpClient.GetAsync(uri + query.Value);

            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<ProductListModel<Dish>>>();
            }

            return new ResponseData<ProductListModel<Dish>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };
        }

        // Заглушки для методов, которые не реализованы (пока не нужны)
        //public Task<ResponseData<Dish>> GetProductByAsync(int id) => throw new NotImplementedException();
        public async Task<ResponseData<Dish>> GetProductByAsync(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<Dish>($"{_httpClient.BaseAddress}{id}");
            return new ResponseData<Dish> { Data = result, Success = result != null };
        }

        //public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile) => throw new NotImplementedException();
        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            // 1. Обновляем сам объект
            product.Category = null; // Очищаем, чтобы не было конфликтов
            var response = await _httpClient.PutAsJsonAsync($"{_httpClient.BaseAddress}{id}", product);

            // 2. Если передан новый файл - обновляем картинку (используем наш метод сохранения)
            if (formFile != null)
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{_httpClient.BaseAddress}{id}/image")
                };
                var content = new MultipartFormDataContent();
                content.Add(new StreamContent(formFile.OpenReadStream()), "image", formFile.FileName);
                request.Content = content;
                await _httpClient.SendAsync(request);
            }
        }
        public Task UpdateProductAsync(int id) => throw new NotImplementedException();
        //public Task DeleteProductAsync(int id) => throw new NotImplementedException();
        public async Task DeleteProductAsync(int id)
        {
            await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}{id}");
        }

        //public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile) => throw new NotImplementedException();
        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            // Подготовить объект, возвращаемый методом
            var responseData = new ResponseData<Dish>();

            // 1. Послать запрос к API для сохранения самого объекта (блюда)
            var response = await _httpClient.PostAsJsonAsync(_httpClient.BaseAddress, product);

            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
                return responseData;
            }

            // 2. Если файл изображения передан клиентом
            if (formFile != null)
            {
                // Получить созданный объект из ответа Api-сервиса
                var dish = await response.Content.ReadFromJsonAsync<Dish>();

                // Создать объект запроса
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{_httpClient.BaseAddress}{dish.Id}/image")
                };

                // Создать контент типа multipart form-data
                var content = new MultipartFormDataContent();

                // Создать потоковый контент из переданного файла
                var streamContent = new StreamContent(formFile.OpenReadStream());

                // Добавить потоковый контент в общий контент под именем "image"
                content.Add(streamContent, "image", formFile.FileName);

                // Поместить контент в запрос
                request.Content = content;

                // Послать запрос к Api-сервису
                response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
                    return responseData;
                }
            }

            responseData.Success = true;
            return responseData;
        }
    }
}
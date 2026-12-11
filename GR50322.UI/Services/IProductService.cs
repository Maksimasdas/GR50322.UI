using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace GR50322.UI.Services
{
    public interface IProductService
    {
        public Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1);

        public Task<ResponseData<Dish>> GetProductByAsync(int id);

        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile);

        public Task UpdateProductAsync(int id);

        public Task DeleteProductAsync(int id);

        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile);

    }
}

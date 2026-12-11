using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;

namespace GR50322.UI.Services
{
    public interface ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}

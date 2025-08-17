using Task2.Dtos.Products;

namespace Task2.Services.Products
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(ProductDto input);

        Task<List<ProductDto>> GetAllAsync();

        Task<ProductDto> GetByIdAsync(int id);

        Task<ProductDto> UpdateAsync(int id, ProductDto input);

        Task<bool> DeleteAsync(int id);
    }
}

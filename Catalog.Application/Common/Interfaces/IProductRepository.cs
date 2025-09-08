using Catalog.Domain.Entities;

namespace Catalog.Application.Common.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
}

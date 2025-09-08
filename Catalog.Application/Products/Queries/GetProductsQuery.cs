using Catalog.Domain.Entities;
using MediatR;

namespace Catalog.Application.Products.Queries;

// Query objesi
public record GetProductsQuery() : IRequest<List<Product>>;



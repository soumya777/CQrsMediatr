using CQrsMediatr.Entities;
using MediatR;

namespace CQrsMediatr.Queries
{
    public record GetProductsQuery() : IRequest<IEnumerable<Product>>;
}

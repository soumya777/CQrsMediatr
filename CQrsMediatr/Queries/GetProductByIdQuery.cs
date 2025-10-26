using CQrsMediatr.Entities;
using MediatR;

namespace CQrsMediatr.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<Product>;
}

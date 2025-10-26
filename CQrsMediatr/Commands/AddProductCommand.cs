using CQrsMediatr.Entities;
using MediatR;

namespace CQrsMediatr.Commands
{
    public record AddProductCommand(Product Product) : IRequest<Product>;
}

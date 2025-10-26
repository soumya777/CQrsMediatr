using CQrsMediatr.Entities;
using MediatR;

namespace CQrsMediatr.Notifications
{
    public record ProductAddedNotification(Product Product) : INotification;
}

using MediatR;
using System;

namespace StoreSolution.Core.Application.Sales.Commands
{
    public class DeleteSaleCommand : IRequest
    {
        public Guid Id { get; }

        public DeleteSaleCommand(Guid id)
        {
            Id = id;
        }
    }
}
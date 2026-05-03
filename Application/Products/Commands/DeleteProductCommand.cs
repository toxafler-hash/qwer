using MediatR;
using System;

namespace StoreSolution.Core.Application.Products.Commands
{
    public class DeleteProductCommand : IRequest
    {
        public Guid Id { get; }

        public DeleteProductCommand(Guid id)
        {
            Id = id;
        }
    }
}
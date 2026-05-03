using MediatR;
using System;

namespace StoreSolution.Core.Application.Products.Commands
{
    public class CreateProductCommand : IRequest<Guid>
    {
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; }

        public CreateProductCommand(string name, decimal price, string category)
        {
            Name = name;
            Price = price;
            Category = category;
        }
    }
}
using MediatR;
using StoreSolution.Core.Application.Abstractions;
using StoreSolution.Core.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoreSolution.Core.Application.Products.Commands
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Name, request.Price, request.Category);
            await _productRepository.AddAsync(product);
            return product.Id;
        }
    }
}
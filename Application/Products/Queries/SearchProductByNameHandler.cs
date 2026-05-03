using MediatR;
using StoreSolution.Core.Application.Abstractions;
using StoreSolution.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoreSolution.Core.Application.Products.Queries
{
    public class SearchProductByNameHandler : IRequestHandler<SearchProductByNameQuery, List<Product>>
    {
        private readonly IProductRepository _productRepository;

        public SearchProductByNameHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<Product>> Handle(SearchProductByNameQuery request, CancellationToken cancellationToken)
        {
            return await _productRepository.SearchByNameAsync(request.Name);
        }
    }
}
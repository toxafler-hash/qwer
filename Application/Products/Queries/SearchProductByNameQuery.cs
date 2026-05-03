using MediatR;
using StoreSolution.Core.Domain.Entities;
using System.Collections.Generic;

namespace StoreSolution.Core.Application.Products.Queries
{
    public class SearchProductByNameQuery : IRequest<List<Product>>
    {
        public string Name { get; }

        public SearchProductByNameQuery(string name)
        {
            Name = name;
        }
    }
}
using MediatR;
using StoreSolution.Core.Domain.Entities;
using System.Collections.Generic;

namespace StoreSolution.Core.Application.Products.Queries
{
    public class GetAllProductsQuery : IRequest<List<Product>>
    {
    }
}
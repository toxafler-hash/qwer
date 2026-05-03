using MediatR;
using StoreSolution.Core.Domain.Entities;
using System.Collections.Generic;

namespace StoreSolution.Core.Application.Sales.Queries
{
    public class GetAllSalesQuery : IRequest<List<Sale>>
    {
    }
}
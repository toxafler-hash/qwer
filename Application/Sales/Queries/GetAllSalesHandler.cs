using MediatR;
using StoreSolution.Core.Application.Abstractions;
using StoreSolution.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoreSolution.Core.Application.Sales.Queries
{
    public class GetAllSalesHandler : IRequestHandler<GetAllSalesQuery, List<Sale>>
    {
        private readonly ISaleRepository _saleRepository;

        public GetAllSalesHandler(ISaleRepository saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task<List<Sale>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
        {
            return await _saleRepository.GetAllAsync();
        }
    }
}
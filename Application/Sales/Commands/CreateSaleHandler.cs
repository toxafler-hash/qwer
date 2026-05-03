using MediatR;
using StoreSolution.Core.Application.Abstractions;
using StoreSolution.Core.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoreSolution.Core.Application.Sales.Commands
{
    public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, Guid>
    {
        private readonly ISaleRepository _saleRepository;

        public CreateSaleHandler(ISaleRepository saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task<Guid> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = new Sale(request.Description, request.StartDate, request.EndDate, request.DiscountPercent);
            await _saleRepository.AddAsync(sale);
            return sale.Id;
        }
    }
}
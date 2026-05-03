using MediatR;
using StoreSolution.Core.Application.Abstractions;
using System.Threading;
using System.Threading.Tasks;

namespace StoreSolution.Core.Application.Sales.Commands
{
    public class DeleteSaleHandler : IRequestHandler<DeleteSaleCommand>
    {
        private readonly ISaleRepository _saleRepository;

        public DeleteSaleHandler(ISaleRepository saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task<Unit> Handle(DeleteSaleCommand request, CancellationToken cancellationToken)
        {
            await _saleRepository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
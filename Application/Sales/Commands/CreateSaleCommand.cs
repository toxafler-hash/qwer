using MediatR;
using System;

namespace StoreSolution.Core.Application.Sales.Commands
{
    public class CreateSaleCommand : IRequest<Guid>
    {
        public string Description { get; }
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }
        public decimal DiscountPercent { get; }

        public CreateSaleCommand(string description, DateTime startDate, DateTime endDate, decimal discountPercent)
        {
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            DiscountPercent = discountPercent;
        }
    }
}
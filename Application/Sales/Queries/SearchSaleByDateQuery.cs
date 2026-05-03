using MediatR;
using StoreSolution.Core.Domain.Entities;
using System;
using System.Collections.Generic;

namespace StoreSolution.Core.Application.Sales.Queries
{
    public class SearchSaleByDateQuery : IRequest<List<Sale>>
    {
        public DateTime Date { get; }

        public SearchSaleByDateQuery(DateTime date)
        {
            Date = date;
        }
    }
}
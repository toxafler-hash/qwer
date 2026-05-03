using System;
using System.Collections.Generic;

namespace StoreSolution.Core.Domain.Entities
{
    public class Sale
    {
        public Guid Id { get; private set; }
        public string Description { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public decimal DiscountPercent { get; private set; }
        public List<Guid> ProductIds { get; private set; }

        public Sale(string description, DateTime startDate, DateTime endDate, decimal discountPercent)
        {
            Id = Guid.NewGuid();
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            DiscountPercent = discountPercent;
            ProductIds = new List<Guid>();
        }
    }
}
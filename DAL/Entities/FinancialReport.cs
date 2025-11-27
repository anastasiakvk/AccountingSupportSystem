using System;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Entities
{
    public class FinancialReport
    {
        public int ReportID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public float TotalBalance { get; set; }

        public ICollection<FinancialOperation> FinancialOperations { get; set; }
    }
}
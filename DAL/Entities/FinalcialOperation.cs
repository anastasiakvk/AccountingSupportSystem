using System;

namespace AECAccountingSystem.DAL.Entities
{
    public class FinancialOperation
    {
        public int OperationID { get; set; }
        public float Amount { get; set; }
        public DateTime Date { get; set; }
        public string Details { get; set; }
        public string Type { get; set; }

        public FinancialReport FinancialReport { get; set; }
        public PrimaryDocument PrimaryDocument { get; set; }
    }
}
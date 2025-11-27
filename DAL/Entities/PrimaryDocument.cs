using System;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Entities
{
    public class PrimaryDocument
    {
        public int DocumentID { get; set; }
        public DateTime CreationDate { get; set; }
        public string DocumentType { get; set; }
        public string Content { get; set; }

        public ICollection<FinancialOperation> FinancialOperations { get; set; }
    }
}
using AECAccountingSystem.DAL.EF;
using AECAccountingSystem.DAL.Entities;
using AECAccountingSystem.DAL.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace AECAccountingSystem.DAL.Repositories.Impl
{
    public class FinancialOperationRepository : BaseRepository<FinancialOperation>, IFinancialOperationRepository
    {
        internal FinancialOperationRepository(AECAccountingContext context) : base(context)
        {
        }

        public IEnumerable<FinancialOperation> GetOperationsByType(string type)
        {
            return Find(op => op.Type == type);
        }
    }
}
using AECAccountingSystem.DAL.Entities;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Repositories.Interfaces
{
    public interface IFinancialOperationRepository : IRepository<FinancialOperation>
    {
        IEnumerable<FinancialOperation> GetOperationsByType(string type);
    }
}
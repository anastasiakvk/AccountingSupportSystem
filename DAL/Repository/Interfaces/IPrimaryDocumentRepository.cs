using AECAccountingSystem.DAL.Entities;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Repositories.Interfaces
{
    public interface IPrimaryDocumentRepository : IRepository<PrimaryDocument>
    {
        IEnumerable<PrimaryDocument> GetDocumentsByType(string documentType);
    }
}
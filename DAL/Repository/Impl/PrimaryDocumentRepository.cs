using AECAccountingSystem.DAL.EF;
using AECAccountingSystem.DAL.Entities;
using AECAccountingSystem.DAL.Repositories.Interfaces;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Repositories.Impl
{
    public class PrimaryDocumentRepository : BaseRepository<PrimaryDocument>, IPrimaryDocumentRepository
    {
        internal PrimaryDocumentRepository(AECAccountingContext context) : base(context)
        {
        }

        public IEnumerable<PrimaryDocument> GetDocumentsByType(string documentType)
        {
            return Find(d => d.DocumentType == documentType);
        }
    }
}
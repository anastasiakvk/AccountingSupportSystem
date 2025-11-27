using AECAccountingSystem.DAL.Repositories.Interfaces;
using System;

namespace AECAccountingSystem.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IFinancialOperationRepository Operations { get; }
        IFinancialReportRepository Reports { get; }
        IPrimaryDocumentRepository PrimaryDocuments { get; }
        void Save();
    }
}
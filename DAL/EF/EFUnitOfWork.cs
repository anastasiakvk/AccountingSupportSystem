using AECAccountingSystem.DAL.EF;
using AECAccountingSystem.DAL.Repositories.Interfaces;
using AECAccountingSystem.DAL.Repositories.Impl;
using AECAccountingSystem.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;

namespace AECAccountingSystem.DAL.EF
{
    public class EFUnitOfWork : IUnitOfWork
    {
        private AECAccountingContext db;
        private FinancialOperationRepository operationRepository;
        private FinancialReportRepository reportRepository;
        private PrimaryDocumentRepository primaryDocumentRepository; 

        public EFUnitOfWork(DbContextOptions<AECAccountingContext> options)
        {
            db = new AECAccountingContext(options);
        }

        public IFinancialOperationRepository Operations
        {
            get
            {
                if (operationRepository == null)
                    operationRepository = new FinancialOperationRepository(db);
                return operationRepository;
            }
        }

        public IFinancialReportRepository Reports
        {
            get
            {
                if (reportRepository == null)
                    reportRepository = new FinancialReportRepository(db);
                return reportRepository;
            }
        }

        public IPrimaryDocumentRepository PrimaryDocuments
        {
            get
            {
                if (primaryDocumentRepository == null)
                    primaryDocumentRepository = new PrimaryDocumentRepository(db);
                return primaryDocumentRepository;
            }
        }

        public void Save()
        {
            db.SaveChanges();
        }

        private bool disposed = false;

        public virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    db.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
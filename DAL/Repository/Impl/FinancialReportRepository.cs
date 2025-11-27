using AECAccountingSystem.DAL.EF;
using AECAccountingSystem.DAL.Entities;
using AECAccountingSystem.DAL.Repositories.Interfaces;
using System;
using System.Linq;

namespace AECAccountingSystem.DAL.Repositories.Impl
{
    public class FinancialReportRepository : BaseRepository<FinancialReport>, IFinancialReportRepository
    {
        internal FinancialReportRepository(AECAccountingContext context) : base(context)
        {
        }

        public FinancialReport GetReportByPeriod(DateTime startDate, DateTime endDate)
        {
            return Find(r => r.StartDate >= startDate && r.EndDate <= endDate).FirstOrDefault();
        }
    }
}
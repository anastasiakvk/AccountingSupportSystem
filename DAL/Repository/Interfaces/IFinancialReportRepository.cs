using AECAccountingSystem.DAL.Entities;
using System;
using System.Collections.Generic;

namespace AECAccountingSystem.DAL.Repositories.Interfaces
{
    public interface IFinancialReportRepository : IRepository<FinancialReport>
    {
        FinancialReport GetReportByPeriod(DateTime startDate, DateTime endDate);
    }
}
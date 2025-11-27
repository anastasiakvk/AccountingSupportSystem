namespace AECAccountingSystem.DAL.Entities
{
    public class Budget
    {
        public int BudgetYear { get; set; }
        public float TotalLimit { get; set; }
        public float SpentAmount { get; set; }
    }
}
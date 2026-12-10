using System.ComponentModel;

namespace AdvancedBudgetManager.utils.enums {
    public enum AppIcon {
        [Description("Budget summary")]
        BudgetSummary,

        [Description("Incomes")]
        Incomes,

        [Description("Expenses")]
        Expenses,

        [Description("Debts")]
        Debts,

        [Description("Savings")]
        Savings,

        [Description("Data insertion")]
        DataInsertion,

        [Description("RegularDataInsertion")]
        RegularDataInsertion,

        [Description("BulkDataInsertion")]
        BulkDataInsertion
    }
}

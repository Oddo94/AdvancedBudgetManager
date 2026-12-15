using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.service.query;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AdvancedBudgetManager.view_model {
    public partial class IncomesRegularInsertionViewModel : ObservableValidator {

        [ObservableProperty]
        public long incomeTypeId;
        private IncomeTypeQueryService incomeTypeQueryService;


        [ObservableProperty]
        public List<IncomeTypeDto> incomeTypesList;

        public IncomesRegularInsertionViewModel([NotNull] IncomeTypeQueryService incomeTypeQueryService) {
            this.incomeTypeQueryService = incomeTypeQueryService;

            this.incomeTypesList = incomeTypeQueryService.GetAllIncomeTypes();
        }
    }
}

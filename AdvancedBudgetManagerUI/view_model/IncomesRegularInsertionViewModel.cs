using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.model.response;
using AdvancedBudgetManagerCore.service.app;
using AdvancedBudgetManagerCore.service.query;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace AdvancedBudgetManager.view_model {
    public partial class IncomesRegularInsertionViewModel : ObservableValidator {

        [ObservableProperty]
        public string name;

        [ObservableProperty]
        public int value;

        [ObservableProperty]
        public int incomeTypeId;

        [ObservableProperty]
        public DateTime date;

        public List<IncomeTypeDto> incomeTypesList;

        private IncomeTypeQueryService incomeTypeQueryService;

        private IncomeService incomeService;

        private GenericResponse incomeServiceResponse;

        public IncomesRegularInsertionViewModel([NotNull] IncomeTypeQueryService incomeTypeQueryService, [NotNull] IncomeService incomeService) {
            this.incomeTypeQueryService = incomeTypeQueryService;
            this.incomeService = incomeService;

            this.incomeTypesList = incomeTypeQueryService.GetAllIncomeTypes();
        }

        [RelayCommand]
        public async Task InsertIncome() {
            IncomeTypeDto? incomeType = incomeTypesList.Find(x => x.Id == this.IncomeTypeId);
            IncomeDto incomeDto = new IncomeDto(this.Name, incomeType, this.Value, this.Date);

            incomeServiceResponse = await incomeService.InsertIncomeAsync(incomeDto);
        }
    }
}

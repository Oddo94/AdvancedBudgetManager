using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.model.response;
using AdvancedBudgetManagerCore.service.app;
using AdvancedBudgetManagerCore.service.query;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace AdvancedBudgetManager.view_model {
    public partial class IncomesRegularInsertionViewModel : ObservableValidator {

        [ObservableProperty]
        public string name;

        [ObservableProperty]
        public string value;

        [ObservableProperty]
        public int incomeTypeId;

        [ObservableProperty]
        public DateTimeOffset date;

        public List<IncomeTypeDto> incomeTypesList;

        private IncomeTypeQueryService incomeTypeQueryService;

        private IncomeService incomeService;

        private GenericResponse incomeServiceResponse;

        public IncomesRegularInsertionViewModel([NotNull] IncomeTypeQueryService incomeTypeQueryService, [NotNull] IncomeService incomeService) {
            this.incomeTypeQueryService = incomeTypeQueryService;
            this.incomeService = incomeService;

            this.Date = DateTime.Now;
            this.incomeTypesList = incomeTypeQueryService.GetAllIncomeTypes();
        }

        [RelayCommand]
        public async Task InsertIncome() {
            bool isConfirmed = await WeakReferenceMessenger.Default.Send(new UserConfirmationMessage("Data insertion", $"Are you sure that you want to save the income \"{this.Name}\"?"));

            if (!isConfirmed) {
                return;
            }


            IncomeTypeDto? incomeType = incomeTypesList.Find(x => x.Id == this.IncomeTypeId);
            IncomeDto incomeDto = new IncomeDto(this.Name, incomeType, Convert.ToInt32(this.Value), this.Date.Date);

            incomeServiceResponse = await incomeService.InsertIncomeAsync(incomeDto);

            await WeakReferenceMessenger.Default.Send(new UserInfoMessage("Data insertion", incomeServiceResponse.ResponseMessage));
        }

        public void ResetInputFields() {
            //List<Control> inputFields = new List<Control>() { };
        }
    }
}

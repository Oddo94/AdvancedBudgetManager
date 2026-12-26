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
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace AdvancedBudgetManager.view_model {
    public partial class IncomesRegularInsertionViewModel : ObservableValidator {

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [NotifyCanExecuteChangedFor(nameof(InsertIncomeCommand))]
        [Required(ErrorMessage = "The income name is required.")]
        public string name;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [NotifyCanExecuteChangedFor(nameof(InsertIncomeCommand))]
        [Required(ErrorMessage = "The income value is required.")]
        public string value;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [NotifyCanExecuteChangedFor(nameof(InsertIncomeCommand))]
        [Required(ErrorMessage = "The income type is required.")]
        public int? incomeTypeId;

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
            this.IncomeTypeId = null;

            ValidateAllProperties();
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        public async Task InsertIncome() {
            ValidateAllProperties();
            if (HasErrors) {
                return;
            }

            bool isConfirmed = await WeakReferenceMessenger.Default.Send(new UserConfirmationMessage("Data insertion", $"Are you sure that you want to save the income \"{this.Name}\"?"));

            if (!isConfirmed) {
                return;
            }


            IncomeTypeDto? incomeType = incomeTypesList.Find(x => x.Id == this.IncomeTypeId);
            IncomeDto incomeDto = new IncomeDto(this.Name, incomeType, Convert.ToInt32(this.Value), this.Date.Date);

            incomeServiceResponse = await incomeService.InsertIncomeAsync(incomeDto);

            await WeakReferenceMessenger.Default.Send(new UserInfoMessage("Data insertion", incomeServiceResponse.ResponseMessage));

            //if (incomeServiceResponse.ResultCode == AdvancedBudgetManagerCore.utils.enums.ResultCode.Ok) {
            //    ResetForm();
            //}
        }

        private bool CanSave() {
            return !HasErrors;
        }

        public void ResetForm() {
            this.Date = DateTime.Now;
            this.Name = String.Empty;
            this.Value = String.Empty;
            this.IncomeTypeId = null;
        }

        public void SetIncomeTypeId(object? value) {
            IncomeTypeId = value as int?;
        }
    }
}

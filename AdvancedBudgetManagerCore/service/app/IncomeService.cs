using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.model.entity;
using AdvancedBudgetManagerCore.model.response;
using AdvancedBudgetManagerCore.repository;
using AdvancedBudgetManagerCore.utils.enums;
using System;
using System.Threading.Tasks;

namespace AdvancedBudgetManagerCore.service.app {
    public class IncomeService {
        private IIncomeRepository incomeRepository;

        private IUserSessionService userSessionService;

        private GenericResponse incomeServiceResponse;

        public IncomeService(IIncomeRepository incomeRepository, IUserSessionService userSessionService) {
            this.incomeRepository = incomeRepository;
            this.userSessionService = userSessionService;
        }

        public async Task<GenericResponse> InsertIncomeAsync(IncomeDto incomeDto) {
            if (incomeDto == null) {
                throw new ArgumentException("The inserted user cannot be null!");
            }

            try {
                int userId = userSessionService.AuthenticatedUser.UserId;

                Income income = new Income(userId, incomeDto.Name, incomeDto.Type.Id, incomeDto.Value, incomeDto.Date);
                int insertedIncomeId = await incomeRepository.InsertAsync(income);

                incomeServiceResponse = new GenericResponse(ResultCode.Ok, $"The income \"{incomeDto.Name}\" was successfully inserted.");
            } catch (SystemException ex) {
                incomeServiceResponse = new GenericResponse(ResultCode.Error, "Failed to insert the income \"{incomeDto.Name}\".");
                throw new SystemException(ex.Message);
            }

            return incomeServiceResponse;
        }
    }
}

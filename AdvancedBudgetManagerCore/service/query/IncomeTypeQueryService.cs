using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.utils.database;
using AdvancedBudgetManagerCore.utils.enums;
using AdvancedBudgetManagerCore.utils.exception;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace AdvancedBudgetManagerCore.service.query {
    public class IncomeTypeQueryService {
        /// <summary>
        /// The database connection used for retrieving the data.
        /// </summary>
        private IDatabaseConnection dbConnection;

        /// <summary>
        /// The query used for retrieving the income types list.
        /// </summary>
        private string getAllIncomeTypesQuery = @"SELECT typeID, typeName FROM income_types ORDER BY typeName";

        public IncomeTypeQueryService([NotNull] IDatabaseConnection dbConnection) {
            this.dbConnection = dbConnection;
        }


        public List<IncomeTypeDto> GetAllIncomeTypes() {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getAllIncomeTypesCommand = new MySqlCommand(getAllIncomeTypesQuery, conn);

                    conn.Open();

                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getAllIncomeTypesCommand);
                    DataTable retrievedIncomeTypes = new DataTable();

                    dataAdapter.Fill(retrievedIncomeTypes);

                    List<IncomeTypeDto> incomeTypes = new List<IncomeTypeDto>();
                    foreach (DataRow incomeTypeRow in retrievedIncomeTypes.Rows) {
                        long id = -1;
                        string name = String.Empty;

                        long.TryParse(incomeTypeRow.ItemArray[0].ToString(), out id);
                        name = incomeTypeRow.ItemArray[1]?.ToString() ?? String.Empty;

                        IncomeTypeDto incomeTypeDto = new IncomeTypeDto(id, name);

                        incomeTypes.Add(incomeTypeDto);
                    }

                    return incomeTypes;
                } catch (MySqlException ex) {
                    int errorCode = ex.Number;
                    String message;

                    if (errorCode == 1042) {
                        message = "Unable to connect to the database! Please check the connection and try again.";
                    } else {
                        message = "An error occurred while retrieving data! Please try again.";
                    }

                    throw new AdvancedBudgetManagerException(ExceptionCategory.Persistence, message, ex);
                }
            }
        }
    }
}

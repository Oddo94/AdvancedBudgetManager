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
        private string getAllIncomeTypesQuery = @"SELECT typeName FROM income_types ORDER BY typeName";

        public IncomeTypeQueryService([NotNull] IDatabaseConnection dbConnection) {
            this.dbConnection = dbConnection;
        }


        public List<string> GetAllIncomeTypes() {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getAllIncomeTypesCommand = new MySqlCommand(getAllIncomeTypesQuery, conn);

                    conn.Open();

                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getAllIncomeTypesCommand);
                    DataTable retrievedIncomeTypes = new DataTable();

                    dataAdapter.Fill(retrievedIncomeTypes);

                    List<string> incomeTypes = new List<string>();
                    foreach (DataRow incomeTypeRow in retrievedIncomeTypes.Rows) {
                        string incomeType = incomeTypeRow.ItemArray[0]?.ToString() ?? String.Empty;
                        incomeTypes.Add(incomeType);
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

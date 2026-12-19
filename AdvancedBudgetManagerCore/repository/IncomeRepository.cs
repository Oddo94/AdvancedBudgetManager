using AdvancedBudgetManagerCore.model.entity;
using AdvancedBudgetManagerCore.utils.database;
using AdvancedBudgetManagerCore.utils.enums;
using AdvancedBudgetManagerCore.utils.exception;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace AdvancedBudgetManagerCore.repository {
    /// <summary>
    /// Repository class used for managing the income operations that require database interaction.
    /// </summary>
    public class IncomeRepository : IIncomeRepository {
        private IDatabaseConnection dbConnection;
        private string sqlStatementGetIncomesByUserIdAndDateInterval = "SELECT incomeID, user_ID, name, incomeType, value, date FROM incomes WHERE user_ID = @userId AND date BETWEEN @startDate AND @endDate";

        private string insertIncomeQuery = "INSERT INTO incomes(user_ID, name, incomeType, value, date) VALUES(@userId, @name, @incomeType, @value, @date)";

        /// <summary>
        /// Initializes a new instance of the <see cref="IncomeRepository"/> based on the provided database connection.
        /// </summary>
        /// <param name="dbConnection">The database connection used for retrieving the data.</param>
        public IncomeRepository(IDatabaseConnection dbConnection) {
            this.dbConnection = dbConnection;
        }

        /// <inheritdoc/>
        public bool Delete(long id) {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public IEnumerable<Income> GetAll() {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public List<Income> GetAllLikeName(long userId, string name) {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public Income GetById(long id) {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public Income GetByName(long userId, string name) {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public List<Income> GetByUserIdAndDateInterval(int userId, DateTime startDate, DateTime endDate) {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getIncomesByUserIdAndDateIntervalCommand = new MySqlCommand(sqlStatementGetIncomesByUserIdAndDateInterval, conn);
                    getIncomesByUserIdAndDateIntervalCommand.Parameters.AddWithValue("@userId", userId);
                    getIncomesByUserIdAndDateIntervalCommand.Parameters.Add("@startDate", MySqlDbType.Date).Value = startDate;
                    getIncomesByUserIdAndDateIntervalCommand.Parameters.Add("@endDate", MySqlDbType.Date).Value = endDate;

                    conn.Open();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getIncomesByUserIdAndDateIntervalCommand);
                    DataTable retrievedIncomes = new DataTable();

                    dataAdapter.Fill(retrievedIncomes);

                    List<Income> incomesList = new List<Income>();
                    foreach (DataRow incomeRow in retrievedIncomes.Rows) {
                        int incomeId = -1;
                        int retrievedUserId = -1;
                        string name = string.Empty;
                        int incomeType = -1;
                        int value = -1;
                        DateTime date = DateTime.MinValue;

                        int.TryParse(incomeRow.ItemArray[0].ToString(), out incomeId);
                        int.TryParse(incomeRow.ItemArray[1].ToString(), out retrievedUserId);
                        name = incomeRow.ItemArray[2].ToString();
                        int.TryParse(incomeRow.ItemArray[3].ToString(), out incomeType);
                        int.TryParse(incomeRow.ItemArray[4].ToString(), out value);
                        date = DateTime.Parse(incomeRow.ItemArray[5].ToString());
                        Income income = new Income(incomeId, userId, name, incomeType, value, date);

                        incomesList.Add(income);
                    }

                    return incomesList;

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

        /// <inheritdoc/>
        public async Task<int> InsertAsync(Income entity) {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {

                try {
                    MySqlCommand insertIncomeCommand = new MySqlCommand(insertIncomeQuery, conn);
                    insertIncomeCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = entity.UserId;
                    insertIncomeCommand.Parameters.Add("@name", MySqlDbType.VarChar).Value = entity.Name;
                    insertIncomeCommand.Parameters.Add("@incomeType", MySqlDbType.Int32).Value = entity.Type;
                    insertIncomeCommand.Parameters.Add("@value", MySqlDbType.Int32).Value = entity.Value;
                    insertIncomeCommand.Parameters.Add("@date", MySqlDbType.Date).Value = entity.Date;

                    conn.Open();

                    await insertIncomeCommand.ExecuteNonQueryAsync();

                    return Convert.ToInt32(insertIncomeCommand.LastInsertedId);

                } catch (MySqlException ex) {
                    int errorCode = ex.Number;
                    String message;

                    if (errorCode == 1042) {
                        message = "Unable to connect to the database! Please check the connection and try again.";
                    } else {
                        message = "An error occurred while inserting data! Please try again.";
                    }

                    throw new AdvancedBudgetManagerException(ExceptionCategory.Persistence, message, ex);
                }
            }
        }

        /// <inheritdoc/>
        public Income Update(Income entity) {
            throw new NotImplementedException();
        }
    }
}

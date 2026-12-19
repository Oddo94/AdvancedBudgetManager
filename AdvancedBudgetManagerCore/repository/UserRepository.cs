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
    /// Repository class used for managing the user operations that require database interaction.
    /// </summary>
    public class UserRepository : IUserRepository {
        private IDatabaseConnection dbConnection;
        private String sqlStatementCreateNewUser = @"INSERT INTO users(username, salt, password, email) VALUES(@userName, @salt, @hashCode, @emailAddress)";
        private String sqlStatementGetUserByEmail = "SELECT userID, username, salt, password, email from users where email = @emailAddress";
        private String sqlStatementGetUserByUserName = "SELECT userID, username, salt, password, email from users where username = @userName";
        private String sqlStatementGetUserById = "SELECT userID, username, salt, password, email from users where userId = @userId";
        private String sqlStatementUpdateUser = "UPDATE users SET username = @userName, salt = @salt, password = @hashCode, email = @emailAddress WHERE userID = @userId";

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> based on the provided database connection.
        /// </summary>
        /// <param name="dbConnection">The database connection used for retrieving the data.</param>
        public UserRepository(IDatabaseConnection dbConnection) {
            this.dbConnection = dbConnection;
        }

        /// <inherithdoc/>
        public User GetById(long id) {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getUserByIdCommand = new MySqlCommand(sqlStatementGetUserById, conn);
                    getUserByIdCommand.Parameters.AddWithValue("@userId", id);

                    conn.Open();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getUserByIdCommand);
                    DataTable userInfo = new DataTable();

                    dataAdapter.Fill(userInfo);

                    User user = new User();
                    if (userInfo.Rows.Count > 0) {
                        int userId;
                        bool parseResult = int.TryParse(userInfo.Rows[0].ItemArray[0].ToString(), out userId);
                        string userName = userInfo.Rows[0].ItemArray[1].ToString();
                        byte[] salt = (byte[])userInfo.Rows[0].ItemArray[2];
                        string storedHash = userInfo.Rows[0].ItemArray[3].ToString();
                        string email = userInfo.Rows[0].ItemArray[4].ToString();

                        user = new User(userId, userName, salt, storedHash, email);
                    } else {
                        user = null;
                    }

                    return user;

                } catch (MySqlException ex) {
                    int errorCode = ex.Number;
                    String message;

                    if (errorCode == 1042) {
                        message = "Unable to connect to the database! Please check the connection and try again.";
                    } else {
                        message = "An error occurred while retrieving data! Please try again.";
                    }

                    throw new SystemException(message);
                }
            }
        }

        /// <inheritdoc/>
        public User GetByEmail(string emailAddress) {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getUserByEmailCommand = new MySqlCommand(sqlStatementGetUserByEmail, conn);
                    getUserByEmailCommand.Parameters.AddWithValue("@emailAddress", emailAddress);

                    conn.Open();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getUserByEmailCommand);
                    DataTable userInfo = new DataTable();

                    dataAdapter.Fill(userInfo);

                    User user = new User();
                    if (userInfo.Rows.Count > 0) {
                        int userId = -1;
                        bool parseResult = int.TryParse(userInfo.Rows[0].ItemArray[0].ToString(), out userId);
                        string name = userInfo.Rows[0].ItemArray[1].ToString();
                        byte[] salt = (byte[])userInfo.Rows[0].ItemArray[2];
                        string storedHash = userInfo.Rows[0].ItemArray[3].ToString();
                        string email = userInfo.Rows[0].ItemArray[4].ToString();

                        user = new User(userId, name, salt, storedHash, email);
                    } else {
                        user = null;
                    }

                    return user;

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
        public User GetByUserName(string userName) {
            using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                try {
                    MySqlCommand getUserByUserNameCommand = new MySqlCommand(sqlStatementGetUserByUserName, conn);
                    getUserByUserNameCommand.Parameters.AddWithValue("@userName", userName);

                    conn.Open();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(getUserByUserNameCommand);
                    DataTable userInfo = new DataTable();

                    dataAdapter.Fill(userInfo);

                    User user = new User();

                    if (userInfo.Rows.Count > 0) {
                        int userId = -1;
                        bool parseResult = int.TryParse(userInfo.Rows[0].ItemArray[0].ToString(), out userId);
                        string name = userInfo.Rows[0].ItemArray[1].ToString();
                        byte[] salt = (byte[])userInfo.Rows[0].ItemArray[2];
                        string storedHash = userInfo.Rows[0].ItemArray[3].ToString();
                        string email = userInfo.Rows[0].ItemArray[4].ToString();

                        user = new User(userId, name, salt, storedHash, email);
                    } else {
                        user = null;
                    }

                    return user;

                } catch (MySqlException ex) {
                    int errorCode = ex.Number;
                    String message;

                    if (errorCode == 1042) {
                        message = "Unable to connect to the database! Please check the connection and try again.";
                    } else {
                        message = "An error occurred while retrieving data! Please try again.";
                    }

                    throw new SystemException(message);
                }
            }
        }

        /// <inheritdoc/>
        public async Task<int> InsertAsync(User user) {
            long generatedUserId;

            try {
                using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {

                    MySqlCommand insertUserCommand = new MySqlCommand(sqlStatementCreateNewUser);
                    insertUserCommand.Parameters.AddWithValue("@userName", user.UserName);
                    insertUserCommand.Parameters.AddWithValue("@salt", user.Salt);
                    insertUserCommand.Parameters.AddWithValue("@hashCode", user.PasswordHash);
                    insertUserCommand.Parameters.AddWithValue("@emailAddress", user.EmailAddress);

                    insertUserCommand.Connection = conn;
                    conn.Open();

                    await insertUserCommand.ExecuteNonQueryAsync();

                    return Convert.ToInt32(insertUserCommand.LastInsertedId);//Check if it returns the correct ID

                    //User insertedUser = GetById(generatedUserId);

                    //return insertedUser;
                }
            } catch (MySqlException ex) {
                int errorCode = ex.ErrorCode;
                String message;

                if (errorCode == 1042) {
                    message = "Unable to connect to the database! Please check the connection and try again.";
                } else {
                    message = "An error occurred during user creation! Please try again.";
                }

                throw new SystemException(message);
            }
        }

        /// <inheritdoc/>
        public IEnumerable<User> GetAll() {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public User Update(User user) {
            try {
                using (MySqlConnection conn = (MySqlConnection)dbConnection.GetConnection()) {
                    MySqlCommand updateUserCommand = new MySqlCommand(sqlStatementUpdateUser);
                    updateUserCommand.Parameters.AddWithValue("@userName", user.UserName);
                    updateUserCommand.Parameters.AddWithValue("@salt", user.Salt);
                    updateUserCommand.Parameters.AddWithValue("@hashCode", user.PasswordHash);
                    updateUserCommand.Parameters.AddWithValue("@emailAddress", user.EmailAddress);
                    updateUserCommand.Parameters.AddWithValue("@userId", user.UserId);

                    updateUserCommand.Connection = conn;
                    conn.Open();

                    updateUserCommand.ExecuteNonQuery();

                    User updatedUser = GetById(user.UserId.GetValueOrDefault());

                    return updatedUser;
                }
            } catch (MySqlException ex) {
                int errorCode = ex.ErrorCode;
                String message;

                if (errorCode == 1042) {
                    message = "Unable to connect to the database! Please check the connection and try again.";
                } else {
                    message = "An error occurred during user update! Please try again.";
                }

                throw new AdvancedBudgetManagerException(ExceptionCategory.Persistence, message, ex);
            }
        }

        /// <inheritdoc/>
        public bool Delete(long id) {
            throw new NotImplementedException();
        }
    }
}

using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.model.misc;
using AdvancedBudgetManagerCore.service;
using AdvancedBudgetManagerCore.service.query;
using AdvancedBudgetManagerCore.utils.database;
using AdvancedBudgetManagerCore.utils.enums;
using AdvancedBudgetManagerTest.integration.utils;
using MySql.Data.MySqlClient;
using NSubstitute;
using Testcontainers.MySql;

namespace AdvancedBudgetManagerTest.integration.service {
    [TestClass]
    public class BudgetSummaryQueryServiceIntegrationTests {
        private static long validUserId = -1;
        private static String validEmailAddress = String.Empty;
        private static DateTime singleMonthValidStartDate = DateTime.Now;
        private static DateTime singleMonthValidEndDate = DateTime.Now;
        private static DateTime monthIntervalValidStartDate = DateTime.Now;
        private static DateTime monthIntervalValidEndDate = DateTime.Now;
        private static DateTime singleMonthInvalidStartDate = DateTime.Now;
        private static DateTime singleMonthInvalidEndDate = DateTime.Now;
        private static DateTime monthIntervalInvalidStartDate = DateTime.Now;
        private static DateTime monthIntervalInvalidEndDate = DateTime.Now;
        private static int bsSingleMonthIncomesTotalValue = 0;
        private static int bsSingleMonthExpensesTotalValue = 0;
        private static int bsSingleMonthDebtsTotalValue = 0;
        private static int bsSingleMonthSavingsTotalValue = 0;
        private static int bsMultipleMonthsIncomesTotalValue = 0;
        private static int bsMultipleMonthsExpensesTotalValue = 0;
        private static int bsMultipleMonthsDebtsTotalValue = 0;
        private static int bsMultipleMonthsSavingsTotalValue = 0;
        private static double bsSingleMonthIncomesTotalPercentage = 0.0;
        private static double bsSingleMonthExpensesTotalPercentage = 0.0;
        private static double bsSingleMonthDebtsTotalPercentage = 0.0;
        private static double bsSingleMonthSavingsTotalPercentage = 0.0;
        private static double bsMultipleMonthsIncomesTotalPercentage = 0.0;
        private static double bsMultipleMonthsExpensesTotalPercentage = 0.0;
        private static double bsMultipleMonthsDebtsTotalPercentage = 0.0;
        private static double bsMultipleMonthsSavingsTotalPercentage = 0.0;
        private static int day1TotalExpenses = 0;
        private static int day2TotalExpenses = 0;
        private static int day3TotalExpenses = 800;
        private static int day4TotalExpenses = 0;
        private static int day5TotalExpenses = 0;
        private static int day6TotalExpenses = 350;
        private static int day7TotalExpenses = 300;
        private static int day8TotalExpenses = 150;
        private static int day9TotalExpenses = 0;
        private static int day10TotalExpenses = 500;
        private static int day11TotalExpenses = 0;
        private static int day12TotalExpenses = 450;
        private static int day13TotalExpenses = 200;
        private static int day14TotalExpenses = 0;
        private static int day15TotalExpenses = 400;
        private static int day16TotalExpenses = 0;
        private static int day17TotalExpenses = 0;
        private static int day18TotalExpenses = 200;
        private static int day19TotalExpenses = 250;
        private static int day20TotalExpenses = 0;
        private static int day21TotalExpenses = 0;
        private static int day22TotalExpenses = 0;
        private static int day23TotalExpenses = 0;
        private static int day24TotalExpenses = 0;
        private static int day25TotalExpenses = 0;
        private static int day26TotalExpenses = 0;
        private static int day27TotalExpenses = 0;
        private static int day28TotalExpenses = 0;
        private static int day29TotalExpenses = 0;
        private static int day30TotalExpenses = 0;
        private static int day31TotalExpenses = 0;

        private static MySqlContainer mySqlDbContainer = null!;

        public TestContext TestContext { get; set; }

        [ClassInitialize]
        public static void SetupTestData(TestContext testContext) {
            try {
                //Initializes the database container
                IntegrationTestBase testBase = new IntegrationTestBase();
                testBase.Initialize().GetAwaiter().GetResult();

                //Retrieves the database container after initialization
                mySqlDbContainer = testBase.MySqlDbContainer;

                //Retrieves the database connection of the container for setting up the database
                MySqlConnection mySqlTestConnection =
                    new MySqlConnection(mySqlDbContainer.GetConnectionString());
                mySqlTestConnection.Open();

                //Creates the database tables
                DatabaseSchema.CreateAsync(mySqlTestConnection)
                    .GetAwaiter()
                    .GetResult();

                //Populates the database with data using the specified script file
                string budgetSummaryDataScriptPath = ".\\resources\\scripts\\insert_budget_summary_data.sql";
                DatabaseSeed.PopulateDb(budgetSummaryDataScriptPath, mySqlTestConnection)
                    .GetAwaiter()
                    .GetResult();

                //Note
                //Each test retrieves its own connection from the container because once this is used inside the test class it will automatically disposed inside the using block. Using a shared connection in this case would break the tests.

            } catch (Exception ex) {
                throw new Exception("Class initialization failed", ex);
            }

            validUserId = Convert.ToInt32(testContext.Properties["validUserId"]?.ToString() ?? String.Empty);
            validEmailAddress = testContext.Properties["validEmailAddress"]?.ToString() ?? String.Empty;
            DateTime.TryParse(testContext.Properties["singleMonthValidStartDate"]?.ToString() ?? String.Empty, out singleMonthValidStartDate);
            DateTime.TryParse(testContext.Properties["singleMonthValidEndDate"]?.ToString() ?? String.Empty, out singleMonthValidEndDate);
            DateTime.TryParse(testContext.Properties["monthIntervalValidStartDate"]?.ToString() ?? String.Empty, out monthIntervalValidStartDate);
            DateTime.TryParse(testContext.Properties["monthIntervalValidEndDate"]?.ToString() ?? String.Empty, out monthIntervalValidEndDate);
            DateTime.TryParse(testContext.Properties["singleMonthInvalidStartDate"]?.ToString() ?? String.Empty, out singleMonthInvalidStartDate);
            DateTime.TryParse(testContext.Properties["singleMonthInvalidEndDate"]?.ToString() ?? String.Empty, out singleMonthInvalidEndDate);
            DateTime.TryParse(testContext.Properties["monthIntervalInvalidStartDate"]?.ToString() ?? String.Empty, out monthIntervalInvalidStartDate);
            DateTime.TryParse(testContext.Properties["monthIntervalInvalidEndDate"]?.ToString() ?? String.Empty, out monthIntervalInvalidEndDate);
            bsSingleMonthIncomesTotalValue = Convert.ToInt32(testContext.Properties["bsSingleMonthIncomesTotalValue"]?.ToString() ?? String.Empty);
            bsSingleMonthIncomesTotalPercentage = Convert.ToDouble(testContext.Properties["bsSingleMonthIncomesTotalPercentage"]?.ToString() ?? String.Empty);
            bsSingleMonthExpensesTotalValue = Convert.ToInt32(testContext.Properties["bsSingleMonthExpensesTotalValue"]?.ToString() ?? String.Empty);
            bsSingleMonthExpensesTotalPercentage = Convert.ToDouble(testContext.Properties["bsSingleMonthExpensesTotalPercentage"]?.ToString() ?? String.Empty);
            bsSingleMonthDebtsTotalValue = Convert.ToInt32(testContext.Properties["bsSingleMonthDebtsTotalValue"]?.ToString() ?? String.Empty);
            bsSingleMonthDebtsTotalPercentage = Convert.ToDouble(testContext.Properties["bsSingleMonthDebtsTotalPercentage"]?.ToString() ?? String.Empty);
            bsSingleMonthSavingsTotalValue = Convert.ToInt32(testContext.Properties["bsSingleMonthSavingsTotalValue"]?.ToString() ?? String.Empty);
            bsSingleMonthSavingsTotalPercentage = Convert.ToDouble(testContext.Properties["bsSingleMonthSavingsTotalPercentage"]?.ToString() ?? String.Empty);
            bsMultipleMonthsIncomesTotalValue = Convert.ToInt32(testContext.Properties["bsMultipleMonthsIncomesTotalValue"]?.ToString() ?? String.Empty);
            bsMultipleMonthsIncomesTotalPercentage = Convert.ToDouble(testContext.Properties["bsMultipleMonthsIncomesTotalPercentage"]?.ToString() ?? String.Empty);
            bsMultipleMonthsExpensesTotalValue = Convert.ToInt32(testContext.Properties["bsMultipleMonthsExpensesTotalValue"]?.ToString() ?? String.Empty);
            bsMultipleMonthsExpensesTotalPercentage = Convert.ToDouble(testContext.Properties["bsMultipleMonthsExpensesTotalPercentage"]?.ToString() ?? String.Empty);
            bsMultipleMonthsDebtsTotalValue = Convert.ToInt32(testContext.Properties["bsMultipleMonthsDebtsTotalValue"]?.ToString() ?? String.Empty);
            bsMultipleMonthsDebtsTotalPercentage = Convert.ToDouble(testContext.Properties["bsMultipleMonthsDebtsTotalPercentage"]?.ToString() ?? String.Empty);
            bsMultipleMonthsSavingsTotalValue = Convert.ToInt32(testContext.Properties["bsMultipleMonthsSavingsTotalValue"]?.ToString() ?? String.Empty);
            bsMultipleMonthsSavingsTotalPercentage = Convert.ToDouble(testContext.Properties["bsMultipleMonthsSavingsTotalPercentage"]?.ToString() ?? String.Empty);
            day1TotalExpenses = Convert.ToInt32(testContext.Properties["day1TotalExpenses"]?.ToString() ?? String.Empty);
            day2TotalExpenses = Convert.ToInt32(testContext.Properties["day2TotalExpenses"]?.ToString() ?? String.Empty);
            day3TotalExpenses = Convert.ToInt32(testContext.Properties["day3TotalExpenses"]?.ToString() ?? String.Empty);
            day4TotalExpenses = Convert.ToInt32(testContext.Properties["day4TotalExpenses"]?.ToString() ?? String.Empty);
            day5TotalExpenses = Convert.ToInt32(testContext.Properties["day5TotalExpenses"]?.ToString() ?? String.Empty);
            day6TotalExpenses = Convert.ToInt32(testContext.Properties["day6TotalExpenses"]?.ToString() ?? String.Empty);
            day7TotalExpenses = Convert.ToInt32(testContext.Properties["day7TotalExpenses"]?.ToString() ?? String.Empty);
            day8TotalExpenses = Convert.ToInt32(testContext.Properties["day8TotalExpenses"]?.ToString() ?? String.Empty);
            day9TotalExpenses = Convert.ToInt32(testContext.Properties["day9TotalExpenses"]?.ToString() ?? String.Empty);
            day10TotalExpenses = Convert.ToInt32(testContext.Properties["day10TotalExpenses"]?.ToString() ?? String.Empty);
            day11TotalExpenses = Convert.ToInt32(testContext.Properties["day11TotalExpenses"]?.ToString() ?? String.Empty);
            day12TotalExpenses = Convert.ToInt32(testContext.Properties["day12TotalExpenses"]?.ToString() ?? String.Empty);
            day13TotalExpenses = Convert.ToInt32(testContext.Properties["day13TotalExpenses"]?.ToString() ?? String.Empty);
            day14TotalExpenses = Convert.ToInt32(testContext.Properties["day14TotalExpenses"]?.ToString() ?? String.Empty);
            day15TotalExpenses = Convert.ToInt32(testContext.Properties["day15TotalExpenses"]?.ToString() ?? String.Empty);
            day16TotalExpenses = Convert.ToInt32(testContext.Properties["day16TotalExpenses"]?.ToString() ?? String.Empty);
            day17TotalExpenses = Convert.ToInt32(testContext.Properties["day17TotalExpenses"]?.ToString() ?? String.Empty);
            day18TotalExpenses = Convert.ToInt32(testContext.Properties["day18TotalExpenses"]?.ToString() ?? String.Empty);
            day19TotalExpenses = Convert.ToInt32(testContext.Properties["day19TotalExpenses"]?.ToString() ?? String.Empty);
            day20TotalExpenses = Convert.ToInt32(testContext.Properties["day20TotalExpenses"]?.ToString() ?? String.Empty);
            day21TotalExpenses = Convert.ToInt32(testContext.Properties["day21TotalExpenses"]?.ToString() ?? String.Empty);
            day22TotalExpenses = Convert.ToInt32(testContext.Properties["day22TotalExpenses"]?.ToString() ?? String.Empty);
            day23TotalExpenses = Convert.ToInt32(testContext.Properties["day23TotalExpenses"]?.ToString() ?? String.Empty);
            day24TotalExpenses = Convert.ToInt32(testContext.Properties["day24TotalExpenses"]?.ToString() ?? String.Empty);
            day25TotalExpenses = Convert.ToInt32(testContext.Properties["day25TotalExpenses"]?.ToString() ?? String.Empty);
            day26TotalExpenses = Convert.ToInt32(testContext.Properties["day26TotalExpenses"]?.ToString() ?? String.Empty);
            day27TotalExpenses = Convert.ToInt32(testContext.Properties["day27TotalExpenses"]?.ToString() ?? String.Empty);
            day28TotalExpenses = Convert.ToInt32(testContext.Properties["day28TotalExpenses"]?.ToString() ?? String.Empty);
            day29TotalExpenses = Convert.ToInt32(testContext.Properties["day29TotalExpenses"]?.ToString() ?? String.Empty);
            day30TotalExpenses = Convert.ToInt32(testContext.Properties["day30TotalExpenses"]?.ToString() ?? String.Empty);
            day31TotalExpenses = Convert.ToInt32(testContext.Properties["day31TotalExpenses"]?.ToString() ?? String.Empty);
        }

        [TestMethod]
        public void GetSingleBudgetSummary_WhenDataFound_DataMatches() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            List<BudgetItemStatistics> budgetSummaryStatistics = budgetSummaryQueryService.GetBudgetSummaryByUserIdAndDateInterval(singleMonthValidStartDate, singleMonthValidEndDate);

            int expectedSize = 4;

            Assert.HasCount(expectedSize, budgetSummaryStatistics);

            foreach (BudgetItemStatistics budgetItemStatistic in budgetSummaryStatistics) {
                switch (budgetItemStatistic.BudgetItem) {
                    case BudgetItem.Income:
                        Assert.AreEqual(bsSingleMonthIncomesTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsSingleMonthIncomesTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Expense:
                        Assert.AreEqual(bsSingleMonthExpensesTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsSingleMonthExpensesTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Debt:
                        Assert.AreEqual(bsSingleMonthDebtsTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsSingleMonthDebtsTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Saving:
                        Assert.AreEqual(bsSingleMonthSavingsTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsSingleMonthSavingsTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    default:
                        Assert.Fail($"Unknown budget item found {budgetItemStatistic.BudgetItem.ToString()}");
                        break;
                }
            }
        }

        [TestMethod]
        public void GetSingleMonthBudgetSummary_WhenNoDataFound_StatisticsListIsEmpty() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            List<BudgetItemStatistics> budgetSummaryStatistics = budgetSummaryQueryService.GetBudgetSummaryByUserIdAndDateInterval(singleMonthInvalidStartDate, singleMonthInvalidEndDate);

            Assert.IsEmpty(budgetSummaryStatistics);
        }

        [TestMethod]
        public void GetMonthIntervalBudgetSummary_WhenDataFound_DataMatches() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            List<BudgetItemStatistics> budgetSummaryStatistics = budgetSummaryQueryService.GetBudgetSummaryByUserIdAndDateInterval(monthIntervalValidStartDate, monthIntervalValidEndDate);

            int expectedSize = 4;

            Assert.HasCount(expectedSize, budgetSummaryStatistics);

            foreach (BudgetItemStatistics budgetItemStatistic in budgetSummaryStatistics) {
                switch (budgetItemStatistic.BudgetItem) {
                    case BudgetItem.Income:
                        Assert.AreEqual(bsMultipleMonthsIncomesTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsMultipleMonthsIncomesTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Expense:
                        Assert.AreEqual(bsMultipleMonthsExpensesTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsMultipleMonthsExpensesTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Debt:
                        Assert.AreEqual(bsMultipleMonthsDebtsTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsMultipleMonthsDebtsTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    case BudgetItem.Saving:
                        Assert.AreEqual(bsMultipleMonthsSavingsTotalValue, budgetItemStatistic.TotalValue);
                        Assert.AreEqual(bsMultipleMonthsSavingsTotalPercentage, budgetItemStatistic.TotalPercentage);
                        break;

                    default:
                        Assert.Fail($"Unknown budget item found {budgetItemStatistic.BudgetItem.ToString()}");
                        break;
                }
            }
        }

        [TestMethod]
        public void GetMonthIntervalBudgetSummary_WhenNoDataFound_StatisticsListIsEmpty() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            List<BudgetItemStatistics> budgetSummaryStatistics = budgetSummaryQueryService.GetBudgetSummaryByUserIdAndDateInterval(monthIntervalInvalidStartDate, monthIntervalInvalidEndDate);

            Assert.IsEmpty(budgetSummaryStatistics);
        }

        [TestMethod]
        public void GetDailyExpenseEvolution_WhenDataFound_DailyExpenseValuesMatch() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            BudgetItemDailyEvolutionDto dailyExpenseEvolutionDto = budgetSummaryQueryService.GetDailyExpenseEvolution(singleMonthValidStartDate, singleMonthValidEndDate);
            Dictionary<int, double> dailyExpenseStatistics = dailyExpenseEvolutionDto.DailyStatistics;

            foreach (KeyValuePair<int, double> dailyExpense in dailyExpenseStatistics.ToList()) {
                switch (dailyExpense.Key) {
                    case 1:
                        Assert.AreEqual(day1TotalExpenses, dailyExpense.Value);
                        break;

                    case 2:
                        Assert.AreEqual(day2TotalExpenses, dailyExpense.Value);
                        break;

                    case 3:
                        Assert.AreEqual(day3TotalExpenses, dailyExpense.Value);
                        break;

                    case 4:
                        Assert.AreEqual(day4TotalExpenses, dailyExpense.Value);
                        break;

                    case 5:
                        Assert.AreEqual(day5TotalExpenses, dailyExpense.Value);
                        break;

                    case 6:
                        Assert.AreEqual(day6TotalExpenses, dailyExpense.Value);
                        break;

                    case 7:
                        Assert.AreEqual(day7TotalExpenses, dailyExpense.Value);
                        break;
                    case 8:
                        Assert.AreEqual(day8TotalExpenses, dailyExpense.Value);
                        break;

                    case 9:
                        Assert.AreEqual(day9TotalExpenses, dailyExpense.Value);
                        break;

                    case 10:
                        Assert.AreEqual(day10TotalExpenses, dailyExpense.Value);
                        break;

                    case 11:
                        Assert.AreEqual(day11TotalExpenses, dailyExpense.Value);
                        break;
                    case 12:
                        Assert.AreEqual(day12TotalExpenses, dailyExpense.Value);
                        break;

                    case 13:
                        Assert.AreEqual(day13TotalExpenses, dailyExpense.Value);
                        break;

                    case 14:
                        Assert.AreEqual(day14TotalExpenses, dailyExpense.Value);
                        break;
                    case 15:
                        Assert.AreEqual(day15TotalExpenses, dailyExpense.Value);
                        break;

                    case 16:
                        Assert.AreEqual(day16TotalExpenses, dailyExpense.Value);
                        break;

                    case 17:
                        Assert.AreEqual(day17TotalExpenses, dailyExpense.Value);
                        break;

                    case 18:
                        Assert.AreEqual(day18TotalExpenses, dailyExpense.Value);
                        break;

                    case 19:
                        Assert.AreEqual(day19TotalExpenses, dailyExpense.Value);
                        break;

                    case 20:
                        Assert.AreEqual(day20TotalExpenses, dailyExpense.Value);
                        break;
                    case 21:
                        Assert.AreEqual(day21TotalExpenses, dailyExpense.Value);
                        break;

                    case 22:
                        Assert.AreEqual(day22TotalExpenses, dailyExpense.Value);
                        break;

                    case 23:
                        Assert.AreEqual(day23TotalExpenses, dailyExpense.Value);
                        break;

                    case 24:
                        Assert.AreEqual(day24TotalExpenses, dailyExpense.Value);
                        break;

                    case 25:
                        Assert.AreEqual(day25TotalExpenses, dailyExpense.Value);
                        break;

                    case 26:
                        Assert.AreEqual(day26TotalExpenses, dailyExpense.Value);
                        break;

                    case 27:
                        Assert.AreEqual(day27TotalExpenses, dailyExpense.Value);
                        break;
                    case 28:
                        Assert.AreEqual(day28TotalExpenses, dailyExpense.Value);
                        break;

                    case 29:
                        Assert.AreEqual(day29TotalExpenses, dailyExpense.Value);
                        break;

                    case 30:
                        Assert.AreEqual(day30TotalExpenses, dailyExpense.Value);
                        break;

                    case 31:
                        Assert.AreEqual(day31TotalExpenses, dailyExpense.Value);
                        break;

                    default:
                        break;
                }
            }
        }

        [TestMethod]
        public void GetDailyExpenseEvolution_WhenNoDataFound_HasDailyExpenseDefaultValue() {
            IUserSessionService userSessionService = Substitute.For<IUserSessionService>();
            MySqlConnection mySqlTestConnection = new MySqlConnection(mySqlDbContainer.GetConnectionString());
            MySqlTestDatabaseConnection mySqlTestDatabaseConnection = new MySqlTestDatabaseConnection(mySqlTestConnection);
            BudgetSummaryQueryService budgetSummaryQueryService = new BudgetSummaryQueryService(mySqlTestDatabaseConnection, userSessionService);

            AuthenticatedUser authenticatedUser = new AuthenticatedUser(validUserId, validEmailAddress);
            userSessionService.AuthenticatedUser.Returns(authenticatedUser);

            BudgetItemDailyEvolutionDto dailyExpenseEvolutionDto = budgetSummaryQueryService.GetDailyExpenseEvolution(singleMonthInvalidStartDate, singleMonthInvalidEndDate);
            Dictionary<int, double> dailyExpenseStatistics = dailyExpenseEvolutionDto.DailyStatistics;

            bool hasDailyExpenseDefaultValue = true;
            foreach (KeyValuePair<int, double> dailyExpense in dailyExpenseStatistics.ToList()) {
                if (dailyExpense.Value > 0) {
                    hasDailyExpenseDefaultValue = false;
                    break;
                }
            }

            Assert.IsTrue(hasDailyExpenseDefaultValue);
        }
    }
}

using AdvancedBudgetManager.utils;
using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManagerCore.model.dto;
using AdvancedBudgetManagerCore.model.misc;
using AdvancedBudgetManagerCore.service.query;
using AdvancedBudgetManagerCore.utils.enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace AdvancedBudgetManagerCore.view_model {
    public partial class BudgetSummaryViewModel : ObservableValidator {
        [ObservableProperty]
        public DateTimeOffset startDate;

        [ObservableProperty]
        public DateTimeOffset endDate;

        [ObservableProperty]
        public DateTimeOffset dailyExpenseTotalsDate;

        [ObservableProperty]
        public bool isMonthInterval;

        [ObservableProperty]
        private ObservableCollection<BudgetItemStatistics> budgetSummaryItems;

        [ObservableProperty]
        private ObservableCollection<ISeries> budgetSummaryPieSeries;

        [ObservableProperty]
        private ObservableCollection<ICartesianAxis> dailyExpenseTotalAxis;

        [ObservableProperty]
        private ObservableCollection<ISeries> dailyExpenseTotalSeries;

        [ObservableProperty]
        public bool isValidDateSelection;

        [ObservableProperty]
        public bool isEmptyBudgetSummaryData;

        [ObservableProperty]
        public bool isEmptyDailyExpenseEvolutionData;

        private BudgetSummaryQueryService budgetSummaryQueryService;

        private DateTimeUtils dateTimeUtils;

        private InputDataValidator dataValidator;

        private UIComponentInitUtils uiComponentInitUtils;


        public BudgetSummaryViewModel([NotNull] BudgetSummaryQueryService budgetSummaryQueryService,
            [NotNull] DateTimeUtils dateTimeUtils,
            [NotNull] InputDataValidator dataValidator,
            [NotNull] UIComponentInitUtils uiComponentInitUtils) {
            this.budgetSummaryQueryService = budgetSummaryQueryService;
            this.dateTimeUtils = dateTimeUtils;
            this.dataValidator = dataValidator;
            this.uiComponentInitUtils = uiComponentInitUtils;

            this.budgetSummaryItems = new ObservableCollection<BudgetItemStatistics>();
            this.budgetSummaryPieSeries = new ObservableCollection<ISeries>();

            List<string> defaultLabels = uiComponentInitUtils.InitColumnChartLabels(TimeUnit.Day);

            this.dailyExpenseTotalAxis = new ObservableCollection<ICartesianAxis>() {
                new Axis {
                    Labels = defaultLabels
                }
            };

            this.dailyExpenseTotalSeries = new ObservableCollection<ISeries>();

            DateTime currentDate = DateTime.Now;
            DateTime firstDateOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            DateTime lastDateOfMonth = firstDateOfMonth.AddMonths(1).AddDays(-1);

            this.isValidDateSelection = false;
            this.isEmptyBudgetSummaryData = false;
            this.isEmptyDailyExpenseEvolutionData = false;

            this.StartDate = new DateTimeOffset(firstDateOfMonth);
            this.EndDate = new DateTimeOffset(lastDateOfMonth);
            this.DailyExpenseTotalsDate = new DateTimeOffset(firstDateOfMonth);

        }

        [RelayCommand]
        public void DisplayBudgetSummary() {
            DateRange? monthRange = dateTimeUtils.GetMonthRange(StartDate, EndDate, IsMonthInterval);

            if (monthRange == null) {
                return;
            }

            List<BudgetItemStatistics> budgetSummaryStatistics = budgetSummaryQueryService.GetBudgetSummaryByUserIdAndDateInterval(monthRange.StartDate, monthRange.EndDate);

            DisplayBudgetSummaryItemList(budgetSummaryStatistics);
            DisplayBudgetSummaryPieChart(budgetSummaryStatistics);

            if (BudgetSummaryItems.Count == 0 && BudgetSummaryPieSeries.Count == 0) {
                this.IsEmptyBudgetSummaryData = true;
            } else {
                this.IsEmptyBudgetSummaryData = false;
            }
        }

        [RelayCommand]
        public void DisplayDailyExpenseTotals() {
            DateTime dailyExpenseTotalsStartDate = DailyExpenseTotalsDate.Date;
            DateTime dailyExpenseTotalsEndDate = dailyExpenseTotalsStartDate.AddMonths(1).AddDays(-1);
            int totalDaysForSelectedMonth = DateTime.DaysInMonth(dailyExpenseTotalsStartDate.Year, dailyExpenseTotalsStartDate.Month);

            BudgetItemDailyEvolutionDto dailyExpenseDto = budgetSummaryQueryService.GetDailyExpenseEvolution(dailyExpenseTotalsStartDate, dailyExpenseTotalsEndDate);
            Dictionary<int, double> dailyStatistics = dailyExpenseDto.DailyStatistics;

            List<int> labels = new List<int>();
            List<double> values = new List<double>();
            for (int i = 1; i <= totalDaysForSelectedMonth; i++) {
                double currentDailyExpenseTotal = -1;
                dailyStatistics.TryGetValue(i, out currentDailyExpenseTotal);

                //Check to see if it can be simplified (set currentDailyExpenseTotal to 0)
                if (currentDailyExpenseTotal != -1) {
                    labels.Add(i);
                    values.Add(currentDailyExpenseTotal);
                } else {
                    labels.Add(i);
                    values.Add(0);
                }
            }

            this.IsEmptyDailyExpenseEvolutionData = dailyStatistics
                .ToList()
                .Select(dailyRecord => dailyRecord.Value > 0)
                .Count() == 0;

            DailyExpenseTotalAxis.Clear();
            DailyExpenseTotalSeries.Clear();

            DailyExpenseTotalAxis = new ObservableCollection<ICartesianAxis>() { new Axis {
                Name = "Day of month",
                Labels = labels
                    .ToList()
                    .Select(x => Convert.ToString(x))
                    .ToArray()
                }
            };

            DailyExpenseTotalSeries = new ObservableCollection<ISeries> {
                new ColumnSeries<double> {
                    Name = "Total expenses",
                    Values = values.ToArray(),
                    Fill = new SolidColorPaint(SKColors.Gold)
                }
            }; ;

        }

        private void DisplayBudgetSummaryItemList(List<BudgetItemStatistics> budgetSummaryStatistics) {
            if (budgetSummaryStatistics == null) {
                return;
            }

            if (budgetSummaryStatistics.Count > 0) {
                this.BudgetSummaryItems.Clear();

                foreach (BudgetItemStatistics itemStatistics in budgetSummaryStatistics) {
                    this.BudgetSummaryItems.Add(itemStatistics);
                }
            } else {
                this.BudgetSummaryItems = new ObservableCollection<BudgetItemStatistics> { };
            }
        }

        private void DisplayBudgetSummaryPieChart(List<BudgetItemStatistics> budgetSummaryStatistics) {
            if (budgetSummaryStatistics == null) {
                return;
            }

            ObservableCollection<ISeries> pieSeriesCollection = new ObservableCollection<ISeries>();

            foreach (BudgetItemStatistics itemStatistics in budgetSummaryStatistics) {
                //The incomes should not be displayed inside the pie chart
                if (itemStatistics.BudgetItem == BudgetItem.Income) {
                    continue;
                }

                double[] budgetSummaryItemValue = new double[] { Convert.ToDouble(itemStatistics.TotalValue) };

                //The elements whose value is equal to 0 will not be shown because they are irrelevant
                if (budgetSummaryItemValue[0] > 0) {
                    pieSeriesCollection.Add(new PieSeries<double> {
                        Values = budgetSummaryItemValue,
                        Name = itemStatistics.BudgetItem.ToString(),
                        DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                        DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                        DataLabelsFormatter = point => {
                            double itemValue = point.Coordinate.PrimaryValue;
                            return $"{itemValue} ({itemStatistics.TotalPercentage}%)";
                        }
                    });
                }
            }

            if (pieSeriesCollection.Count > 0) {
                this.BudgetSummaryPieSeries.Clear();
                this.BudgetSummaryPieSeries = pieSeriesCollection;
            } else {
                this.BudgetSummaryPieSeries = new ObservableCollection<ISeries> { };
            }
        }

        partial void OnStartDateChanged(DateTimeOffset value) {
            if (isMonthInterval) {
                if (isMonthInterval && dataValidator.IsValidDateSelection(StartDate, EndDate)) {
                    IsValidDateSelection = true;
                } else {
                    IsValidDateSelection = false;
                }
            } else {
                isValidDateSelection = true;
            }
        }

        partial void OnEndDateChanged(DateTimeOffset value) {
            if (isMonthInterval) {
                if (dataValidator.IsValidDateSelection(StartDate, EndDate)) {
                    IsValidDateSelection = true;
                } else {
                    IsValidDateSelection = false;
                }
            } else {
                IsValidDateSelection = true;
            }
        }

    }
}

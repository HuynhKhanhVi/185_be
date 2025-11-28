using System.Collections.Generic;

namespace AIDI.JS.Dashboards
{
    public class dashboardViewJS
    {
        public List<string> Keys { get; set; }
    }

    public class ReportDispatchTaskByUserJS
    {
        public int totalCVThamMuu { get; set; }
        public int totalCVThamMuuPrev { get; set; }
        public int totalCVChiDao { get; set; }
        public int totalCVChiDaoPrev { get; set; }
        public int totalCVThongBao { get; set; }
        public int totalCVThongBaoPrev { get; set; }
        public decimal percentCVThamMuu { get; set; }
        public decimal percentCVChiDao { get; set; }
        public decimal percentCVThongBao { get; set; }
    }

    public class ReportDispatchTaskByPeriodJS
    {
        public int totalAll { get; set; }
        public int totalCVThamMuu { get; set; }
        public int totalCVChiDao { get; set; }
        public int totalCVThongBao { get; set; }
        public int completedCVThamMuu { get; set; }
        public int completedCVChiDao { get; set; }
        public int completedCVThongBao { get; set; }
        public decimal percentCompletedThamMuu { get; set; }
        public decimal percentCompletedChiDao { get; set; }
        public decimal percentCompletedThongBao { get; set; }
        public decimal percentCompare { get; set; }
    }

    public class ReportDispatchTaskCompletedClassificationJS
    {
        public int totalAll { get; set; }
        public int totalCompleted { get; set; }
        public int totalUncompleted { get; set; }
        public decimal percentCompare { get; set; }
    }

    public class ReportTasksJS
    {
        public int totalNotCompleted { get; set; }
        public int totalAssigned { get; set; }
        public int totalCompleted { get; set; } 
        public int totalLated { get; set; }
        public int totalCompletedOnTime { get; set; }
        public decimal percentLated { get; set; }
        public decimal percentOnTime { get; set; }
    }

    public class ReportDispatchTaskByMonthInYearJS
    {
        public int MonthNumber { get; set; }
        public int totalCVThamMuu { get; set; }
        public int totalCVChiDao { get; set; }
        public int totalCVThongBao { get; set; }
    }

    public class ReportTaskStatusByMonth
    {
        public int MonthNo { get; set; }
        public int TotalAll { get; set; }
        public int TotalNeedDo { get; set; }
        public int TotalNotCompleted { get; set; }
        public int TotalCompleted { get; set; }
    }

    public class ProductivityMonthlyJS
    {
        public int MonthNo { get; set; }
        public int totalCur { get; set; }
        public int totalPrev { get; set; }
        public decimal percentCompare { get; set; }
    }

    public class ProductivitySummaryJS
    {
        public string MaxMonth { get; set; }
        public string MinMonth { get; set; }
    }

}

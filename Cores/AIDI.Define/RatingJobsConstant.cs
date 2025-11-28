namespace AIDI.Define
{
    public class RatingJobsConstant
    {
        public enum Status
        {
            Active = 0, // Active
            Canceled = 1, // Canceled
            Finished = 2, // Finished
        }

        public enum Type
        {
            ScheduleEveryDay = 1,
            EnableFrame = 2,
            DisableFrame = 3,
            SendRankingDeadlineWarning = 4,
        }
    }
}

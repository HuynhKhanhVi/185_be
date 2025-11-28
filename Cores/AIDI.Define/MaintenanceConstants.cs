namespace AIDI.Define
{
    public class MaintenanceConstants
    {
        public enum MaintenanceType 
        {
            Scheduled = 2,
            Emergency = 1,
        }

        public enum Status
        {
            Active = 0, // Active
            Canceled = 1, // Canceled
            Finished = 2, // Finished
        }

        public enum Type
        {
            ScheduleRunStartTime = 1,
            ScheduleFinish = 0,
            NotifyBeforeStartTime = 2,
        }
    }
}

namespace AIDI.Define
{
    public class SettingsNotificationConstants
    {
        public class Keys
        {
            public static string ReminderBefore = "reminderBefore";

            public static string EditAfterSubmit = "editAfterSubmit";

            public static string ReminderAfterWorkPercent = "reminderAfterWorkPercent";

            // Calendar

            public static string LockAfterDays = "lockAfterDays";

            public static string ChangeConfirmCalendarBeforeMinutes = "changeConfirmCalendarBeforeMinutes";

            public static string LockCalendarAfterDays = "lockCalendarAfterDays";

            public static string CancelCalendarAfterMinutes = "cancelCalendarAfterMinutes";

            public static string DeleteCalendarBeforeMinutes = "deleteCalendarBeforeMinutes";

            public static string CalendarMinStartTimeFromNow = "calendarMinStartTimeFromNow";

            public static string CalendarMinEventDurationMinutes = "calendarMinEventDurationMinutes";

            public static string UndoCalendarBeforeMinutes = "undoCalendarBeforeMinutes";

            public static string AllowCalendarInviteBeforeDays = "allowCalendarInviteBeforeDays";

            public static string MaximumSizeDownload = "maximumSizeDownload";

            //Task
            public static string TaskMinStartTimeFromNow = "taskMinStartTimeFromNow";

            public static string TaskMinEventDurationMinutes = "taskMinEventDurationMinutes";

            //Rating
            public static string AllowDisplayFrame = "allowDisplayFrame";

            public static string RankingDeadlineWarningTime = "rankingDeadlineWarningTime";

        }

        public enum Setting
        {
            Notification = 0,
            SystemConfig = 1
        }
    }
}

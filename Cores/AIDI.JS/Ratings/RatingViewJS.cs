using System;

namespace AIDI.JS.Ratings
{
    public class RatingViewPersonalJS
    {
        public string RatingID { get; set; }
        public string ParticipantID { get; set; }
        public string Departments {  get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string RoleID { get; set; }
        public string AwardTitleID { get; set; }
        public string AwardTitleName { get; set; }
        public int TotalScore { get; set; }
        public string UserID { get; set; }
        public string File { get; set; }
        public string PersonalFrames { get; set; }
        public string DepartmentFrames { get; set; }
        public DateTime DateResult { get; set; }
    }

    public class RatingViewDepartmentJS
    {
        public string RatingID { get; set; }
        public string DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string AwardTitleID { get; set; }
        public string AwardTitleName { get; set; }
        public int Passed { get; set; }
        public int TotalPassedUsers { get; set; }
        public DateTime DateResult { get; set; }
    }

    public class RatingDetailViewPersonalJS
    {
        public string ParticipantID { get; set; }
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string AwardTitleID { get;set; }
        public string AwardTitleName { get; set; }
        public string CriteriaID { get; set; }
        public string CriteriaName { get; set; }
        public string AwardFramePath { get; set; }
        public string Operator { get; set; }
        public string Departments { get; set; }
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public bool Passed { get; set; }
        public DateTime DateResult {  get; set; }
        public DateTime FromTime {  get; set; }
        public DateTime ToTime {  get; set; }
    }

    public class RatingDetailViewDepartmentJS
    {
        public string DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string AwardTitleID { get; set; }
        public string AwardTitleName { get; set; }
        public string PersonalAwardTitleID { get; set; }
        public string PersonalAward_RAT_ID { get; set; }
        public string PersonalAwardTitleName { get; set; }
        public string DepartmentAwardFrame { get; set; }
        public string PersonalAwardFrame { get; set; }
        public string RuleName { get; set; }
        public float TargetValue { get; set; }
        public float ActualValue { get; set; }
        public string Operator { get; set; }
        public bool Passed { get; set; }
        public int PassedUsers { get; set; }
        public DateTime DateResult { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
    }

    public class AvatarFrameJS
    {
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string PersonalFrames { get; set; }
        public string DepartmentFrames { get; set; }
    }

    public class RatingViewDetailByAward
    {
        public string RatingID { get; set; }
        public string RatingTitle { get; set; }
        public int ApplyYear { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public bool Primary { get; set; }
        public bool IsClosed { get; set; }
        public bool IsFrameVisible { get; set; }
        public int PassedUsers { get; set; }
        public int TotalUsers { get; set; }
        public string Code { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class MonumentConstants
    {
        public enum PriorityModes
        {
            AlwayPriority = 0,
            AppearByDatePosted = 1,
            Hidden = 2
        }

        public enum TypeOfMonuments
        {
            SpecialNationalLevel = 0,
            NationalLevel = 1,
            CityLevel = 2,
        }

        public enum Statues
        {
            Draft = 0,
            PendingApproval = 1,
            Approved = 2,
            NotApproved = 3,
            Redo = 4,
            Published = 5
        }

        public enum Views
        {
            All = 0,
            Approve = 1
        }

        public enum Types
        {
            Public = 0,
            Private = 1
        }

        public enum Ratings
        {
            SpecialNationalLevel = 0,
            NationalLevel = 1,
            CityLevel = 2,
        }
    }
}

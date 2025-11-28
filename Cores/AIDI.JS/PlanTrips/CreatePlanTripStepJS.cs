using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.PlanTrips
{
    public class CreatePlanTripStepJS
    {
        public DateTime? PlanDate { get; set; }

        public int? PlanDay { get; set; }

        public List<CreatePlanTripDetailJS> PlanTripDetails { get; set; }
    }
}

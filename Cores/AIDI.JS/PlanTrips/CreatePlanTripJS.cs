using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.PlanTrips
{
    public class CreatePlanTripJS
    {
        public string Title { get; set; }

        public List<CreatePlanTripStepJS> PlanTripSteps { get; set; }
    }
}

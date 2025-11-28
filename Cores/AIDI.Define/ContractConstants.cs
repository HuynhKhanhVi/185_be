using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class ContractConstants
    {
        public enum Statuses
        {
            BookingConfirmation = 0,
            BookingConfirmationSchedule = 1,
            StartWelcomingGuest = 10,
            ArrivedAtThePoint = 20,
            StartOfTheTrip = 30,
            FinishTheTrip = 40,
            CancelTheTripAfterAgreeing = 50,
            CancelAnAppointmentWhenNoOneHasReceivedIt = 60
        }

        public enum CancelStatuses
        {
            NotYetResponse = 0,
            Confirmed = 1,
            Refused = 2
        }

        public enum Types
        {
            Movement = 0,
            GoTogether = 1,
            Delivery = 2
        }
    }
}

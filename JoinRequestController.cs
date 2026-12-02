using System;
using System.Collections.Generic;

namespace UniRide.Controllers
{
    public class JoinRequest
    {
        public int RequestId { get; set; }
        public int RideId { get; set; }
        public string StudentEmail { get; set; }
        public decimal FareShare { get; set; }
        public string Status { get; set; } = "Pending";
    }

    public class JoinRequestController
    {
        private static List<JoinRequest> requests = new List<JoinRequest>();

        public void SendRequest(int rideId, string email, decimal totalFare, int riders)
        {
            var req = new JoinRequest
            {
                RequestId = requests.Count + 1,
                RideId = rideId,
                StudentEmail = email,
                FareShare = totalFare / riders
            };
            requests.Add(req);
            Console.WriteLine($"Request #{req.RequestId} sent. Fare Share: Rs. {req.FareShare}");
        }

        public void UpdateStatus(int requestId, string newStatus)
        {
            var req = requests.Find(r => r.RequestId == requestId);
            if (req != null)
            {
                req.Status = newStatus;
                Console.WriteLine($"Request #{requestId} updated to {newStatus}");
            }
        }
    }
}

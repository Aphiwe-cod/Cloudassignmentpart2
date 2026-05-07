using System;
using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int VenueId { get; set; }
        public Venue Venue { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; }
    }
}

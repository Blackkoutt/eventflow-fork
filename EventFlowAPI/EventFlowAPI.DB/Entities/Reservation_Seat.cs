using System.ComponentModel.DataAnnotations.Schema;

namespace EventFlowAPI.DB.Entities
{
    public class Reservation_Seat
    {
        public int ReservationId { get; set; }
        public int SeatId { get; set; }

        [ForeignKey("SeatId")]
        public virtual Seat? Seat { get; set; }

        [ForeignKey("ReservationId")]
        public virtual Reservation? Reservation { get; set; }
    }
}

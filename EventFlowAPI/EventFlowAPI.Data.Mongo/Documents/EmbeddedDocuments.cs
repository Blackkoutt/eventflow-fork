using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class AddressDocument
    {
        public string? Street { get; set; }
        public int? HouseNumber { get; set; }
        public int? FlatNumber { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
    }

    internal sealed class HallSizeDocument
    {
        public decimal TotalLength { get; set; }
        public decimal TotalWidth { get; set; }
        public decimal? StageLength { get; set; }
        public decimal? StageWidth { get; set; }
    }

    internal sealed class HallTypeReferenceDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    internal sealed class SeatTypeReferenceDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal AdditionalPaymentPercentage { get; set; }
    }

    internal sealed class SeatDocument
    {
        public int SeatId { get; set; }
        public int SeatNr { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public int GridRow { get; set; }
        public int GridColumn { get; set; }
        public SeatTypeReferenceDocument SeatType { get; set; } = new();
    }

    internal sealed class HallCopyDocument
    {
        public int HallId { get; set; }
        public int? DefaultHallId { get; set; }
        public int HallNr { get; set; }
        public int Floor { get; set; }
        public decimal RentalPricePerHour { get; set; }
        public string? HallViewFileName { get; set; }
        public int MaxNumberOfSeats { get; set; }
        public int NumberOfSeats { get; set; }
        public int MaxSeatsRows { get; set; }
        public int MaxSeatsColumns { get; set; }
        public HallSizeDocument Size { get; set; } = new();
        public HallTypeReferenceDocument Type { get; set; } = new();
        public List<SeatDocument> Seats { get; set; } = [];
    }

    internal sealed class EquipmentReferenceDocument
    {
        public int EquipmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    internal sealed class CategoryReferenceDocument
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }

    internal sealed class TicketDocument
    {
        public int TicketId { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? FestivalId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class FestivalEventReferenceDocument
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    internal sealed class FestivalPartnerReferenceDocument
    {
        public int PartnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public PartnerKind Kind { get; set; }
        public string PhotoName { get; set; } = string.Empty;
    }

    internal sealed class ReservationEventDocument
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int HallNr { get; set; }
    }

    internal sealed class ReservationTicketDocument
    {
        public int TicketId { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    internal sealed class ReservationPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal AdditionalAmount { get; set; }
        public decimal AdditionalPercentage { get; set; }
        public DateTime PaidAt { get; set; }
    }

    internal sealed class PassTypeSnapshotDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ValidityPeriodInMonths { get; set; }
        public decimal Price { get; set; }
        public decimal RenewalDiscountPercentage { get; set; }
    }

    internal sealed class EventPassPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime PaidAt { get; set; }
    }

    internal sealed class HallRentServiceDocument
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    internal sealed class HallRentPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }
}

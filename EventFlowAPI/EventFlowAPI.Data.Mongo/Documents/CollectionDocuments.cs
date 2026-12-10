using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class UserDocument
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Roles Role { get; set; }
        public DateTime RegisteredDate { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public AddressDocument Address { get; set; } = new();
    }

    internal sealed class TicketTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class SeatTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal AdditionalPaymentPercentage { get; set; }
        public string SeatColor { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class EventPassTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ValidityPeriodInMonths { get; set; }
        public decimal Price { get; set; }
        public decimal RenewalDiscountPercentage { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class EventCategoryDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class AdditionalServicesDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class EquipmentDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    internal sealed class HallTypeDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public List<EquipmentReferenceDocument> Equipment { get; set; } = [];
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class HallDocument
    {
        public int Id { get; set; }
        public int HallNr { get; set; }
        public int Floor { get; set; }
        public decimal RentalPricePerHour { get; set; }
        public bool IsVisible { get; set; }
        public string? HallViewFileName { get; set; }
        public int MaxNumberOfSeats { get; set; }
        public int NumberOfSeats { get; set; }
        public int MaxSeatsRows { get; set; }
        public int MaxSeatsColumns { get; set; }
        public HallSizeDocument Size { get; set; } = new();
        public HallTypeReferenceDocument Type { get; set; } = new();
        public List<SeatDocument> Seats { get; set; } = [];
    }

    internal sealed class EventDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? LongDescription { get; set; }
        public DateTime AddDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
        public CategoryReferenceDocument Category { get; set; } = new();
        public HallCopyDocument Hall { get; set; } = new();
        public List<TicketDocument> Tickets { get; set; } = [];
    }

    internal sealed class FestivalDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? LongDescription { get; set; }
        public DateTime AddDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
        public List<FestivalEventReferenceDocument> Events { get; set; } = [];
        public List<FestivalPartnerReferenceDocument> Partners { get; set; } = [];
    }

    internal sealed class PartnerDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public PartnerKind Kind { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class ReservationDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public int EventId { get; set; }
        public int? FestivalId { get; set; }
        public int? EventPassId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? TicketImagesFolder { get; set; }
        public string? TicketPDFFileName { get; set; }
        public ReservationEventDocument Event { get; set; } = new();
        public ReservationTicketDocument Ticket { get; set; } = new();
        public List<SeatDocument> Seats { get; set; } = [];
        public ReservationPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class EventPassDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public PassTypeSnapshotDocument PassType { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? EventPassJPGName { get; set; }
        public string? EventPassPDFName { get; set; }
        public EventPassPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class HallRentDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? HallRentPDFName { get; set; }
        public HallCopyDocument Hall { get; set; } = new();
        public List<HallRentServiceDocument> Services { get; set; } = [];
        public HallRentPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    internal sealed class NewsDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime PublicationDate { get; set; }
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public string PhotoName { get; set; } = string.Empty;
    }

    internal sealed class FaqDocument
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }

    internal sealed class CounterDocument
    {
        public string Id { get; set; } = string.Empty;
        public int Seq { get; set; }
    }
}

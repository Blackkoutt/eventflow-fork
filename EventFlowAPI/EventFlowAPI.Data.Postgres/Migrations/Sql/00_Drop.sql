DROP SCHEMA IF EXISTS app CASCADE;

DROP TABLE IF EXISTS public."Reservation_Seat", public."HallRent_AdditionalServices", public."Festival_Event", public."Festival_Partner",
    public."HallType_Equipment", public."Reservation", public."EventPass", public."HallRent", public."CustomerOrder", public."Ticket",
    public."Event", public."Festival", public."Offering", public."Seat", public."Hall", public."SeatType", public."HallType", public."Equipment",
    public."Partner", public."EventCategory", public."AdditionalServices", public."TicketType", public."EventPassType", public."Users",
    public."FAQ", public."News";

DROP TYPE IF EXISTS public."Payment", public."Address", public."HallSize", public."SeatPosition";
DROP DOMAIN IF EXISTS public."Money", public."Percentage";
DROP TYPE IF EXISTS public."UserRole", public."PartnerKind", public."PaymentMethod";

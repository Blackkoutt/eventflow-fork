CREATE SCHEMA app;

CREATE FUNCTION app.user_id_to_uuid(user_id text) RETURNS uuid
LANGUAGE sql IMMUTABLE STRICT AS $$
    SELECT CASE
        WHEN user_id ~ '^[0-9]{1,12}$' THEN ('00000000-0000-0000-0000-' || lpad(user_id, 12, '0'))::uuid
        ELSE user_id::uuid
    END
$$;

CREATE FUNCTION app.uuid_to_user_id(user_id uuid) RETURNS text
LANGUAGE sql IMMUTABLE STRICT AS $$
    SELECT CASE
        WHEN user_id::text LIKE '00000000-0000-0000-0000-%' THEN ltrim(right(user_id::text, 12), '0')
        ELSE user_id::text
    END
$$;

CREATE INDEX "IX_Users_AppId" ON public."Users" (app.uuid_to_user_id("Id"));
CREATE INDEX "IX_EventPass_AppUserId" ON public."EventPass" (app.uuid_to_user_id("UserId"));
CREATE INDEX "IX_Reservation_AppUserId" ON public."Reservation" (app.uuid_to_user_id("UserId"));
CREATE INDEX "IX_HallRent_AppUserId" ON public."HallRent" (app.uuid_to_user_id("UserId"));

CREATE VIEW app."Users" AS
SELECT app.uuid_to_user_id(u."Id") AS "Id",
       u."Email",
       u."PasswordHash",
       u."Role",
       u."Name",
       u."Surname",
       u."RegisteredDate",
       u."PhotoName",
       u."DateOfBirth",
       (u."Address")."Street" AS "Street",
       (u."Address")."HouseNumber"::integer AS "HouseNumber",
       (u."Address")."FlatNumber"::integer AS "FlatNumber",
       (u."Address")."City" AS "City",
       (u."Address")."ZipCode" AS "ZipCode",
       (u."Address")."PhoneNumber" AS "PhoneNumber"
FROM public."Users" u;

CREATE FUNCTION app.users_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        INSERT INTO public."Users" ("Id", "Name", "Surname", "Email", "PasswordHash", "Role", "RegisteredDate", "DateOfBirth", "PhotoName", "Address")
        VALUES (app.user_id_to_uuid(NEW."Id"), NEW."Name", NEW."Surname", NEW."Email", NEW."PasswordHash", NEW."Role", NEW."RegisteredDate", NEW."DateOfBirth", NEW."PhotoName",
                ROW(NEW."Street", NEW."HouseNumber", NEW."FlatNumber", NEW."ZipCode", NEW."City", NEW."PhoneNumber")::public."Address");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        UPDATE public."Users"
        SET "Id" = app.user_id_to_uuid(NEW."Id"), "Name" = NEW."Name", "Surname" = NEW."Surname", "Email" = NEW."Email", "PasswordHash" = NEW."PasswordHash",
            "Role" = NEW."Role", "RegisteredDate" = NEW."RegisteredDate", "DateOfBirth" = NEW."DateOfBirth", "PhotoName" = NEW."PhotoName",
            "Address" = ROW(NEW."Street", NEW."HouseNumber", NEW."FlatNumber", NEW."ZipCode", NEW."City", NEW."PhoneNumber")::public."Address"
        WHERE "Id" = app.user_id_to_uuid(OLD."Id");
        RETURN NEW;
    END IF;
    DELETE FROM public."Users" WHERE "Id" = app.user_id_to_uuid(OLD."Id");
    RETURN OLD;
END
$$;

CREATE TRIGGER users_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Users" FOR EACH ROW EXECUTE FUNCTION app.users_write();

CREATE VIEW app."Hall" AS
SELECT h."Id",
       h."DefaultId",
       h."HallNr",
       h."RentalPricePerHour",
       h."IsCopy",
       h."IsVisible",
       h."Floor"::integer AS "Floor",
       h."HallViewFileName",
       h."HallTypeId",
       (h."Size")."TotalLength" AS "TotalLength",
       (h."Size")."TotalWidth" AS "TotalWidth",
       (h."Size")."StageLength" AS "StageLength",
       (h."Size")."StageWidth" AS "StageWidth",
       h."MaxNumberOfSeatsRows"::integer AS "MaxNumberOfSeatsRows",
       h."MaxNumberOfSeatsColumns"::integer AS "MaxNumberOfSeatsColumns",
       h."NumberOfSeats"::integer AS "NumberOfSeats",
       h."MaxNumberOfSeats"::integer AS "MaxNumberOfSeats"
FROM public."Hall" h;

CREATE FUNCTION app.hall_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval(pg_get_serial_sequence('public."Hall"', 'Id')));
        INSERT INTO public."Hall" ("Id", "DefaultId", "HallNr", "Floor", "RentalPricePerHour", "IsCopy", "IsVisible", "HallViewFileName", "HallTypeId",
                                   "MaxNumberOfSeats", "MaxNumberOfSeatsColumns", "MaxNumberOfSeatsRows", "NumberOfSeats", "Size")
        VALUES (NEW."Id", NEW."DefaultId", NEW."HallNr", NEW."Floor", NEW."RentalPricePerHour", NEW."IsCopy", NEW."IsVisible", NEW."HallViewFileName", NEW."HallTypeId",
                NEW."MaxNumberOfSeats", NEW."MaxNumberOfSeatsColumns", NEW."MaxNumberOfSeatsRows", NEW."NumberOfSeats",
                ROW(NEW."TotalLength", NEW."TotalWidth", NEW."StageLength", NEW."StageWidth")::public."HallSize");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        UPDATE public."Hall"
        SET "DefaultId" = NEW."DefaultId", "HallNr" = NEW."HallNr", "Floor" = NEW."Floor", "RentalPricePerHour" = NEW."RentalPricePerHour", "IsCopy" = NEW."IsCopy",
            "IsVisible" = NEW."IsVisible", "HallViewFileName" = NEW."HallViewFileName", "HallTypeId" = NEW."HallTypeId", "MaxNumberOfSeats" = NEW."MaxNumberOfSeats",
            "MaxNumberOfSeatsColumns" = NEW."MaxNumberOfSeatsColumns", "MaxNumberOfSeatsRows" = NEW."MaxNumberOfSeatsRows", "NumberOfSeats" = NEW."NumberOfSeats",
            "Size" = ROW(NEW."TotalLength", NEW."TotalWidth", NEW."StageLength", NEW."StageWidth")::public."HallSize"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."Hall" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER hall_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Hall" FOR EACH ROW EXECUTE FUNCTION app.hall_write();

CREATE VIEW app."Seat" AS
SELECT s."Id",
       s."SeatNr"::integer AS "SeatNr",
       (s."Position")."Row"::integer AS "Row",
       (s."Position")."GridRow"::integer AS "GridRow",
       (s."Position")."Column"::integer AS "Column",
       (s."Position")."GridColumn"::integer AS "GridColumn",
       s."SeatTypeId",
       s."HallId"
FROM public."Seat" s;

CREATE FUNCTION app.seat_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval(pg_get_serial_sequence('public."Seat"', 'Id')));
        INSERT INTO public."Seat" ("Id", "SeatNr", "Position", "SeatTypeId", "HallId")
        VALUES (NEW."Id", NEW."SeatNr", ROW(NEW."Row", NEW."Column", NEW."GridRow", NEW."GridColumn")::public."SeatPosition", NEW."SeatTypeId", NEW."HallId");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        UPDATE public."Seat"
        SET "SeatNr" = NEW."SeatNr", "Position" = ROW(NEW."Row", NEW."Column", NEW."GridRow", NEW."GridColumn")::public."SeatPosition",
            "SeatTypeId" = NEW."SeatTypeId", "HallId" = NEW."HallId"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."Seat" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER seat_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Seat" FOR EACH ROW EXECUTE FUNCTION app.seat_write();

CREATE VIEW app."Event" AS
SELECT e."Id",
       e."Guid" AS "EventGuid",
       e."Name",
       e."ShortDescription",
       e."LongDescription",
       e."AddDate",
       lower(e."Period") AS "StartDate",
       upper(e."Period") AS "EndDate",
       e."Period",
       e."CategoryId",
       e."HallId",
       e."IsDeleted",
       e."DeleteDate",
       e."PhotoName"
FROM public."Event" e;

CREATE FUNCTION app.event_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval('public."Event_Id_seq"'));
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        INSERT INTO public."Event" ("Id", "Guid", "Name", "ShortDescription", "LongDescription", "AddDate", "Period", "PhotoName", "IsDeleted", "DeleteDate", "CategoryId", "HallId")
        VALUES (NEW."Id", NEW."EventGuid", NEW."Name", NEW."ShortDescription", NEW."LongDescription", NEW."AddDate", NEW."Period", NEW."PhotoName", NEW."IsDeleted", NEW."DeleteDate",
                NEW."CategoryId", NEW."HallId");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        UPDATE public."Event"
        SET "Guid" = NEW."EventGuid", "Name" = NEW."Name", "ShortDescription" = NEW."ShortDescription", "LongDescription" = NEW."LongDescription", "AddDate" = NEW."AddDate",
            "Period" = NEW."Period", "PhotoName" = NEW."PhotoName", "IsDeleted" = NEW."IsDeleted", "DeleteDate" = NEW."DeleteDate", "CategoryId" = NEW."CategoryId", "HallId" = NEW."HallId"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."Event" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER event_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Event" FOR EACH ROW EXECUTE FUNCTION app.event_write();

CREATE VIEW app."Festival" AS
SELECT f."Id",
       f."Guid" AS "FestivalGuid",
       f."Name",
       f."ShortDescription",
       f."LongDescription",
       f."AddDate",
       lower(f."Period") AS "StartDate",
       upper(f."Period") AS "EndDate",
       f."Period",
       f."IsDeleted",
       f."DeleteDate",
       f."PhotoName"
FROM public."Festival" f;

CREATE FUNCTION app.festival_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval('public."Festival_Id_seq"'));
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        INSERT INTO public."Festival" ("Id", "Guid", "Name", "ShortDescription", "LongDescription", "AddDate", "Period", "PhotoName", "IsDeleted", "DeleteDate")
        VALUES (NEW."Id", NEW."FestivalGuid", NEW."Name", NEW."ShortDescription", NEW."LongDescription", NEW."AddDate", NEW."Period", NEW."PhotoName", NEW."IsDeleted", NEW."DeleteDate");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        UPDATE public."Festival"
        SET "Guid" = NEW."FestivalGuid", "Name" = NEW."Name", "ShortDescription" = NEW."ShortDescription", "LongDescription" = NEW."LongDescription", "AddDate" = NEW."AddDate",
            "Period" = NEW."Period", "PhotoName" = NEW."PhotoName", "IsDeleted" = NEW."IsDeleted", "DeleteDate" = NEW."DeleteDate"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."Festival" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER festival_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Festival" FOR EACH ROW EXECUTE FUNCTION app.festival_write();

CREATE VIEW app."EventPass" AS
SELECT p."Id",
       p."Guid" AS "EventPassGuid",
       app.uuid_to_user_id(p."UserId") AS "UserId",
       lower(p."Period") AS "StartDate",
       upper(p."Period") AS "EndDate",
       p."Period",
       p."RenewalDate",
       p."IsDeleted",
       p."DeleteDate",
       (p."Payment")."PaidAt" AS "PaymentDate",
       (p."Payment")."Amount" AS "PaymentAmount",
       (p."Payment")."DiscountPercentage" AS "TotalDiscountPercentage",
       (p."Payment")."Discount" AS "TotalDiscount",
       (p."Payment")."PaymentType" AS "PaymentType",
       p."EventPassJPGName",
       p."EventPassPDFName",
       p."PassTypeId"
FROM public."EventPass" p;

CREATE FUNCTION app.event_pass_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval('public."EventPass_Id_seq"'));
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        INSERT INTO public."EventPass" ("Id", "Guid", "UserId", "Payment", "IsDeleted", "DeleteDate", "Period", "RenewalDate", "PassTypeId", "EventPassJPGName", "EventPassPDFName")
        VALUES (NEW."Id", NEW."EventPassGuid", app.user_id_to_uuid(NEW."UserId"),
                ROW(NEW."PaymentType", NEW."PaymentAmount", NEW."TotalDiscount", NEW."TotalDiscountPercentage", NULL, NULL, NEW."PaymentDate")::public."Payment",
                NEW."IsDeleted", NEW."DeleteDate", NEW."Period", NEW."RenewalDate", NEW."PassTypeId", NEW."EventPassJPGName", NEW."EventPassPDFName");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        UPDATE public."EventPass"
        SET "Guid" = NEW."EventPassGuid", "UserId" = app.user_id_to_uuid(NEW."UserId"),
            "Payment" = ROW(NEW."PaymentType", NEW."PaymentAmount", NEW."TotalDiscount", NEW."TotalDiscountPercentage", NULL, NULL, NEW."PaymentDate")::public."Payment",
            "IsDeleted" = NEW."IsDeleted", "DeleteDate" = NEW."DeleteDate", "Period" = NEW."Period", "RenewalDate" = NEW."RenewalDate", "PassTypeId" = NEW."PassTypeId",
            "EventPassJPGName" = NEW."EventPassJPGName", "EventPassPDFName" = NEW."EventPassPDFName"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."EventPass" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER event_pass_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."EventPass" FOR EACH ROW EXECUTE FUNCTION app.event_pass_write();

CREATE VIEW app."Reservation" AS
SELECT r."Id",
       r."Guid" AS "ReservationGuid",
       (r."Payment")."PaidAt" AS "ReservationDate",
       lower(r."Period") AS "StartDate",
       upper(r."Period") AS "EndDate",
       r."Period",
       r."IsDeleted",
       r."DeleteDate",
       (r."Payment")."AdditionalPercentage" AS "TotalAddtionalPaymentPercentage",
       (r."Payment")."AdditionalAmount" AS "TotalAdditionalPaymentAmount",
       (r."Payment")."Discount" AS "TotalDiscount",
       (r."Payment")."Amount" AS "PaymentAmount",
       app.uuid_to_user_id(r."UserId") AS "UserId",
       (r."Payment")."PaymentType" AS "PaymentType",
       r."TicketId",
       r."EventPassId",
       r."TicketPDFFileName",
       r."TicketImagesFolder"
FROM public."Reservation" r;

CREATE FUNCTION app.reservation_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval('public."Reservation_Id_seq"'));
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        INSERT INTO public."Reservation" ("Id", "Guid", "UserId", "Payment", "IsDeleted", "DeleteDate", "Period", "TicketId", "EventPassId", "TicketImagesFolder", "TicketPDFFileName")
        VALUES (NEW."Id", NEW."ReservationGuid", app.user_id_to_uuid(NEW."UserId"),
                ROW(NEW."PaymentType", NEW."PaymentAmount", NEW."TotalDiscount", NULL, NEW."TotalAdditionalPaymentAmount", NEW."TotalAddtionalPaymentPercentage", NEW."ReservationDate")::public."Payment",
                NEW."IsDeleted", NEW."DeleteDate", NEW."Period", NEW."TicketId", NEW."EventPassId", NEW."TicketImagesFolder", NEW."TicketPDFFileName");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        UPDATE public."Reservation"
        SET "Guid" = NEW."ReservationGuid", "UserId" = app.user_id_to_uuid(NEW."UserId"),
            "Payment" = ROW(NEW."PaymentType", NEW."PaymentAmount", NEW."TotalDiscount", NULL, NEW."TotalAdditionalPaymentAmount", NEW."TotalAddtionalPaymentPercentage", NEW."ReservationDate")::public."Payment",
            "IsDeleted" = NEW."IsDeleted", "DeleteDate" = NEW."DeleteDate", "Period" = NEW."Period", "TicketId" = NEW."TicketId", "EventPassId" = NEW."EventPassId",
            "TicketImagesFolder" = NEW."TicketImagesFolder", "TicketPDFFileName" = NEW."TicketPDFFileName"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."Reservation" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER reservation_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."Reservation" FOR EACH ROW EXECUTE FUNCTION app.reservation_write();

CREATE VIEW app."HallRent" AS
SELECT h."Id",
       h."Guid" AS "HallRentGuid",
       lower(h."Period") AS "StartDate",
       upper(h."Period") AS "EndDate",
       h."Period",
       (h."Payment")."PaidAt" AS "RentDate",
       h."IsDeleted",
       h."DeleteDate",
       (h."Payment")."Amount" AS "PaymentAmount",
       h."HallRentPDFName",
       (h."Payment")."PaymentType" AS "PaymentType",
       h."HallId",
       app.uuid_to_user_id(h."UserId") AS "UserId"
FROM public."HallRent" h;

CREATE FUNCTION app.hall_rent_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        NEW."Id" := COALESCE(NEW."Id", nextval('public."HallRent_Id_seq"'));
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        INSERT INTO public."HallRent" ("Id", "Guid", "UserId", "Payment", "IsDeleted", "DeleteDate", "Period", "HallId", "HallRentPDFName")
        VALUES (NEW."Id", NEW."HallRentGuid", app.user_id_to_uuid(NEW."UserId"),
                ROW(NEW."PaymentType", NEW."PaymentAmount", NULL, NULL, NULL, NULL, NEW."RentDate")::public."Payment",
                NEW."IsDeleted", NEW."DeleteDate", NEW."Period", NEW."HallId", NEW."HallRentPDFName");
        RETURN NEW;
    ELSIF TG_OP = 'UPDATE' THEN
        NEW."Period" := tstzrange(NEW."StartDate", NEW."EndDate");
        UPDATE public."HallRent"
        SET "Guid" = NEW."HallRentGuid", "UserId" = app.user_id_to_uuid(NEW."UserId"),
            "Payment" = ROW(NEW."PaymentType", NEW."PaymentAmount", NULL, NULL, NULL, NULL, NEW."RentDate")::public."Payment",
            "IsDeleted" = NEW."IsDeleted", "DeleteDate" = NEW."DeleteDate", "Period" = NEW."Period", "HallId" = NEW."HallId", "HallRentPDFName" = NEW."HallRentPDFName"
        WHERE "Id" = OLD."Id";
        RETURN NEW;
    END IF;
    DELETE FROM public."HallRent" WHERE "Id" = OLD."Id";
    RETURN OLD;
END
$$;

CREATE TRIGGER hall_rent_write INSTEAD OF INSERT OR UPDATE OR DELETE ON app."HallRent" FOR EACH ROW EXECUTE FUNCTION app.hall_rent_write();

CREATE FUNCTION app.reset_sequences() RETURNS void LANGUAGE plpgsql AS $$
DECLARE
    item record;
    sequence_name text;
BEGIN
    FOR item IN
        SELECT c.relname AS table_name
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        JOIN pg_attribute a ON a.attrelid = c.oid AND a.attname = 'Id' AND NOT a.attisdropped
        WHERE n.nspname = 'public' AND c.relkind = 'r'
    LOOP
        sequence_name := pg_get_serial_sequence(format('public.%I', item.table_name), 'Id');
        IF sequence_name IS NOT NULL THEN
            EXECUTE format('SELECT setval(%L, COALESCE((SELECT max("Id") FROM public.%I), 0) + 1, false)', sequence_name, item.table_name);
        END IF;
    END LOOP;
END
$$;

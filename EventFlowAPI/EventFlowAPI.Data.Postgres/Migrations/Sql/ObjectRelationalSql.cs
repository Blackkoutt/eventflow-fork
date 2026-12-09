namespace EventFlowAPI.Data.Postgres.Migrations.Sql
{
    internal static class ObjectRelationalSql
    {
        internal const string CreateDomains = """
            CREATE DOMAIN money_amount AS numeric(8,2) CHECK (VALUE >= 0);
            CREATE DOMAIN percentage AS numeric(5,2) CHECK (VALUE >= 0 AND VALUE <= 100);
            """;

        internal const string DropDomains = """
            DROP DOMAIN IF EXISTS money_amount;
            DROP DOMAIN IF EXISTS percentage;
            """;

        internal const string CreateInheritance = """
            CREATE TABLE "Offering" (
                "Name" character varying(60) NOT NULL,
                "ShortDescription" character varying(300) NOT NULL,
                "LongDescription" character varying(2000),
                "PhotoName" text NOT NULL,
                "AddDate" timestamp without time zone NOT NULL,
                "StartDate" timestamp without time zone NOT NULL,
                "EndDate" timestamp without time zone NOT NULL,
                "IsDeleted" boolean NOT NULL,
                "DeleteDate" timestamp without time zone,
                CONSTRAINT "CK_Offering_NoRows" CHECK (false) NO INHERIT
            );
            ALTER TABLE "Event" INHERIT "Offering";
            ALTER TABLE "Festival" INHERIT "Offering";

            CREATE TABLE "CustomerOrder" (
                "UserId" text NOT NULL,
                "StartDate" timestamp without time zone NOT NULL,
                "EndDate" timestamp without time zone NOT NULL,
                "IsDeleted" boolean NOT NULL,
                "DeleteDate" timestamp without time zone,
                "PaymentAmount" money_amount NOT NULL,
                "PaymentType" payment_method NOT NULL,
                CONSTRAINT "CK_CustomerOrder_NoRows" CHECK (false) NO INHERIT
            );
            ALTER TABLE "EventPass" INHERIT "CustomerOrder";
            ALTER TABLE "Reservation" INHERIT "CustomerOrder";
            ALTER TABLE "HallRent" INHERIT "CustomerOrder";
            """;

        internal const string DropInheritance = """
            ALTER TABLE "Event" NO INHERIT "Offering";
            ALTER TABLE "Festival" NO INHERIT "Offering";
            DROP TABLE "Offering";
            ALTER TABLE "EventPass" NO INHERIT "CustomerOrder";
            ALTER TABLE "Reservation" NO INHERIT "CustomerOrder";
            ALTER TABLE "HallRent" NO INHERIT "CustomerOrder";
            DROP TABLE "CustomerOrder";
            """;
    }
}

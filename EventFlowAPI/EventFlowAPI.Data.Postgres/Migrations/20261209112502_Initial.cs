using System;
using EventFlowAPI.DB.Entities.Enums;
using EventFlowAPI.Data.Postgres.Migrations.Sql;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using NpgsqlTypes;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventFlowAPI.Data.Postgres.Migrations;

/// <inheritdoc />
public partial class _20261209112502_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(ObjectRelationalSql.CreateDomains);

        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:Enum:partner_kind", "MediaPatron,Organizer,Partner,Sponsor")
            .Annotation("Npgsql:Enum:payment_method", "Pass,PayU")
            .Annotation("Npgsql:Enum:user_role", "Admin,User");

        migrationBuilder.CreateTable(
            name: "AdditionalServices",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Price = table.Column<decimal>(type: "money_amount", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AdditionalServices", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Equipment",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipment", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EventCategory",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Icon = table.Column<string>(type: "text", nullable: false),
                Color = table.Column<string>(type: "text", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventCategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EventPassType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                ValidityPeriodInMonths = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                Price = table.Column<decimal>(type: "money_amount", nullable: false),
                RenewalDiscountPercentage = table.Column<decimal>(type: "percentage", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventPassType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FAQ",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Question = table.Column<string>(type: "text", nullable: false),
                Answer = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FAQ", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Festival",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                ShortDescription = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                AddDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                FestivalGuid = table.Column<Guid>(type: "uuid", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                PhotoName = table.Column<string>(type: "text", nullable: false),
                LongDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                Period = table.Column<NpgsqlRange<DateTime>>(type: "tsrange", nullable: false, computedColumnSql: "tsrange(\"StartDate\", \"EndDate\")", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Festival", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "HallType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Description = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                HallTypeGuid = table.Column<Guid>(type: "uuid", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                PhotoName = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HallType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "News",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "text", nullable: false),
                NewsGuid = table.Column<Guid>(type: "uuid", nullable: false),
                PublicationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ShortDescription = table.Column<string>(type: "text", nullable: false),
                LongDescription = table.Column<string>(type: "text", nullable: false),
                PhotoName = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_News", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Partner",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Kind = table.Column<PartnerKind>(type: "partner_kind", nullable: false),
                Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                PartnerGuid = table.Column<Guid>(type: "uuid", nullable: false),
                PhotoName = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Partner", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SeatType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Description = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                AddtionalPaymentPercentage = table.Column<decimal>(type: "percentage", nullable: false),
                SeatColor = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeatType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TicketType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<Roles>(type: "user_role", nullable: false),
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Surname = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                RegisteredDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                PhotoName = table.Column<string>(type: "text", nullable: false),
                DateOfBirth = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Street = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                HouseNumber = table.Column<decimal>(type: "NUMERIC(3)", nullable: true),
                FlatNumber = table.Column<decimal>(type: "NUMERIC(3)", nullable: true),
                City = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                ZipCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                PhoneNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Hall",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DefaultId = table.Column<int>(type: "integer", nullable: true),
                HallNr = table.Column<int>(type: "integer", nullable: false),
                RentalPricePerHour = table.Column<decimal>(type: "money_amount", nullable: false),
                IsCopy = table.Column<bool>(type: "boolean", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false),
                Floor = table.Column<decimal>(type: "NUMERIC(1)", nullable: false),
                HallViewFileName = table.Column<string>(type: "text", nullable: true),
                HallTypeId = table.Column<int>(type: "integer", nullable: false),
                TotalLength = table.Column<decimal>(type: "numeric(4,2)", nullable: false),
                TotalWidth = table.Column<decimal>(type: "numeric(4,2)", nullable: false),
                StageLength = table.Column<decimal>(type: "numeric(4,2)", nullable: true),
                StageWidth = table.Column<decimal>(type: "numeric(4,2)", nullable: true),
                MaxNumberOfSeatsRows = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                MaxNumberOfSeatsColumns = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                NumberOfSeats = table.Column<decimal>(type: "NUMERIC(3)", nullable: false),
                MaxNumberOfSeats = table.Column<decimal>(type: "NUMERIC(3)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hall", x => x.Id);
                table.ForeignKey(
                    name: "FK_Hall_HallType_HallTypeId",
                    column: x => x.HallTypeId,
                    principalTable: "HallType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HallType_Equipment",
            columns: table => new
            {
                HallTypeId = table.Column<int>(type: "integer", nullable: false),
                EquipmentId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HallType_Equipment", x => new { x.EquipmentId, x.HallTypeId });
                table.ForeignKey(
                    name: "FK_HallType_Equipment_Equipment_EquipmentId",
                    column: x => x.EquipmentId,
                    principalTable: "Equipment",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HallType_Equipment_HallType_HallTypeId",
                    column: x => x.HallTypeId,
                    principalTable: "HallType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Festival_Partner",
            columns: table => new
            {
                FestivalId = table.Column<int>(type: "integer", nullable: false),
                PartnerId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Festival_Partner", x => new { x.FestivalId, x.PartnerId });
                table.ForeignKey(
                    name: "FK_Festival_Partner_Festival_FestivalId",
                    column: x => x.FestivalId,
                    principalTable: "Festival",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Festival_Partner_Partner_PartnerId",
                    column: x => x.PartnerId,
                    principalTable: "Partner",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EventPass",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                EventPassGuid = table.Column<Guid>(type: "uuid", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                RenewalDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                PaymentAmount = table.Column<decimal>(type: "money_amount", nullable: false),
                TotalDiscountPercentage = table.Column<decimal>(type: "percentage", nullable: false),
                TotalDiscount = table.Column<decimal>(type: "money_amount", nullable: false),
                EventPassJPGName = table.Column<string>(type: "text", nullable: true),
                EventPassPDFName = table.Column<string>(type: "text", nullable: true),
                PassTypeId = table.Column<int>(type: "integer", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                PaymentType = table.Column<PaymentType>(type: "payment_method", nullable: false),
                Period = table.Column<NpgsqlRange<DateTime>>(type: "tsrange", nullable: false, computedColumnSql: "tsrange(\"StartDate\", \"EndDate\")", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventPass", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventPass_EventPassType_PassTypeId",
                    column: x => x.PassTypeId,
                    principalTable: "EventPassType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EventPass_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Event",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                ShortDescription = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                AddDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CategoryId = table.Column<int>(type: "integer", nullable: false),
                HallId = table.Column<int>(type: "integer", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                EventGuid = table.Column<Guid>(type: "uuid", nullable: false),
                PhotoName = table.Column<string>(type: "text", nullable: false),
                LongDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                Period = table.Column<NpgsqlRange<DateTime>>(type: "tsrange", nullable: false, computedColumnSql: "tsrange(\"StartDate\", \"EndDate\")", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Event", x => x.Id);
                table.ForeignKey(
                    name: "FK_Event_EventCategory_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "EventCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Event_Hall_HallId",
                    column: x => x.HallId,
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HallRent",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                HallRentGuid = table.Column<Guid>(type: "uuid", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                RentDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                PaymentAmount = table.Column<decimal>(type: "money_amount", nullable: false),
                HallRentPDFName = table.Column<string>(type: "text", nullable: true),
                PaymentType = table.Column<PaymentType>(type: "payment_method", nullable: false),
                HallId = table.Column<int>(type: "integer", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                Period = table.Column<NpgsqlRange<DateTime>>(type: "tsrange", nullable: false, computedColumnSql: "tsrange(\"StartDate\", \"EndDate\")", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HallRent", x => x.Id);
                table.ForeignKey(
                    name: "FK_HallRent_Hall_HallId",
                    column: x => x.HallId,
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HallRent_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Seat",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SeatNr = table.Column<decimal>(type: "NUMERIC(3)", nullable: false),
                Row = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                GridRow = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                Column = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                GridColumn = table.Column<decimal>(type: "NUMERIC(2)", nullable: false),
                SeatTypeId = table.Column<int>(type: "integer", nullable: false),
                HallId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Seat", x => x.Id);
                table.ForeignKey(
                    name: "FK_Seat_Hall_HallId",
                    column: x => x.HallId,
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Seat_SeatType_SeatTypeId",
                    column: x => x.SeatTypeId,
                    principalTable: "SeatType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Festival_Event",
            columns: table => new
            {
                FestivalId = table.Column<int>(type: "integer", nullable: false),
                EventId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Festival_Event", x => new { x.FestivalId, x.EventId });
                table.ForeignKey(
                    name: "FK_Festival_Event_Event_EventId",
                    column: x => x.EventId,
                    principalTable: "Event",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Festival_Event_Festival_FestivalId",
                    column: x => x.FestivalId,
                    principalTable: "Festival",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ticket",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Price = table.Column<decimal>(type: "money_amount", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                TicketTypeId = table.Column<int>(type: "integer", nullable: false),
                EventId = table.Column<int>(type: "integer", nullable: false),
                FestivalId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ticket", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ticket_Event_EventId",
                    column: x => x.EventId,
                    principalTable: "Event",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Ticket_Festival_FestivalId",
                    column: x => x.FestivalId,
                    principalTable: "Festival",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Ticket_TicketType_TicketTypeId",
                    column: x => x.TicketTypeId,
                    principalTable: "TicketType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HallRent_AdditionalServices",
            columns: table => new
            {
                HallRentId = table.Column<int>(type: "integer", nullable: false),
                AdditionalServicesId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HallRent_AdditionalServices", x => new { x.HallRentId, x.AdditionalServicesId });
                table.ForeignKey(
                    name: "FK_HallRent_AdditionalServices_AdditionalServices_AdditionalSe~",
                    column: x => x.AdditionalServicesId,
                    principalTable: "AdditionalServices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HallRent_AdditionalServices_HallRent_HallRentId",
                    column: x => x.HallRentId,
                    principalTable: "HallRent",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Reservation",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ReservationGuid = table.Column<Guid>(type: "uuid", nullable: false),
                ReservationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeleteDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                TotalAddtionalPaymentPercentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                TotalAdditionalPaymentAmount = table.Column<decimal>(type: "money_amount", nullable: false),
                TotalDiscount = table.Column<decimal>(type: "money_amount", nullable: false),
                PaymentAmount = table.Column<decimal>(type: "money_amount", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                PaymentType = table.Column<PaymentType>(type: "payment_method", nullable: false),
                TicketId = table.Column<int>(type: "integer", nullable: false),
                EventPassId = table.Column<int>(type: "integer", nullable: true),
                TicketPDFFileName = table.Column<string>(type: "text", nullable: true),
                TicketImagesFolder = table.Column<string>(type: "text", nullable: true),
                Period = table.Column<NpgsqlRange<DateTime>>(type: "tsrange", nullable: false, computedColumnSql: "tsrange(\"StartDate\", \"EndDate\")", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reservation", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reservation_EventPass_EventPassId",
                    column: x => x.EventPassId,
                    principalTable: "EventPass",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Reservation_Ticket_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Ticket",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Reservation_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Reservation_Seat",
            columns: table => new
            {
                ReservationId = table.Column<int>(type: "integer", nullable: false),
                SeatId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reservation_Seat", x => new { x.ReservationId, x.SeatId });
                table.ForeignKey(
                    name: "FK_Reservation_Seat_Reservation_ReservationId",
                    column: x => x.ReservationId,
                    principalTable: "Reservation",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Reservation_Seat_Seat_SeatId",
                    column: x => x.SeatId,
                    principalTable: "Seat",
                    principalColumn: "Id");
            });

        migrationBuilder.InsertData(
            table: "AdditionalServices",
            columns: new[] { "Id", "DeleteDate", "Description", "IsDeleted", "Name", "Price" },
            values: new object[,]
            {
                { 1, null, null, false, "DJ", 400.00m },
                { 2, null, null, false, "Obsługa oświetlenia", 340.00m },
                { 3, null, null, false, "Obsługa nagłośnienia", 250.00m },
                { 4, null, null, false, "Fotograf", 200.00m },
                { 5, null, null, false, "Promocja wydarzenia", 140.00m },
                { 6, null, null, false, "Kamerzysta", 500.00m },
                { 7, null, null, false, "Catering", 1000.00m }
            });

        migrationBuilder.InsertData(
            table: "Equipment",
            columns: new[] { "Id", "Description", "Name" },
            values: new object[,]
            {
                { 1, "Nowoczesny projektor, idealny do prezentacji multimedialnych, z wysoką rozdzielczością i możliwością podłączenia różnych źródeł sygnału.", "Projektor multimedialny" },
                { 2, "Wysokiej klasy oświetlenie, umożliwiające regulację jasności i kolorów, idealne do sal konferencyjnych i eventów.", "Oświetlenie" },
                { 3, "Głośniki przeznaczone do odtwarzania filmów, zapewniające doskonałą jakość dźwięku przestrzennego w dużych przestrzeniach.", "Nagłośnienie kinowe" },
                { 4, "Głośniki przeznaczone do koncertów, oferujące mocny dźwięk i wyrazistość w każdych warunkach, z możliwością regulacji.", "Nagłośnienie koncertowe" },
                { 5, "Profesjonalne mikrofony bezprzewodowe, zapewniające czysty dźwięk i niezawodność w ruchu, idealne do konferencji i wystąpień.", "Mikrofony bezprzewodowe" },
                { 6, "Tablica interaktywna do rysowania i prezentowania treści w sposób dynamiczny.", "Tablica interaktywna" },
                { 7, "System klimatyzacji zapewniający komfortową temperaturę w sali podczas wydarzeń.", "Klimatyzacja" },
                { 8, "Duży stół konferencyjny, idealny do spotkań biznesowych i prezentacji.", "Stół konferencyjny" },
                { 9, "Kurtyna teatralna służąca do oddzielania sceny od widowni lub zmiany scenerii w trakcie przedstawienia.", "Kurtyna" },
                { 10, "Tablice służące do umieszczania informacji o eksponatach.", "Tablice informacyjne" },
                { 11, "Stojaki umożliwiają prezentowanie dzieł sztuki, takich jak obrazy, grafiki czy rzeźby.", "Stojaki" }
            });

        migrationBuilder.InsertData(
            table: "EventCategory",
            columns: new[] { "Id", "Color", "DeleteDate", "Icon", "IsDeleted", "Name" },
            values: new object[,]
            {
                { 1, "#82CAFC", null, "fa-solid fa-music", false, "Koncert" },
                { 2, "#6BD49B", null, "fa-solid fa-film", false, "Film" },
                { 3, "#C33EB1", null, "fa-solid fa-masks-theater", false, "Spektakl" },
                { 4, "#FC5353", null, "fa-solid fa-landmark", false, "Wystawa" }
            });

        migrationBuilder.InsertData(
            table: "EventPassType",
            columns: new[] { "Id", "DeleteDate", "IsDeleted", "Name", "Price", "RenewalDiscountPercentage", "ValidityPeriodInMonths" },
            values: new object[,]
            {
                { 1, null, false, "Karnet miesięczny", 89.99m, 5m, 1m },
                { 2, null, false, "Karnet kwartalny", 235.99m, 10m, 3m },
                { 3, null, false, "Karnet półroczny", 499.99m, 15m, 6m },
                { 4, null, false, "Karnet roczny", 999.99m, 20m, 12m }
            });

        migrationBuilder.InsertData(
            table: "FAQ",
            columns: new[] { "Id", "Answer", "Question" },
            values: new object[,]
            {
                { 1, "Bilety możesz kupić przechodząc do zakładki Wydarzenia. Następnie wybierz interesujące cię wydarzenie i kliknij przycisk Kup bilet. Wyświetli okno dialogowe w którym możliwy jest wybór miejsca i typu biletu. Wybierz miejsca i typ biletu, a następnie kliknij ponownie Kup bilet. Zostaniesz przekierowany do bramki płatniczej za pomocą której dokonasz opłaty za bilet. Po dokonaniu opłaty bilet zostanie przesłany na adres e-mail oraz będzie możliwy do pobrania w zakładce Profil > Moje rezerwacje.", "W jaki sposób mogę kupić bilet na wydarzenie ?" },
                { 2, "Aby wynająć salę przejdź do zakładki Wynajem. Następnie wybierz interesującą cię sale i kliknij przycisk Wynajmij. Pojawi się okno dialogowe z kalendarzem możliwych do wybrania dat rezerwacji. Wybierz datę rozpoczęcia i zakończenia rezerwacji oraz ewentualne dodatkowe usługi po czym kliknij przycisk Wynajmij. Zostaniesz przekierowany do bramki płątniczej za pomocą której dokonasz opłaty za wynajem. Po dokonaniu opłaty potwierdzenie wynajmu zostanie wysłane na adres e-mail oraz będzie możliwe do pobrania w zakładce Profil > Moje wynajmy.", "Jak mogę wynająć salę ?" },
                { 3, "Karnet możesz przedłużyć w dowolnym momencie przed upływem jego daty ważności. Przy przedłużeniu karnetu zawsze otrzymasz zniżkę w zależności od aktualnie posiadanego karnetu. Przykładowo jeśli posiadasz karnet roczny otrzymasz 20% zniżki na każdy typ karnetu.", "Co ile czasu muszę przedłużać karnet ?" },
                { 4, "Aby zwrócić zakupiony bilet konieczne jest anulowanie rezerwacji. Możesz tego dokonać przechodząc do zakładki Profil > Moje rezerwacje. Następnie z listy wybierz rezerwację którą chcesz anulowac i kliknij przycisk Anuluj. Pojawi się okno dialogowe z zapytaniem czy naewno chcesz wykonać daną operację. Po potwierdzeniu wykonania operacji otrzymasz na maila informację o anulowaniu biletu, a zwrot kosztów otrzymasz w ciągu 7 dni robocznych. Po anulowaniu rezerwacji posiadany bilet staje się nieważny.s", "Jak zwrócić zakupiony bilet ?" }
            });

        migrationBuilder.InsertData(
            table: "Festival",
            columns: new[] { "Id", "AddDate", "DeleteDate", "EndDate", "FestivalGuid", "IsDeleted", "LongDescription", "Name", "PhotoName", "ShortDescription", "StartDate" },
            values: new object[,]
            {
                { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), new Guid("0e36fd43-030a-4459-88fa-f99f53e601a3"), false, "Festiwal Muzyki Hip-Hop to coroczne wydarzenie dedykowane nowoczesnym brzmieniom i eksperymentalnym kompozycjom. Na scenie pojawiają się zarówno uznani artyści, jak i młode talenty, prezentując innowacyjne podejście do muzyki. W programie znajdują się koncerty, warsztaty, spotkania z twórcami oraz panele dyskusyjne dotyczące przyszłości muzyki. Festiwal przyciąga miłośników dźwięków elektronicznych, jazzowych improwizacji, minimalistycznych kompozycji i nowych form ekspresji dźwiękowej. To wyjątkowa okazja, by odkryć najnowsze trendy muzyczne i poszerzyć swoje horyzonty artystyczne.", "Festiwal Muzyki Hip-Hop", "festiwal_muzyki_hip_hop.png", "Największy festiwal hip-hopowy! Koncerty, freestyle battle, warsztaty DJ-skie i spotkania z artystami.", new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d946406d-7b80-40ca-aeff-c2966dcb6727"), false, "Festiwal Filmowy to wyjątkowe święto kina, które gromadzi pasjonatów filmów z różnych zakątków świata. W repertuarze znajdują się zarówno filmy fabularne, dokumentalne, jak i krótkometrażowe, reprezentujące różne nurty i stylistyki. Organizowane są spotkania z reżyserami, aktorami oraz warsztaty dla młodych filmowców. Każda edycja festiwalu poświęcona jest określonemu tematowi przewodniemu, który inspiruje twórców do dyskusji nad istotnymi kwestiami społecznymi, kulturowymi i artystycznymi. To doskonała okazja, by zobaczyć premiery, odkryć nowe talenty i zanurzyć się w magiczny świat kinematografii.", "Festiwal Filmowy", "festiwal_filmowy.png", "Przegląd najlepszych filmów z całego świata! Premiera, spotkania z reżyserami i nocne maratony kinowe.", new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 16, 3, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d96a3633-6a7f-42fb-ba84-94e5902adce7"), false, "Festiwal Sztuki to wydarzenie celebrujące kreatywność i nieograniczoną ekspresję artystyczną. W ramach festiwalu prezentowane są prace artystów, którzy eksperymentują z formą, kolorem i strukturą, tworząc unikalne dzieła sztuki nowoczesnej. Oprócz wystaw odbywają się warsztaty, podczas których uczestnicy mogą spróbować swoich sił w malarstwie, rzeźbie czy instalacjach multimedialnych. Festiwal to także przestrzeń do rozmów o współczesnych trendach w sztuce, spotkania z artystami oraz wykłady ekspertów. To niepowtarzalna okazja, by odkryć nowe inspiracje i spojrzeć na sztukę z innej perspektywy.", "Festiwal Sztuki", "festiwal_sztuki.png", "Wystawy, instalacje i performanse! Odkryj nowoczesne formy sztuki i weź udział w kreatywnych warsztatach.", new DateTime(2026, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) }
            });

        migrationBuilder.InsertData(
            table: "HallType",
            columns: new[] { "Id", "DeleteDate", "Description", "HallTypeGuid", "IsDeleted", "Name", "PhotoName" },
            values: new object[,]
            {
                { 1, null, "Nowoczesna sala kinowa, wyposażona w wysokiej jakości projektor oraz system nagłośnienia Dolby Digital. Idealna do projekcji filmów w różnych formatach, zapewniająca doskonałe wrażenia wizualne i dźwiękowe. Pomieszczenie jest przystosowane do projekcji 2D i 3D, z przestronnymi fotelami zapewniającymi komfort podczas długotrwałego seansu.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala filmowa", "filmowa.jpg" },
                { 2, null, "Sala koncertowa o najwyższej jakości akustyce, przeznaczona do organizacji koncertów, recitali i występów muzycznych. Wyposażona w profesjonalny system nagłośnienia i adaptację akustyczną, która zapewnia doskonałe warunki dźwiękowe dla artystów oraz publiczności. Przestronny design, komfortowe siedzenia oraz nowoczesne oświetlenie sprawiają, że jest to idealne miejsce do wydarzeń muzycznych.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala koncertowa", "koncertowa.jpg" },
                { 3, null, "Sala teatralna o wysokiej jakości akustyce i estetyce, przystosowana do organizacji spektakli teatralnych, przedstawień, recitalów oraz wydarzeń artystycznych. Wyposażona w profesjonalne oświetlenie sceniczne, nagłośnienie oraz przestronną scenę, która zapewnia doskonałą widoczność i akustykę. To przestrzeń, która sprzyja artystycznemu wyrazowi i tworzeniu niezapomnianych doznań dla widzów.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala teatralna", "teatralna.jpg" },
                { 4, null, "Przestronna sala wystawowa dedykowana organizacji wystaw, targów i ekspozycji artystycznych. Zapewnia dużą powierzchnię do prezentacji dzieł sztuki, rzemiosła i innych ekspozycji. Zmodernizowane oświetlenie i możliwość aranżacji przestrzeni pozwalają na profesjonalne wyeksponowanie dzieł. Jest to przestrzeń elastyczna, doskonała do organizacji wydarzeń kulturalnych i wystaw artystycznych.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala wystawowa", "wystawowa.jpg" },
                { 5, null, "Sala ogólna to wszechstronna przestrzeń, która może być wykorzystana do różnorodnych wydarzeń, takich jak konferencje, szkolenia, spotkania biznesowe, czy kameralne wydarzenia kulturalne. Elastyczne ustawienie sali oraz nowoczesne wyposażenie audiowizualne sprawiają, że jest to idealne miejsce do organizacji wydarzeń o różnym charakterze. Wysoka jakość akustyki i komfortowe warunki zapewniają dogodną atmosferę.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala ogólna", "ogolna.jpg" },
                { 6, null, "Sala konferencyjna dedykowana organizacji spotkań biznesowych, konferencji, prezentacji i seminariów. Wyposażona w nowoczesny sprzęt audiowizualny, systemy do wideokonferencji oraz przestronną salę, która pomieści większą liczbę uczestników. Komfortowe, ergonomiczne fotele i stół konferencyjny sprzyjają profesjonalnym spotkaniom, a elastyczne ustawienie sali pozwala dostosować ją do różnych formatów spotkań.", new Guid("00000000-0000-0000-0000-000000000000"), false, "Sala konferencyjna", "konferencyjna.jpg" }
            });

        migrationBuilder.InsertData(
            table: "News",
            columns: new[] { "Id", "LongDescription", "NewsGuid", "PhotoName", "PublicationDate", "ShortDescription", "Title" },
            values: new object[,]
            {
                { 1, "Finał konkursu artystycznego, który odbył się w naszym centrum, okazał się prawdziwym świętem sztuki. Udział wzięli artyści z różnych dziedzin: malarstwo, rzeźba, fotografia oraz sztuki wizualne. Każdy z uczestników miał okazję zaprezentować swoje dzieła przed szerszą publicznością, a także przed specjalnie powołaną komisją, składającą się z profesjonalistów z branży artystycznej. Zwycięzcy konkursu otrzymali nagrody pieniężne oraz profesjonalne wsparcie w dalszym rozwoju kariery artystycznej. Wydarzenie zakończyło się uroczystą galą, która na długo pozostanie w pamięci uczestników i widzów.", new Guid("c771ea3f-aa24-45c9-9fde-76695d5eab1d"), "konkurs_artystyczny.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Z radością ogłaszamy finał naszego konkursu artystycznego, w którym uczestnicy rywalizowali w różnych kategoriach. Wydarzenie przyciągnęło wielu utalentowanych artystów. Zwycięzcy otrzymali cenne nagrody i wyróżnienia.", "Finał konkursu artystycznego" },
                { 2, "Koncert zespołu Lunar Vibes, który odbył się w naszej sali koncertowej, przyciągnął rzeszę miłośników muzyki alternatywnej i elektronicznej. Zespół, znany z dynamicznych i innowacyjnych brzmień, zapewnił publiczności niezapomniane przeżycia muzyczne. Dźwięki, które łączyły różnorodne gatunki muzyczne, wprowadziły słuchaczy w trans, a energetyzujące występy artystów zapewniły fantastyczną atmosferę. W trakcie koncertu widzowie mogli usłyszeć zarówno starsze utwory zespołu, jak i nowości, które dopiero mają trafić na nadchodzący album. Zespół zagrał przed pełną salą, a po wydarzeniu odbył się kameralny after party, podczas którego fani mieli okazję porozmawiać z artystami. Koncert Lunar Vibes był jednym z najważniejszych wydarzeń muzycznych w tym roku.", new Guid("94ab03cd-63d8-4516-a45b-990351680077"), "koncert_lunar_vibes.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zespół Lunar Vibes zachwycił publiczność podczas swojego koncertu w naszej sali koncertowej. Przenoszący w inny wymiar dźwięk, energetyzujący występ, który zapisał się na stałe w pamięci uczestników.", "Relacja z koncertu zespołu Lunar Vibes" },
                { 3, "Z radością ogłaszamy zakończenie modernizacji naszej sali koncertowej. Dzięki inwestycjom w nowoczesne technologie, poprawiliśmy zarówno akustykę, jak i komfort naszych gości. Wymieniono systemy nagłośnienia i oświetlenia, a także dostosowano przestrzeń do większych wydarzeń, takich jak koncerty, festiwale muzyczne czy transmisje na żywo. Zwiększona pojemność sali oraz nowoczesne fotele zapewniają wygodę i komfort nawet podczas długotrwałych wydarzeń. Ponadto wprowadziliśmy innowacyjne rozwiązania z zakresu multimediów, dzięki czemu organizacja eventów o zróżnicowanej tematyce stała się jeszcze łatwiejsza. Od teraz, nasza sala koncertowa oferuje jeszcze lepsze warunki dla artystów i publiczności. Zapraszamy do odwiedzenia nowego, odmienionego wnętrza.", new Guid("253bc760-25d9-43ef-89dc-28453c96ef9a"), "modernizacja sali.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nasza sala koncertowa zyskała nowy wygląd i nowoczesne wyposażenie, które pozwoli na organizację jeszcze lepszych wydarzeń muzycznych. Zapraszamy do odwiedzenia odnowionego wnętrza.", "Modernizacja sali koncertowej" },
                { 4, "Przygotowaliśmy wyjątkową ofertę dla naszych stałych i nowych gości. Tylko teraz oferujemy 20% zniżki na wszystkie karnety w sprzedaży. Karnet upoważnia do udziału w wydarzeniach organizowanych w naszym centrum przez najbliższy sezon. Oferujemy szeroką gamę wydarzeń, od koncertów, przez wystawy artystyczne, po spektakle teatralne. Zniżka dotyczy zarówno karnetów indywidualnych, jak i grupowych. To doskonała okazja, by zagwarantować sobie dostęp do najlepszych wydarzeń w atrakcyjnej cenie. Oferta jest ograniczona czasowo, dlatego warto się pospieszyć i skorzystać z tej wyjątkowej promocji, zanim będzie za późno.", new Guid("457bb9e7-2489-4854-952c-b92c452a7e63"), "znizka.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zachęcamy do zakupu karnetów na nadchodzące wydarzenia w naszym centrum. Tylko teraz oferujemy 20% zniżki na wszystkie karnety. To doskonała okazja, by nie przegapić żadnego z naszych wydarzeń.", "Zniżka 20% na zakup karnetów" },
                { 5, "Noc Filmowa to wydarzenie, które przyciąga wszystkich miłośników dobrego kina. Podczas tego specjalnego wieczoru będziemy wyświetlać klasyki światowego kina, które na zawsze zapisały się w historii filmografii. Filmy będą prezentowane na dużym ekranie, a publiczność będzie miała okazję zobaczyć je w towarzystwie innych pasjonatów kina. Zadbaliśmy o wyjątkową atmosferę, w tym profesjonalne nagłośnienie i oświetlenie, by każda projekcja była niezapomnianym przeżyciem. To wydarzenie jest doskonałą okazją, by spędzić czas w gronie osób, które dzielą tę samą pasję do sztuki filmowej. Zapraszamy do wspólnego świętowania klasyki kina.", new Guid("57da63cb-91af-4afb-9b3b-092f72620f75"), "noc_filmowa.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zapraszamy na wyjątkowy wieczór z klasykami kina. Noc Filmowa to doskonała okazja, by obejrzeć kultowe filmy na dużym ekranie w towarzystwie innych miłośników kina.", "Noc Filmowa z Klasykami Kina" },
                { 6, "Wernisaż wystawy pt. 'Nowe inspiracje' to wydarzenie, które łączy w sobie różne formy sztuki współczesnej. Na wystawie zaprezentowane zostaną prace artystów z różnych dziedzin: malarstwo, fotografia, rzeźba oraz multimedia. Każdy z artystów pokaże swoje najnowsze dzieła, które są wynikiem ich poszukiwań i eksperymentów artystycznych. Wystawa daje możliwość zobaczenia sztuki w jej najnowszej odsłonie i odkrycia nowych, świeżych inspiracji. Wernisaż to doskonała okazja, by spotkać się z twórcami, porozmawiać o ich pracy i zbliżyć się do współczesnej sztuki. Wydarzenie odbędzie się w naszej przestronnej galerii, która doskonale nadaje się do prezentacji tego typu wystaw.", new Guid("8bb51e9e-1807-48b8-b48b-5eb6cfa04980"), "wernisaz.png", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zapraszamy na wernisaż wystawy 'Nowe inspiracje'. Artyści z różnych dziedzin sztuki zaprezentują swoje najnowsze prace. To doskonała okazja, by odkryć świeże spojrzenie na współczesną sztukę.", "Wernisaż: Nowe inspiracje" }
            });

        migrationBuilder.InsertData(
            table: "Partner",
            columns: new[] { "Id", "DeleteDate", "IsDeleted", "Kind", "Name", "PartnerGuid", "PhotoName" },
            values: new object[,]
            {
                { 1, null, false, PartnerKind.MediaPatron, "Gazeta Nowoczesna", new Guid("ae371ef5-1408-4a99-9df5-c02da3894a64"), "gazeta_nowoczesna.png" },
                { 2, null, false, PartnerKind.MediaPatron, "Nowy świat TV", new Guid("1888ac98-9879-49d8-b5a0-a9bdedf65b79"), "nowy_swiat.png" },
                { 3, null, false, PartnerKind.MediaPatron, "Tygodnik Nowiny", new Guid("21721629-b1aa-4fd0-8fce-689d78d6c326"), "tygodnik_nowiny.png" },
                { 4, null, false, PartnerKind.Organizer, "EventFlow", new Guid("4656853b-fbf1-4407-8a15-9f60fe367343"), "eventflow.png" },
                { 5, null, false, PartnerKind.Organizer, "Snowflake", new Guid("175c000d-26c4-4519-b49d-c9d1d7935699"), "snowflake.png" },
                { 6, null, false, PartnerKind.Organizer, "Aura", new Guid("d044fdef-73a3-4f97-962f-d85e36760f4e"), "aura.png" },
                { 7, null, false, PartnerKind.Sponsor, "Basel", new Guid("423d7369-b70c-4471-97a8-968d001718a7"), "basel.png" },
                { 8, null, false, PartnerKind.Sponsor, "Vision", new Guid("6ba10301-43f6-4207-835c-15f03d7904c7"), "vision.png" },
                { 9, null, false, PartnerKind.Sponsor, "Waveless", new Guid("ca9f16d2-cfa6-47dc-9aff-a0821ce6bf79"), "waveless.png" },
                { 10, null, false, PartnerKind.Partner, "Basel", new Guid("8e0ab6f0-ebbd-4d96-ae19-574b276e985c"), "basel.png" },
                { 11, null, false, PartnerKind.Partner, "Aura", new Guid("fa1fefc3-3a92-4162-a5cc-30aafea11323"), "aura.png" },
                { 12, null, false, PartnerKind.Partner, "Vision", new Guid("bb243a20-bf87-4534-b9b2-a994004f00c4"), "vision.png" },
                { 13, null, false, PartnerKind.Partner, "Snowflake", new Guid("2a1dbe6b-42f3-4fec-ab63-dffba70184b7"), "snowflake.png" },
                { 14, null, false, PartnerKind.Partner, "Waveless", new Guid("20f68122-1bdf-4881-8ce4-f808701648a5"), "waveless.png" }
            });

        migrationBuilder.InsertData(
            table: "SeatType",
            columns: new[] { "Id", "AddtionalPaymentPercentage", "DeleteDate", "Description", "IsDeleted", "Name", "SeatColor" },
            values: new object[,]
            {
                { 1, 25.00m, null, "Opis miejsca VIP", false, "Miejsce VIP", "#9803fc" },
                { 2, 10.00m, null, "Opis miejsca klasy premium", false, "Miejsce klasy premium", "#ffa600" },
                { 3, 0.00m, null, "Opis miejsca zwykłego", false, "Miejsce zwykłe", "#039aff" }
            });

        migrationBuilder.InsertData(
            table: "TicketType",
            columns: new[] { "Id", "DeleteDate", "IsDeleted", "Name" },
            values: new object[,]
            {
                { 1, null, false, "Bilet normalny" },
                { 2, null, false, "Bilet ulgowy" },
                { 3, null, false, "Bilet rodzinny" }
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "City", "DateOfBirth", "Email", "FlatNumber", "HouseNumber", "Name", "PasswordHash", "PhoneNumber", "PhotoName", "RegisteredDate", "Role", "Street", "Surname", "ZipCode" },
            values: new object[,]
            {
                { "1", "Warszawa", new DateTime(2000, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@gmail.com", 14m, 12m, "Admin", "AQAAAAIAAYagAAAAEGuGsnP/NPzhnWuATv9aP1dULQrjmPSUU5Lnaftfuse3AiOfXJXbIF7N3Cad2JluJQ==", "789456123", "admin.jpg", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), Roles.Admin, "Wesoła", "Admin", "15-264" },
                { "2", "Poznań", new DateTime(1985, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "mateusz.strapczuk2@gmail.com", 31m, 10m, "Mateusz2", "AQAAAAIAAYagAAAAENRzXjomXhbu4D9ZcYubXQOOyo5yl/gp6gjzTvWYGyFWB4zpo6txFqMrRYmWzxh/ow==", "123456789", "user2.jpg", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), Roles.User, "Wiejska", "Strapczuk2", "01-342" },
                { "3", "Białystok", new DateTime(1979, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "mateusz.strapczuk3@gmail.com", 21m, 7m, "Mateusz3", "AQAAAAIAAYagAAAAEE4HQIVivtuLYM4Fwd7P462tG2SscYZwnvDj07rYCz755XCB3O7mDcjtHBT+fdeSrQ==", "147852369", "user3.jpg", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), Roles.User, "Pogodna", "Strapczuk3", "14-453" },
                { "4", "Warszawa", new DateTime(1979, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "mateusz.strapczuk4@gmail.com", 42m, 21m, "Mateusz4", "AQAAAAIAAYagAAAAEEsid3fU3R/GHG+IT0hkHQLU1yIbx7kE6ZQ2IMX7/ZGpkmvhNZ4UojrRpKJALHM1Aw==", "147852369", "user4.jpg", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), Roles.User, "Słoneczna", "Strapczuk4", "14-453" },
                { "5", "", new DateTime(1979, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "mateusz.strapczuk1@gmail.com", null, null, "Mateusz", "AQAAAAIAAYagAAAAEO8tEn3je5QrqtBhReVLDGGi49kxRWDYNbrMJVhZ7nwzH3X1XYcNckGnHN7p5NnTqg==", "", "user5.jpg", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), Roles.User, "", "Strapczuk", "" }
            });

        migrationBuilder.InsertData(
            table: "EventPass",
            columns: new[] { "Id", "DeleteDate", "EndDate", "EventPassGuid", "EventPassJPGName", "EventPassPDFName", "IsDeleted", "PassTypeId", "PaymentAmount", "PaymentDate", "PaymentType", "RenewalDate", "StartDate", "TotalDiscount", "TotalDiscountPercentage", "UserId" },
            values: new object[,]
            {
                { 1, null, new DateTime(2027, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b00ca94a-e6b2-4d2e-b270-244b3e76048d"), "eventflow_karnet_b00ca94a-e6b2-4d2e-b270-244b3e76048d.jpg", "eventflow_karnet_b00ca94a-e6b2-4d2e-b270-244b3e76048d.pdf", false, 3, 499.99m, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), PaymentType.PayU, null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 0m, 0m, "2" },
                { 2, null, new DateTime(2027, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("766245b4-8c08-49dd-9480-2606aaa590be"), "eventflow_karnet_766245b4-8c08-49dd-9480-2606aaa590be.jpg", "eventflow_karnet_766245b4-8c08-49dd-9480-2606aaa590be.pdf", false, 4, 999.99m, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), PaymentType.PayU, null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 0m, 0m, "3" },
                { 3, null, new DateTime(2027, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("33610a0d-a1b7-4700-bffe-9e334b977e6a"), "eventflow_karnet_33610a0d-a1b7-4700-bffe-9e334b977e6a.jpg", "eventflow_karnet_33610a0d-a1b7-4700-bffe-9e334b977e6a.pdf", false, 2, 235.99m, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), PaymentType.PayU, null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 0m, 0m, "4" }
            });

        migrationBuilder.InsertData(
            table: "Festival_Partner",
            columns: new[] { "FestivalId", "PartnerId" },
            values: new object[,]
            {
                { 1, 1 },
                { 1, 2 },
                { 1, 4 },
                { 1, 5 },
                { 1, 7 },
                { 1, 8 },
                { 2, 1 },
                { 2, 3 },
                { 2, 4 },
                { 2, 6 },
                { 2, 7 },
                { 2, 9 },
                { 3, 2 },
                { 3, 3 },
                { 3, 5 },
                { 3, 6 },
                { 3, 8 },
                { 3, 9 }
            });

        migrationBuilder.InsertData(
            table: "Hall",
            columns: new[] { "Id", "DefaultId", "Floor", "HallNr", "HallTypeId", "HallViewFileName", "IsCopy", "IsVisible", "MaxNumberOfSeats", "MaxNumberOfSeatsColumns", "MaxNumberOfSeatsRows", "NumberOfSeats", "RentalPricePerHour", "StageLength", "StageWidth", "TotalLength", "TotalWidth" },
            values: new object[,]
            {
                { 1, 1, 2m, 1, 1, "sala_5_5_1.pdf", false, true, 255m, 15m, 15m, 100m, 120.99m, 4.40m, 7m, 22m, 14m },
                { 2, 2, 1m, 2, 2, "sala_5_5_2.pdf", false, true, 150m, 10m, 15m, 150m, 89.99m, null, null, 22m, 9m },
                { 3, 3, 2m, 3, 3, "sala_5_5_3.pdf", false, true, 60m, 10m, 6m, 60m, 179.99m, 4.40m, 5.60m, 11m, 9m },
                { 4, 4, 1m, 4, 4, "sala_5_5_4.pdf", false, true, 100m, 10m, 10m, 100m, 199.99m, 6m, 7.20m, 17m, 9m },
                { 5, 1, 2m, 1, 1, "sala_5_5_5.pdf", true, false, 255m, 15m, 15m, 100m, 120.99m, 4.40m, 7m, 22m, 14m },
                { 6, 2, 1m, 2, 2, "sala_5_5_6.pdf", true, false, 150m, 10m, 15m, 150m, 89.99m, null, null, 22m, 9m },
                { 7, 3, 2m, 3, 3, "sala_5_5_7.pdf", true, false, 60m, 10m, 6m, 60m, 179.99m, 4.40m, 5.60m, 11m, 9m },
                { 8, 4, 1m, 4, 4, "sala_5_5_8.pdf", true, false, 100m, 10m, 10m, 100m, 199.99m, 6m, 7.20m, 17m, 9m },
                { 9, 1, 2m, 1, 1, "sala_5_5_9.pdf", true, false, 255m, 15m, 15m, 100m, 120.99m, 4.40m, 7m, 22m, 14m },
                { 10, 2, 1m, 2, 2, "sala_5_5_10.pdf", true, false, 150m, 10m, 15m, 150m, 89.99m, null, null, 22m, 9m },
                { 11, 4, 1m, 4, 4, "sala_5_5_11.pdf", true, false, 100m, 10m, 10m, 100m, 199.99m, 6m, 7.20m, 17m, 9m },
                { 12, 1, 2m, 1, 1, "sala_5_5_12.pdf", true, false, 255m, 15m, 15m, 100m, 120.99m, 4.40m, 7m, 22m, 14m },
                { 13, 2, 1m, 2, 2, "sala_5_5_13.pdf", true, false, 150m, 10m, 15m, 150m, 89.99m, null, null, 22m, 9m },
                { 14, 3, 2m, 3, 3, "sala_5_5_14.pdf", true, false, 60m, 10m, 6m, 60m, 179.99m, 4.40m, 5.60m, 11m, 9m },
                { 15, 4, 1m, 4, 4, "sala_5_5_15.pdf", true, false, 100m, 10m, 10m, 100m, 199.99m, 6m, 7.20m, 17m, 9m },
                { 16, 3, 2m, 3, 3, "sala_5_5_16.pdf", true, false, 60m, 10m, 6m, 60m, 179.99m, 4.40m, 5.60m, 11m, 9m },
                { 17, 2, 1m, 2, 2, "sala_5_5_17.pdf", true, false, 150m, 10m, 15m, 150m, 89.99m, null, null, 22m, 9m },
                { 18, 1, 2m, 1, 1, "sala_5_5_18.pdf", true, false, 255m, 15m, 15m, 100m, 120.99m, 4.40m, 7m, 22m, 14m },
                { 19, 3, 2m, 3, 3, "sala_5_5_19.pdf", true, false, 60m, 10m, 6m, 60m, 179.99m, 4.40m, 5.60m, 11m, 9m },
                { 20, 4, 1m, 4, 4, "sala_5_5_20.pdf", true, false, 100m, 10m, 10m, 100m, 199.99m, 6m, 7.20m, 17m, 9m }
            });

        migrationBuilder.InsertData(
            table: "HallType_Equipment",
            columns: new[] { "EquipmentId", "HallTypeId" },
            values: new object[,]
            {
                { 1, 1 },
                { 1, 4 },
                { 1, 5 },
                { 1, 6 },
                { 2, 2 },
                { 2, 3 },
                { 3, 1 },
                { 4, 2 },
                { 5, 2 },
                { 5, 5 },
                { 5, 6 },
                { 6, 5 },
                { 6, 6 },
                { 7, 1 },
                { 7, 2 },
                { 7, 3 },
                { 7, 4 },
                { 7, 5 },
                { 7, 6 },
                { 8, 6 },
                { 9, 3 },
                { 10, 4 },
                { 11, 4 }
            });

        migrationBuilder.InsertData(
            table: "Event",
            columns: new[] { "Id", "AddDate", "CategoryId", "DeleteDate", "EndDate", "EventGuid", "HallId", "IsDeleted", "LongDescription", "Name", "PhotoName", "ShortDescription", "StartDate" },
            values: new object[,]
            {
                { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, new DateTime(2026, 11, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bd9cf606-260b-4611-bb6f-3cde4298edc7"), 6, false, "Koncert Mystic Waves to wyjątkowe wydarzenie muzyczne, które przeniesie Cię w świat atmosferycznych dźwięków. Zespół wystąpi z premierowym materiałem, łączącym elementy muzyki elektronicznej i ambientowej. Koncert odbędzie się w klimatycznej sali, z wykorzystaniem nowoczesnej technologii dźwiękowej i wizualnej, co zapewni niezapomniane przeżycia. Muzycy znani z licznych występów na scenach festiwalowych zaprezentują swoją najnowszą produkcję, która z pewnością oczaruje fanów muzyki eksperymentalnej.", "Koncert: Mystic Waves", "koncert_mystic_waves.png", "Mystic Waves to niezapomniana podróż przez elektroniczne brzmienia i hipnotyzujące melodie.", new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, new DateTime(2026, 11, 14, 3, 0, 0, 0, DateTimeKind.Unspecified), new Guid("30f24949-51df-4274-a804-544ee7e2e1d2"), 7, false, "Spektakl 'Cień Przeszłość' to wciągająca produkcja teatralna, która porusza tematykę przemijania i refleksji nad przeszłością. Historia opowiada o dwóch postaciach, które spotykają się po latach, by skonfrontować swoje wspomnienia i tajemnice. Reżyseria, mistrzowskie aktorstwo oraz emocjonalna głębia tej sztuki sprawiają, że jest to wydarzenie, które zostanie z widzami na długo. Spektakl jest pełen symboliki i zaskakujących zwrotów akcji, które skłonią do przemyśleń o upływającym czasie.", "Cień Przeszłości", "cien_przeszlosci.png", "Dramatyczna opowieść o sekretach przeszłości, które powracają, by zmienić teraźniejszość.", new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2026, 11, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), new Guid("63b9ba64-48dd-4997-95c9-dbfa2389f066"), 5, false, "Film 'Królestwo planety małp' to spektakularna produkcja science-fiction, która kontynuuje historię walczących o przetrwanie małp. Akcja filmu toczy się w post-apokaliptycznym świecie, w którym małpy zaczynają dominować nad ludźmi. W filmie zobaczymy dynamiczne sceny bitewne, dramatyczne decyzje bohaterów i wciągającą fabułę, która porusza kwestie moralności i przyszłości ludzkości. Wysoka jakość efektów specjalnych oraz rewelacyjna gra aktorska sprawiają, że jest to jeden z najważniejszych filmów tego roku.", "Królestwo planety małp", "krolestwo_planety_malp.png", "Kolejna część kultowej serii sci-fi. Świat, w którym dominują małpy, a ludzie walczą o przetrwanie.", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, new DateTime(2026, 11, 16, 3, 0, 0, 0, DateTimeKind.Unspecified), new Guid("5e01e785-8f63-4f8c-af89-25ee89f22b83"), 8, false, "Wystawa 'Nowe inspiracje' to wyjątkowa ekspozycja sztuki współczesnej, która gromadzi prace młodych artystów z całego świata. Wystawa skupia się na nowych nurtach artystycznych, które łączą tradycję z nowoczesnością. Można tu zobaczyć prace w różnych mediach, od malarstwa po instalacje interaktywne. Artyści eksperymentują z formą i materiałami, zapraszając widzów do interakcji z dziełami. Jest to przestrzeń, która otwiera umysł na nowe pomysły i inspiracje, zachęcając do refleksji nad współczesnym światem sztuki.", "Nowe inspiracje", "nowe_inspiracje.png", "Wystawa prezentująca prace nowoczesnych artystów, pełna świeżych perspektyw i innowacji.", new DateTime(2026, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, new DateTime(2026, 12, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7f940a53-f3a2-46d8-8d39-b28e076d40aa"), 10, false, "Koncert 'New Era' to wyjątkowe wydarzenie muzyczne, które łączy najnowsze trendy w muzyce elektronicznej z klasycznymi brzmieniami. Zespół zaprezentuje utwory z debiutanckiego albumu, który zdobył uznanie wśród krytyków muzycznych. Występ będzie pełen energetycznych melodii i przejmujących dźwięków, które z pewnością poruszą serca słuchaczy. Nowoczesne technologie audio-wizualne, wykorzystywane podczas koncertu, sprawią, że każdy utwór nabierze nowego wymiaru. Warto być częścią tego muzycznego doświadczenia!", "Koncert: New Era", "new_era.png", "Energetyczny koncert zespołu New Era – mieszanka rocka, elektroniki i alternatywnych brzmień.", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2026, 12, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bc7b2f85-b498-4186-ad5c-5cf25d938499"), 9, false, "Film 'Gladiator' to epicka opowieść o wojowniku, który staje do walki nie tylko o swoje życie, ale także o wolność i sprawiedliwość. Akcja rozgrywa się w starożytnym Rzymie, gdzie główny bohater, Maximus, zostaje zdradzony przez cesarza, a jego rodzina zostaje zamordowana. Maximus trafia do areny, gdzie walczy o przetrwanie i zemstę. Film pełen jest emocjonujących walk, dramatycznych zwrotów akcji i wciągającej fabuły, która porusza tematy honoru, lojalności i zemsty.", "Gladiator", "gladiator.png", "Legendarna opowieść o honorze i zemście w starożytnym Rzymie.", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, new DateTime(2026, 12, 16, 3, 0, 0, 0, DateTimeKind.Unspecified), new Guid("775b339d-4524-4829-bd42-4da8f88cf3f1"), 11, false, "Wystawa 'Nowa sztuka' to prezentacja młodych artystów, którzy swoją twórczość ukierunkowali na przekroczenie granic tradycyjnej sztuki. Na wystawie można zobaczyć prace w różnorodnych technikach: od klasycznych obrazów po awangardowe instalacje. Artyści bawią się konwencjami, angażując widza w interaktywną formę prezentacji. Wystawa jest zaproszeniem do refleksji nad tym, czym współczesna sztuka może być i jakie emocje potrafi wywołać. To wydarzenie, które pokazuje, jak sztuka może zmieniać nasze postrzeganie świata.", "Nowa sztuka", "", "Wystawa prezentująca najnowsze prace artystów eksperymentalnych i awangardowych.", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, new DateTime(2026, 12, 27, 2, 30, 0, 0, DateTimeKind.Unspecified), new Guid("08050835-f7b3-4395-9679-b7bc915c84a6"), 16, false, "Cień Nad Miastem to mroczny thriller teatralny, który przenosi widza w świat pełen tajemniczych wydarzeń, które zaczynają wstrząsać miastem po zmroku. Główna fabuła opowiada historię, w której pozornie spokojne miasto staje się areną niebezpiecznych wydarzeń, których rozwiązanie wciąga nie tylko bohaterów, ale również publiczność. W spektaklu dominują napięcie i atmosfera niepokoju, które potęgują świetnie dobrane efekty wizualne oraz świetne aktorstwo. Każda scena jest przemyślana, a dramaturgia składa się z zagadek i zwrotów akcji, które trzymają widza w ciągłym napięciu. To przedstawienie nie tylko o mrocznych wydarzeniach, ale także o ludzkich emocjach, które rodzą się w sytuacjach kryzysowych, zmieniając życie bohaterów na zawsze. W trakcie spektaklu widzowie będą mieli okazję odkryć tajemnice miasta i skonfrontować się z pytaniem, jak cienka jest granica między rzeczywistością a tym, co wytworzyła wyobraźnia.", "Cień Nad Miastem", "cien_nad_miastem.png", "Mroczny thriller teatralny o tajemniczych wydarzeniach, które wstrząsają miastem po zmroku.", new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, new DateTime(2026, 10, 11, 3, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a4f24bff-10c1-4763-b410-ba0e6e7bb3d3"), 17, false, "Jazzowe Brzmienia to wyjątkowy koncert, który przenosi uczestników w świat żywego jazzu. Podczas wydarzenia wystąpią znani artyści jazzowi, którzy zabiorą widzów w podróż po różnorodnych stylach tego gatunku. Atmosfera pełna emocji, improwizacji i magicznych dźwięków sprawia, że każda chwila staje się niezapomnianym doświadczeniem. Koncert jest idealną okazją, by poczuć autentyczną magię jazzu w wyjątkowym wykonaniu na żywo, a publiczność wciągnie się w niepowtarzalny klimat muzycznej ekspresji.", "Jazzowe Brzmienia", "jazz.png", "Magiczny czas z jazzem na żywo – koncert znanych artystów jazzowych, którzy przeniosą Cię w świat wyjątkowych dźwięków.", new DateTime(2026, 10, 11, 1, 0, 0, 0, DateTimeKind.Unspecified) },
                { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2026, 10, 10, 4, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f9b817c5-e386-4107-9ed3-49b7ce38c519"), 18, false, "Interstellar to epicka podróż w głąb kosmosu, która bada granice ludzkiej wytrzymałości, miłości i poświęcenia. Grupa astronautów, wyruszając na misję w poszukiwaniu nowego domu dla ludzkości, zmierzy się z niewyobrażalnymi wyzwaniami. Film porusza tematykę czasu, przestrzeni i ofiary, ukazując niesamowite krajobrazy kosmiczne oraz ludzką determinację w walce o przetrwanie. Każdy moment to prawdziwa uczta dla zmysłów, a historia miłości i poświęcenia łączy się z naukową fascynacją, tworząc niezapomniane doświadczenie filmowe.", "Interstellar", "interstellar.jpg", "Epicka podróż kosmiczna, która bada granice ludzkiej wytrzymałości i miłości.", new DateTime(2026, 10, 10, 2, 0, 0, 0, DateTimeKind.Unspecified) },
                { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, new DateTime(2026, 10, 9, 5, 0, 0, 0, DateTimeKind.Unspecified), new Guid("ef97fdf1-9b04-47aa-bc42-1ff4f7fd5a07"), 19, false, "Spektakl 'Zatrzymać Przeznaczenie' to głęboka opowieść o postaci, która staje przed obliczem nieuchronnego przeznaczenia. Bohaterowie zmagają się z wyborem, który może zmienić bieg wydarzeń, a ich działania prowadzą do nieodwracalnych konsekwencji. Spektakl skłania do refleksji nad wolną wolą, nieuchronnością losu i odpowiedzialnością za własne wybory. Z pomocą wciągającej dramaturgii oraz poruszających dialogów, spektakl ukazuje, jak delikatna jest granica między tym, co możemy kontrolować, a tym, co jest zapisane w naszych losach.", "Zatrzymać Przeznaczenie", "zatrzymac_przeznaczenie.jpg", "Spektakl o postaci, która staje w obliczu nieuchronnego przeznaczenia.", new DateTime(2026, 10, 9, 3, 0, 0, 0, DateTimeKind.Unspecified) },
                { 12, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, new DateTime(2026, 10, 8, 6, 0, 0, 0, DateTimeKind.Unspecified), new Guid("3c229abc-c4e2-41e9-9aad-487cd733f8a5"), 20, false, "Wystawa 'Nowe Perspektywy' zaprasza do odkrywania sztuki współczesnej z zupełnie nowych punktów widzenia. Artyści wykorzystują różnorodne techniki, od tradycyjnych obrazów po innowacyjne instalacje, które angażują widza w interaktywną formę prezentacji. Każda praca na wystawie to zaproszenie do zastanowienia się nad tym, jak sztuka może zmieniać nasze postrzeganie rzeczywistości. To także próba przekroczenia granic tradycyjnych konwencji, poszukiwania nowych środków wyrazu i głębokiej refleksji nad naturą współczesnej sztuki.", "Nowe Perspektywy", "nowe_perspektywy.jpg", "Wystawa sztuki współczesnej, która zaprasza do odkrywania świata z nowych punktów widzenia.", new DateTime(2026, 10, 8, 4, 0, 0, 0, DateTimeKind.Unspecified) }
            });

        migrationBuilder.InsertData(
            table: "HallRent",
            columns: new[] { "Id", "DeleteDate", "EndDate", "HallId", "HallRentGuid", "HallRentPDFName", "IsDeleted", "PaymentAmount", "PaymentType", "RentDate", "StartDate", "UserId" },
            values: new object[,]
            {
                { 1, null, new DateTime(2026, 11, 13, 8, 0, 0, 0, DateTimeKind.Unspecified), 12, new Guid("48972d7a-ab0d-4827-bdd6-2002dc1f1e08"), "wynajem_sali_1.pdf", false, 899.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "4" },
                { 2, null, new DateTime(2026, 11, 14, 4, 0, 0, 0, DateTimeKind.Unspecified), 13, new Guid("3ad58762-60f0-4753-bdf7-c9c7e3eb775c"), "wynajem_sali_2.pdf", false, 699.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "3" },
                { 3, null, new DateTime(2026, 11, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), 14, new Guid("38daa558-0f6e-414a-913c-c500d41d5dc5"), "wynajem_sali_3.pdf", false, 399.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "3" },
                { 4, null, new DateTime(2026, 11, 16, 1, 0, 0, 0, DateTimeKind.Unspecified), 15, new Guid("e690b490-7387-490c-89df-bd9eaf2cc36b"), "wynajem_sali_4.pdf", false, 150.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "2" }
            });

        migrationBuilder.InsertData(
            table: "Seat",
            columns: new[] { "Id", "Column", "GridColumn", "GridRow", "HallId", "Row", "SeatNr", "SeatTypeId" },
            values: new object[,]
            {
                { 1, 1m, 1m, 1m, 1, 1m, 1m, 1 },
                { 2, 2m, 2m, 1m, 1, 1m, 2m, 1 },
                { 3, 3m, 3m, 1m, 1, 1m, 3m, 1 },
                { 4, 4m, 4m, 1m, 1, 1m, 4m, 1 },
                { 5, 1m, 1m, 1m, 2, 1m, 1m, 2 },
                { 6, 2m, 2m, 1m, 2, 1m, 2m, 2 },
                { 7, 3m, 3m, 1m, 2, 1m, 3m, 1 },
                { 8, 4m, 4m, 1m, 2, 1m, 4m, 2 },
                { 9, 1m, 1m, 1m, 3, 1m, 1m, 3 },
                { 10, 2m, 2m, 1m, 3, 1m, 2m, 3 },
                { 11, 3m, 3m, 1m, 3, 1m, 3m, 3 },
                { 12, 4m, 4m, 1m, 3, 1m, 4m, 3 },
                { 13, 1m, 1m, 1m, 4, 1m, 1m, 3 },
                { 14, 1m, 1m, 1m, 5, 1m, 1m, 1 },
                { 15, 2m, 2m, 1m, 5, 1m, 2m, 1 },
                { 16, 3m, 3m, 1m, 5, 1m, 3m, 1 },
                { 17, 4m, 4m, 1m, 5, 1m, 4m, 1 },
                { 18, 1m, 1m, 1m, 9, 1m, 1m, 1 },
                { 19, 2m, 2m, 1m, 9, 1m, 2m, 1 },
                { 20, 3m, 3m, 1m, 9, 1m, 3m, 1 },
                { 21, 4m, 4m, 1m, 9, 1m, 4m, 1 },
                { 22, 1m, 1m, 1m, 12, 1m, 1m, 1 },
                { 23, 2m, 2m, 1m, 12, 1m, 2m, 1 },
                { 24, 3m, 3m, 1m, 12, 1m, 3m, 1 },
                { 25, 4m, 4m, 1m, 12, 1m, 4m, 1 },
                { 26, 1m, 1m, 1m, 6, 1m, 1m, 2 },
                { 27, 2m, 2m, 1m, 6, 1m, 2m, 2 },
                { 28, 3m, 3m, 1m, 6, 1m, 3m, 1 },
                { 29, 4m, 4m, 1m, 6, 1m, 4m, 2 },
                { 30, 1m, 1m, 1m, 10, 1m, 1m, 2 },
                { 31, 2m, 2m, 1m, 10, 1m, 2m, 2 },
                { 32, 3m, 3m, 1m, 10, 1m, 3m, 1 },
                { 33, 4m, 4m, 1m, 10, 1m, 4m, 2 },
                { 34, 1m, 1m, 1m, 13, 1m, 1m, 2 },
                { 35, 2m, 2m, 1m, 13, 1m, 2m, 2 },
                { 36, 3m, 3m, 1m, 13, 1m, 3m, 1 },
                { 37, 4m, 4m, 1m, 13, 1m, 4m, 2 },
                { 38, 1m, 1m, 1m, 7, 1m, 1m, 3 },
                { 39, 2m, 2m, 1m, 7, 1m, 2m, 3 },
                { 40, 3m, 3m, 1m, 7, 1m, 3m, 3 },
                { 41, 4m, 4m, 1m, 7, 1m, 4m, 3 },
                { 42, 1m, 1m, 1m, 14, 1m, 1m, 3 },
                { 43, 2m, 2m, 1m, 14, 1m, 2m, 3 },
                { 44, 3m, 3m, 1m, 14, 1m, 3m, 3 },
                { 45, 4m, 4m, 1m, 14, 1m, 4m, 3 },
                { 46, 1m, 1m, 1m, 8, 1m, 1m, 3 },
                { 47, 1m, 1m, 1m, 11, 1m, 1m, 3 },
                { 48, 1m, 1m, 1m, 15, 1m, 1m, 3 },
                { 49, 1m, 1m, 1m, 16, 1m, 1m, 3 },
                { 50, 2m, 2m, 1m, 16, 1m, 2m, 3 },
                { 51, 3m, 3m, 1m, 16, 1m, 3m, 3 },
                { 52, 4m, 4m, 1m, 16, 1m, 4m, 3 },
                { 53, 1m, 1m, 1m, 17, 1m, 1m, 2 },
                { 54, 2m, 2m, 1m, 17, 1m, 2m, 2 },
                { 55, 3m, 3m, 1m, 17, 1m, 3m, 1 },
                { 56, 4m, 4m, 1m, 17, 1m, 4m, 2 },
                { 57, 1m, 1m, 1m, 18, 1m, 1m, 1 },
                { 58, 2m, 2m, 1m, 18, 1m, 2m, 1 },
                { 59, 3m, 3m, 1m, 18, 1m, 3m, 1 },
                { 60, 4m, 4m, 1m, 18, 1m, 4m, 1 },
                { 61, 1m, 1m, 1m, 19, 1m, 1m, 3 },
                { 62, 2m, 2m, 1m, 19, 1m, 2m, 3 },
                { 63, 3m, 3m, 1m, 19, 1m, 3m, 3 },
                { 64, 4m, 4m, 1m, 19, 1m, 4m, 3 },
                { 65, 1m, 1m, 1m, 20, 1m, 1m, 3 }
            });

        migrationBuilder.InsertData(
            table: "Festival_Event",
            columns: new[] { "EventId", "FestivalId" },
            values: new object[,]
            {
                { 1, 1 },
                { 5, 1 },
                { 2, 2 },
                { 6, 2 },
                { 4, 3 },
                { 7, 3 }
            });

        migrationBuilder.InsertData(
            table: "HallRent_AdditionalServices",
            columns: new[] { "AdditionalServicesId", "HallRentId" },
            values: new object[,]
            {
                { 1, 2 },
                { 2, 2 },
                { 3, 2 },
                { 2, 3 },
                { 4, 4 },
                { 5, 4 }
            });

        migrationBuilder.InsertData(
            table: "Ticket",
            columns: new[] { "Id", "DeleteDate", "EventId", "FestivalId", "IsDeleted", "Price", "TicketTypeId" },
            values: new object[,]
            {
                { 1, null, 1, null, false, 24.99m, 1 },
                { 2, null, 2, null, false, 34.99m, 1 },
                { 3, null, 3, null, false, 29.99m, 1 },
                { 4, null, 4, null, false, 19.99m, 1 },
                { 5, null, 1, 1, false, 19.99m, 1 },
                { 6, null, 5, 1, false, 19.99m, 1 },
                { 7, null, 2, 2, false, 29.99m, 2 },
                { 8, null, 6, 2, false, 29.99m, 2 },
                { 9, null, 5, null, false, 24.99m, 1 },
                { 10, null, 6, null, false, 32.99m, 1 },
                { 11, null, 7, null, false, 34.99m, 1 },
                { 12, null, 8, null, false, 19.99m, 1 }
            });

        migrationBuilder.InsertData(
            table: "Reservation",
            columns: new[] { "Id", "DeleteDate", "EndDate", "EventPassId", "IsDeleted", "PaymentAmount", "PaymentType", "ReservationDate", "ReservationGuid", "StartDate", "TicketId", "TicketImagesFolder", "TicketPDFFileName", "TotalAdditionalPaymentAmount", "TotalAddtionalPaymentPercentage", "TotalDiscount", "UserId" },
            values: new object[,]
            {
                { 1, null, new DateTime(2026, 11, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), null, false, 24.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("53538b58-f885-4f4a-b675-a4aa4063ccf3"), new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "53538b58-f885-4f4a-b675-a4aa4063ccf3", "eventflow_bilet_test_53538b58-f885-4f4a-b675-a4aa4063ccf3.pdf", 2.5m, 10m, 0m, "4" },
                { 2, null, new DateTime(2026, 11, 14, 3, 0, 0, 0, DateTimeKind.Unspecified), null, false, 34.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("ed8b9230-223b-4609-8d13-aa6017edad09"), new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "ed8b9230-223b-4609-8d13-aa6017edad09", "eventflow_bilet_test_ed8b9230-223b-4609-8d13-aa6017edad09.pdf", 0m, 0m, 0m, "2" },
                { 3, null, new DateTime(2026, 11, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), null, false, 29.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f9a076c4-3475-4a28-a60c-6e0e3c03731a"), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "f9a076c4-3475-4a28-a60c-6e0e3c03731a", "eventflow_bilet_test_f9a076c4-3475-4a28-a60c-6e0e3c03731a.pdf", 7.5m, 25m, 0m, "3" },
                { 4, null, new DateTime(2026, 11, 16, 3, 0, 0, 0, DateTimeKind.Unspecified), null, false, 19.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("de1d6773-f027-4888-996a-0296e5c52708"), new DateTime(2026, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "de1d6773-f027-4888-996a-0296e5c52708", "eventflow_bilet_test_de1d6773-f027-4888-996a-0296e5c52708.pdf", 0m, 0m, 0m, "3" },
                { 5, null, new DateTime(2026, 11, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), null, false, 19.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("0b74ec7b-933b-4163-afa5-e0997681dccd"), new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "0b74ec7b-933b-4163-afa5-e0997681dccd", "eventflow_bilet_test_0b74ec7b-933b-4163-afa5-e0997681dccd.pdf", 2m, 10m, 0m, "2" },
                { 6, null, new DateTime(2026, 12, 13, 1, 0, 0, 0, DateTimeKind.Unspecified), null, false, 19.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("0b74ec7b-933b-4163-afa5-e0997681dccd"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "0b74ec7b-933b-4163-afa5-e0997681dccd", "eventflow_bilet_test_0b74ec7b-933b-4163-afa5-e0997681dccd.pdf", 2m, 10m, 0m, "2" },
                { 7, null, new DateTime(2026, 11, 14, 3, 0, 0, 0, DateTimeKind.Unspecified), null, false, 29.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("806cade1-2685-43dc-8cfc-682fc4229db6"), new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "806cade1-2685-43dc-8cfc-682fc4229db6", "eventflow_bilet_test_806cade1-2685-43dc-8cfc-682fc4229db6.pdf", 0m, 0m, 0m, "2" },
                { 8, null, new DateTime(2026, 12, 15, 2, 0, 0, 0, DateTimeKind.Unspecified), null, false, 29.99m, PaymentType.PayU, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("806cade1-2685-43dc-8cfc-682fc4229db6"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "806cade1-2685-43dc-8cfc-682fc4229db6", "eventflow_bilet_test_806cade1-2685-43dc-8cfc-682fc4229db6.pdf", 0m, 0m, 0m, "2" }
            });

        migrationBuilder.InsertData(
            table: "Reservation_Seat",
            columns: new[] { "ReservationId", "SeatId" },
            values: new object[,]
            {
                { 1, 26 },
                { 2, 38 },
                { 3, 14 },
                { 4, 46 },
                { 5, 29 },
                { 6, 33 },
                { 7, 41 },
                { 8, 20 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Event_CategoryId",
            table: "Event",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Event_HallId",
            table: "Event",
            column: "HallId");

        migrationBuilder.CreateIndex(
            name: "IX_Event_Period",
            table: "Event",
            column: "Period")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "IX_EventPass_PassTypeId",
            table: "EventPass",
            column: "PassTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_EventPass_Period",
            table: "EventPass",
            column: "Period")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "IX_EventPass_UserId",
            table: "EventPass",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Festival_Period",
            table: "Festival",
            column: "Period")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "IX_Festival_Event_EventId",
            table: "Festival_Event",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Festival_Partner_PartnerId",
            table: "Festival_Partner",
            column: "PartnerId");

        migrationBuilder.CreateIndex(
            name: "IX_Hall_HallTypeId",
            table: "Hall",
            column: "HallTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_HallRent_HallId",
            table: "HallRent",
            column: "HallId");

        migrationBuilder.CreateIndex(
            name: "IX_HallRent_Period",
            table: "HallRent",
            column: "Period")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "IX_HallRent_UserId",
            table: "HallRent",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_HallRent_AdditionalServices_AdditionalServicesId",
            table: "HallRent_AdditionalServices",
            column: "AdditionalServicesId");

        migrationBuilder.CreateIndex(
            name: "IX_HallType_Equipment_HallTypeId",
            table: "HallType_Equipment",
            column: "HallTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Reservation_EventPassId",
            table: "Reservation",
            column: "EventPassId");

        migrationBuilder.CreateIndex(
            name: "IX_Reservation_Period",
            table: "Reservation",
            column: "Period")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "IX_Reservation_TicketId",
            table: "Reservation",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_Reservation_UserId",
            table: "Reservation",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Reservation_Seat_SeatId",
            table: "Reservation_Seat",
            column: "SeatId");

        migrationBuilder.CreateIndex(
            name: "IX_Seat_HallId",
            table: "Seat",
            column: "HallId");

        migrationBuilder.CreateIndex(
            name: "IX_Seat_SeatTypeId",
            table: "Seat",
            column: "SeatTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_EventId",
            table: "Ticket",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_FestivalId",
            table: "Ticket",
            column: "FestivalId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_TicketTypeId",
            table: "Ticket",
            column: "TicketTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.Sql(ObjectRelationalSql.CreateInheritance);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(ObjectRelationalSql.DropInheritance);

        migrationBuilder.DropTable(
            name: "FAQ");

        migrationBuilder.DropTable(
            name: "Festival_Event");

        migrationBuilder.DropTable(
            name: "Festival_Partner");

        migrationBuilder.DropTable(
            name: "HallRent_AdditionalServices");

        migrationBuilder.DropTable(
            name: "HallType_Equipment");

        migrationBuilder.DropTable(
            name: "News");

        migrationBuilder.DropTable(
            name: "Reservation_Seat");

        migrationBuilder.DropTable(
            name: "Partner");

        migrationBuilder.DropTable(
            name: "AdditionalServices");

        migrationBuilder.DropTable(
            name: "HallRent");

        migrationBuilder.DropTable(
            name: "Equipment");

        migrationBuilder.DropTable(
            name: "Reservation");

        migrationBuilder.DropTable(
            name: "Seat");

        migrationBuilder.DropTable(
            name: "EventPass");

        migrationBuilder.DropTable(
            name: "Ticket");

        migrationBuilder.DropTable(
            name: "SeatType");

        migrationBuilder.DropTable(
            name: "EventPassType");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Event");

        migrationBuilder.DropTable(
            name: "Festival");

        migrationBuilder.DropTable(
            name: "TicketType");

        migrationBuilder.DropTable(
            name: "EventCategory");

        migrationBuilder.DropTable(
            name: "Hall");

        migrationBuilder.DropTable(
            name: "HallType");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:Enum:partner_kind", "MediaPatron,Organizer,Partner,Sponsor")
            .OldAnnotation("Npgsql:Enum:payment_method", "Pass,PayU")
            .OldAnnotation("Npgsql:Enum:user_role", "Admin,User");

        migrationBuilder.Sql(ObjectRelationalSql.DropDomains);
    }
}

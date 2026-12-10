using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Query.Abstract;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoUserRepository(MongoContext context) : IUserRepository
    {
        private readonly MongoContext _context = context;

        private static FilterDefinitionBuilder<UserDocument> Filter => Builders<UserDocument>.Filter;

        public async Task<User?> FindByEmailAsync(string email)
        {
            var pattern = new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(email)}$", "i");
            var documents = await _context.ReadAsync(_context.Users, Filter.Regex(document => document.Email, pattern), Builders<UserDocument>.Sort.Ascending(document => document.Id), limit: 1);
            return (await _context.LoadAsync(documents, _context.Materialize)).FirstOrDefault();
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            if (!TryGetDocumentId(id, out var documentId))
            {
                return null;
            }

            if (!_context.TrackedUsers.TryGetValue(id, out var user))
            {
                var documents = await _context.ReadAsync(_context.Users, Filter.Eq(document => document.Id, documentId), limit: 1);
                user = (await _context.LoadAsync(documents, _context.Materialize)).FirstOrDefault();
                if (user == null)
                {
                    return null;
                }
            }

            var reservations = await _context.ReadAsync(_context.Reservations, Builders<ReservationDocument>.Filter.Eq(document => document.UserId, documentId));
            var eventPasses = await _context.ReadAsync(_context.EventPasses, Builders<EventPassDocument>.Filter.Eq(document => document.UserId, documentId));
            var hallRents = await _context.ReadAsync(_context.HallRents, Builders<HallRentDocument>.Filter.Eq(document => document.UserId, documentId));
            foreach (var document in reservations)
            {
                _context.Materialize(document);
            }

            foreach (var document in eventPasses)
            {
                _context.Materialize(document);
            }

            foreach (var document in hallRents)
            {
                _context.Materialize(document);
            }

            await _context.ResolveAsync();
            return user;
        }

        public async Task<IReadOnlyList<User>> GetPageAsync(QueryObject query)
        {
            var documents = await _context.ReadAsync(_context.Users, Filter.Empty, Builders<UserDocument>.Sort.Ascending(document => document.Id));
            var users = await _context.LoadAsync(documents, _context.Materialize);
            return users.AsQueryable()
                        .SortBy(query.SortBy, query.SortDirection)
                        .GetPage(query.PageNumber, query.PageSize)
                        .ToList();
        }

        public Task AddAsync(User user)
        {
            _context.Add(user);
            return Task.CompletedTask;
        }

        public void Update(User user)
        {
            _context.Update(user);
        }

        public async Task<int> CountAsync()
        {
            return (int)await _context.CountAsync(_context.Users, Filter.Empty);
        }

        public async Task<int> CountRegisteredInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.RegisteredDate, startDate) & Filter.Lte(document => document.RegisteredDate, endDate);
            return (int)await _context.CountAsync(_context.Users, filter);
        }

        public async Task<double?> GetAverageAgeAsync()
        {
            var today = DateTime.Now.Date;
            var find = _context.Session == null ? _context.Users.Find(Filter.Empty) : _context.Users.Find(_context.Session, Filter.Empty);
            var birthDates = await find.Project(document => document.DateOfBirth).ToListAsync();
            if (birthDates.Count == 0)
            {
                return null;
            }

            return birthDates.Average(date => (today - date.Date).TotalDays) / 365;
        }

        private static bool TryGetDocumentId(string id, out Guid documentId)
        {
            try
            {
                documentId = UserIds.ToDocumentId(id);
                return true;
            }
            catch (FormatException)
            {
                documentId = Guid.Empty;
                return false;
            }
        }
    }
}

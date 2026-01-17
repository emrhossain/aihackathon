using MongoDB.Driver;
using MongoDB.Bson;
using UserManagement.Domain.Interfaces;
using UserManagement.Domain.Models;
using UserManagement.Infrastructure.Entities;
using System.Linq.Expressions;

namespace UserManagement.Infrastructure.Repositories;

public class MongoUserRepository : IUserRepository
{
    private readonly IMongoCollection<UserEntity> _users;

    public MongoUserRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<UserEntity>("Users");

        var emailIndex = new CreateIndexModel<UserEntity>(
            Builders<UserEntity>.IndexKeys.Ascending(u => u.Email),
            new CreateIndexOptions { Unique = true });

        _users.Indexes.CreateOne(emailIndex);
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await GetByIdAsync(id, false);
    }

    public async Task<User?> GetByIdAsync(string id, bool includeDeleted)
    {
        var filter = includeDeleted
            ? Builders<UserEntity>.Filter.Eq(u => u.Id, id)
            : Builders<UserEntity>.Filter.And(
                Builders<UserEntity>.Filter.Eq(u => u.Id, id),
                Builders<UserEntity>.Filter.Eq(u => u.IsDeleted, false));

        var entity = await _users.Find(filter).FirstOrDefaultAsync();
        return MapToDomain(entity);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        var entities = await _users.Find(u => !u.IsDeleted).ToListAsync();
        return entities.Select(MapToDomain).Where(u => u != null).Cast<User>();
    }

    public async Task AddAsync(User user)
    {
        var entity = MapToEntity(user);
        await _users.InsertOneAsync(entity);
        user.Id = entity.Id;
    }

    public async Task UpdateAsync(User user)
    {
        var entity = MapToEntity(user);
        await _users.ReplaceOneAsync(u => u.Id == entity.Id, entity);
    }

    public async Task DeleteAsync(string id)
    {
        var update = Builders<UserEntity>.Update.Set(u => u.IsDeleted, true);
        await _users.UpdateOneAsync(u => u.Id == id, update);
    }

    public async Task<IEnumerable<User>> FindAsync(Expression<Func<User, bool>> predicate)
    {
        // For simplicity, we just fetch all and filter in memory, keeping it easy for now.
        // In a real app, we'd want to translate the Expression to MongoDB Filter.
        var entities = await _users.Find(_ => true).ToListAsync();
        return entities.Select(MapToDomain)
                       .Where(u => u != null)
                       .Cast<User>()
                       .AsQueryable()
                       .Where(predicate)
                       .ToList();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var entity = await _users.Find(u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted).FirstOrDefaultAsync();
        return MapToDomain(entity);
    }

    public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
    {
        var entity = await _users.Find(u => u.PhoneNumber == phoneNumber && !u.IsDeleted).FirstOrDefaultAsync();
        return MapToDomain(entity);
    }

    public async Task<User?> GetDeletedByEmailAsync(string email)
    {
        var entity = await _users.Find(u => u.Email.ToLower() == email.ToLower() && u.IsDeleted).FirstOrDefaultAsync();
        return MapToDomain(entity);
    }

    public async Task<User?> GetDeletedByPhoneNumberAsync(string phoneNumber)
    {
        var entity = await _users.Find(u => u.PhoneNumber == phoneNumber && u.IsDeleted).FirstOrDefaultAsync();
        return MapToDomain(entity);
    }

    private User? MapToDomain(UserEntity? entity)
    {
        if (entity == null) return null;
        return new User
        {
            Id = entity.Id,
            DisplayName = entity.DisplayName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            DateOfBirth = entity.DateOfBirth,
            PasswordHash = entity.PasswordHash,
            CreatedAt = entity.CreatedAt,
            IsDeleted = entity.IsDeleted
        };
    }

    private UserEntity MapToEntity(User user)
    {
        return new UserEntity
        {
            Id = string.IsNullOrEmpty(user.Id) ? ObjectId.GenerateNewId().ToString() : user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth,
            PasswordHash = user.PasswordHash,
            CreatedAt = user.CreatedAt == default ? DateTime.UtcNow : user.CreatedAt,
            IsDeleted = user.IsDeleted
        };
    }
}

using System.Data;
using Dapper;
using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryAPI.Repositories.Interfaces;

namespace InventoryAPI.Repositories;

public class UserRepository : IUserRepository
{
    private readonly SqlConnectionFactory _factory;

    public UserRepository(SqlConnectionFactory factory) => _factory = factory;

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var conn = _factory.Create();
        var hash = BCrypt.Net.BCrypt.HashPassword("123456");
        Console.WriteLine(hash);
        return await conn.QuerySingleOrDefaultAsync<User>(
            "sp_GetUserByUsername",
            new { Username = username },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        using var conn = _factory.Create();
        return await conn.QuerySingleOrDefaultAsync<User>(
            "sp_GetUserById",
            new { UserId = userId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(string username, string email, string passwordHash, int roleId)
    {
        using var conn = _factory.Create();
        return await conn.ExecuteScalarAsync<int>(
            "sp_CreateUser",
            new { Username = username, Email = email, PasswordHash = passwordHash, RoleId = roleId },
            commandType: CommandType.StoredProcedure);
    }
}

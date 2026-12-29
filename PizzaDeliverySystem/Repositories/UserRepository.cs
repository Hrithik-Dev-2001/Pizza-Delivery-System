using System.Data;
using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the IUserRepository promise.
public class UserRepository : BaseRepository, IUserRepository
{
    private const string Select =
        "SELECT Id, Email, FullName, PhoneNumber, PasswordHash, AccessFailedCount, LockoutEnd FROM AspNetUsers ";

    public UserRepository(IDatabase database) : base(database)
    {
    }

    public ApplicationUser? FindByEmail(string email)
    {
        return FindOne(Select + "WHERE NormalizedEmail = @Value", email.Trim().ToUpperInvariant());
    }

    public ApplicationUser? FindById(string id)
    {
        return FindOne(Select + "WHERE Id = @Value", id);
    }

    public bool Exists(string email)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT COUNT(*) FROM AspNetUsers WHERE Email = @Email OR UserName = @Email", connection);
        AddValue(command, "@Email", email);
        return HasRows(command);
    }

    // Saves the new user and gives them a role.
    public void Add(ApplicationUser user, string role)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        var command = new SqlCommand(
            "INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, " +
            "PasswordHash, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, " +
            "AccessFailedCount, FullName, CreatedAt) " +
            "VALUES (@Id, @Email, @Normalized, @Email, @Normalized, 1, " +
            "@Hash, @Stamp, @Phone, 0, 0, 1, 0, @FullName, @CreatedAt)", connection, transaction);
        AddValue(command, "@Id", user.Id);
        AddValue(command, "@Email", user.Email);
        AddValue(command, "@Normalized", user.Email!.ToUpperInvariant());
        AddValue(command, "@Hash", user.PasswordHash);
        AddValue(command, "@Stamp", Guid.NewGuid().ToString());
        AddValue(command, "@Phone", user.PhoneNumber);
        AddValue(command, "@FullName", user.FullName);
        AddValue(command, "@CreatedAt", user.CreatedAt);
        command.ExecuteNonQuery();

        var roleCommand = new SqlCommand(
            "INSERT INTO AspNetUserRoles (UserId, RoleId) SELECT @UserId, Id FROM AspNetRoles WHERE Name = @Role",
            connection, transaction);
        AddValue(roleCommand, "@UserId", user.Id);
        AddValue(roleCommand, "@Role", role);
        roleCommand.ExecuteNonQuery();

        transaction.Commit();
    }

    public void SaveLoginState(ApplicationUser user)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "UPDATE AspNetUsers SET AccessFailedCount = @Count, LockoutEnd = @LockoutEnd, " +
            "PasswordHash = @Hash WHERE Id = @Id", connection);
        AddValue(command, "@Count", user.AccessFailedCount);
        AddValue(command, "@Hash", user.PasswordHash);
        AddValue(command, "@Id", user.Id);

        // This column needs its type named, even when it is empty.
        var lockout = command.Parameters.Add("@LockoutEnd", SqlDbType.DateTimeOffset);
        if (user.LockoutEnd == null)
        {
            lockout.Value = DBNull.Value;
        }
        else
        {
            lockout.Value = user.LockoutEnd;
        }

        command.ExecuteNonQuery();
    }

    public void SavePassword(ApplicationUser user)
    {
        using var connection = Open();
        var command = new SqlCommand("UPDATE AspNetUsers SET PasswordHash = @Hash WHERE Id = @Id", connection);
        AddValue(command, "@Hash", user.PasswordHash);
        AddValue(command, "@Id", user.Id);
        command.ExecuteNonQuery();
    }

    public List<string> GetRoles(string userId)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT r.Name FROM AspNetRoles r INNER JOIN AspNetUserRoles ur ON ur.RoleId = r.Id " +
            "WHERE ur.UserId = @UserId", connection);
        AddValue(command, "@UserId", userId);

        var roles = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            roles.Add((string)reader["Name"]);
        }

        return roles;
    }

    public void AddRoleIfMissing(string role)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = @Name) " +
            "INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES (@Id, @Name, @Normalized)", connection);
        AddValue(command, "@Id", Guid.NewGuid().ToString());
        AddValue(command, "@Name", role);
        AddValue(command, "@Normalized", role.ToUpperInvariant());
        command.ExecuteNonQuery();
    }

    private ApplicationUser? FindOne(string sql, string value)
    {
        using var connection = Open();
        var command = new SqlCommand(sql, connection);
        AddValue(command, "@Value", value);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var user = new ApplicationUser();
        user.Id = (string)reader["Id"];
        user.Email = reader["Email"] as string;
        user.FullName = reader["FullName"] as string;
        user.PhoneNumber = reader["PhoneNumber"] as string;
        user.PasswordHash = reader["PasswordHash"] as string;
        user.AccessFailedCount = (int)reader["AccessFailedCount"];

        if (reader["LockoutEnd"] != DBNull.Value)
        {
            user.LockoutEnd = (DateTimeOffset)reader["LockoutEnd"];
        }

        return user;
    }
}

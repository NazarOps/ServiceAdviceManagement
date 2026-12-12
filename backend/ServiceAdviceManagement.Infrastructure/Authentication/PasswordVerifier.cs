using Microsoft.AspNetCore.Identity;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Infrastructure.Authentication;

public sealed class PasswordVerifier : IPasswordVerifier
{
    private static readonly PasswordHasher<User> Hasher = new();
    private static readonly User Dummy = new();
    private static readonly string DummyHash = Hasher.HashPassword(Dummy, Guid.NewGuid().ToString());

    public bool Verify(User? user, string password) =>
        Hasher.VerifyHashedPassword(user ?? Dummy, user?.PasswordHash ?? DummyHash, password) != PasswordVerificationResult.Failed;
}

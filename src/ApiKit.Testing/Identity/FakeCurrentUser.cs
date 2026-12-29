using ApiKit.Abstractions;

namespace ApiKit.Testing.Identity;

public sealed class FakeCurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; set; }
    public Guid? UserId { get; set; }
    public string? Email { get; set; }

    public static FakeCurrentUser Authenticated(Guid? userId = null, string email = "test@example.com")
    {
        return new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = userId ?? Guid.CreateVersion7(),
            Email = email
        };
    }

    public static FakeCurrentUser Anonymous()
    {
        return new FakeCurrentUser();
    }
}
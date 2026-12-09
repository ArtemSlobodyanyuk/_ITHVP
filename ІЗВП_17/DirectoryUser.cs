namespace UserDirectory;

internal sealed record DirectoryUser(string Name, string Email, UserAddress Address);

internal sealed record UserAddress(string City);

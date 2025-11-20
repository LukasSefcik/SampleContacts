namespace SampleContacts.Models;

public class UserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users = new();

    public UserRepository()
    {
        _users["gilbert.johnston@example.com"] = new User(
            1,
            "gilbert.johnston@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["noa.leroy@example.com"] = new User(
            2,
            "noa.leroy@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["brooklyn.beijersbergen@example.com"] = new User(
            3,
            "brooklyn.beijersbergen@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["iam.olivier@example.com"] = new User(
            4,
            "iam.olivier@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["karla.kristensen@example.com"] = new User(
            5,
            "karla.kristensen@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["janko.hrasko@example.com"] = new User(
            6,
            "janko.hrasko@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI="
        );
        _users["admin@example.com"] = new User(
            7,
            "admin@example.com",
            "UMMZqDlyjpmLjSxiB4vJBVh8acSbd1+euXakYdytdNI=",
            true
        );
    }

    /// <inheritdoc/>
    public User GetByEmail(string email) => _users.GetValueOrDefault(email);
}
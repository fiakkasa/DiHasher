using OneOf;

namespace DiHasher;

public interface IHasherService
{
    OneOf<string, Exception> Hash(string input);
}

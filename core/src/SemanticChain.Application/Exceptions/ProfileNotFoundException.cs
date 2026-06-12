namespace SemanticChain.Application.Exceptions;

public sealed class ProfileNotFoundException : ApplicationException
{
    public ProfileNotFoundException(string profileId)
        : base($"Profile '{profileId}' was not found.")
    {
        ProfileId = profileId;
    }

    public string ProfileId { get; }
}
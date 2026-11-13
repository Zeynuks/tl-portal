using Application.Interfaces;

namespace Application.UseCases.Files
{
    public sealed record FileDownload( string Name, string ContentType, StoredFileContent Content );
}
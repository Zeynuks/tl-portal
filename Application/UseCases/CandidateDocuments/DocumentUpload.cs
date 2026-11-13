using System.Diagnostics.CodeAnalysis;
using Domain.Files;

namespace Application.UseCases.CandidateDocuments
{
    public sealed record DocumentUpload( Stream Content, string OriginalName, long Length, string? Label )
    {
        public const long MaxBytes = 10 * 1024 * 1024;

        internal async Task<DocumentUploadMetadata?> ReadMetadataAsync( CancellationToken cancellationToken )
        {
            string name = Path.GetFileName( OriginalName.Replace( '\\', '/' ) ).Trim();
            if ( Length is < 5 or > MaxBytes ||
                 string.IsNullOrWhiteSpace( name ) ||
                 name.Length > StoredFile.MaxOriginalNameLength ||
                 name.Any( char.IsControl ) ||
                 !Content.CanSeek )
            {
                return null;
            }

            byte[] header = new byte[ Math.Min( Length, 8 ) ];
            await Content.ReadExactlyAsync( header, cancellationToken );
            Content.Position = 0;

            return TryGetMimeType( name, header, out string? mimeType )
                ? new DocumentUploadMetadata( name, mimeType, string.IsNullOrWhiteSpace( Label ) ? null : Label.Trim() )
                : null;
        }

        private static bool TryGetMimeType( string name, byte[] header, [NotNullWhen( true )] out string? mimeType )
        {
            mimeType = Path.GetExtension( name ).ToLowerInvariant() switch
            {
                ".pdf" when header.AsSpan().StartsWith( "%PDF-"u8 ) => "application/pdf",
                ".png" when header.AsSpan().StartsWith( new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 } ) => "image/png",
                ".jpg" or ".jpeg" when header.AsSpan().StartsWith( new byte[] { 255, 216, 255 } ) => "image/jpeg",
                _ => null
            };

            return mimeType is not null;
        }
    }

    internal sealed record DocumentUploadMetadata( string Name, string ContentType, string? Label );
}
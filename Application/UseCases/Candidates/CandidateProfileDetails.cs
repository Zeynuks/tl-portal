using System.Diagnostics.CodeAnalysis;
using Domain.Common;

namespace Application.UseCases.Candidates
{
    public sealed record CandidateProfileDetails(
        string FirstName,
        string LastName,
        string? Phone,
        string? HhProfileUrl )
    {
        internal string? NormalizedPhone => string.IsNullOrWhiteSpace( Phone ) ? null : Phone.Trim();
        internal string? NormalizedProfileUrl => string.IsNullOrWhiteSpace( HhProfileUrl ) ? null : HhProfileUrl.Trim();

        internal bool TryGetName( [NotNullWhen( true )] out PersonName? name )
        {
            name = null;
            string? url = NormalizedProfileUrl;
            if ( url is not null &&
                 ( !Uri.TryCreate( url, UriKind.Absolute, out Uri? address ) ||
                   address.Scheme is not ("http" or "https") ||
                   !string.IsNullOrEmpty( address.UserInfo ) ) )
            {
                return false;
            }

            return PersonName.TryCreate( FirstName, LastName, out name );
        }
    }
}
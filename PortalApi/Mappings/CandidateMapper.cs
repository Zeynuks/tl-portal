using Application.UseCases.Candidates;
using Contracts.CandidateDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class CandidateMapper
    {
        [MapperIgnoreSource( nameof( CreateCandidateRequest.Email ) )]
        public partial CandidateProfileDetails ToDetails( CreateCandidateRequest request );

        public partial CandidateProfileDetails ToDetails( UpdateCandidateProfileRequest request );
        public partial CandidateDto ToDto( CandidateResult candidate );
    }
}
using Application.UseCases.CandidateDocuments;
using Contracts.CandidateDocumentDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class CandidateDocumentMapper
    {
        public partial CandidateDocumentDto ToDto( CandidateDocumentResult document );
    }
}
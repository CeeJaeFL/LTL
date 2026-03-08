using LTL.Common.Contracts.Requests;
using LTL.Common.Contracts.Responses;

namespace LTL.Common.Interfaces
{
    public interface IKDefinitions
    {
        public Task<GetKDefinitionRequest> GetKDefinitionAsync(int id);
        public Task<GetKDefinitionRequest> GetAllKDefinitionsAsync();
    }
}

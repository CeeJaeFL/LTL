using LTL.Common.Contracts.Requests;
using LTL.Common.Interfaces;
using System;

namespace LTL.Server.Endpoints.KDefinitions
{
    public class KDefinitionsEndpoint : IKDefinitions
    {
        public async Task<GetKDefinitionRequest> GetKDefinitionAsync(int id)
        {
            // TODO
            await Task.Delay(100);
            return new GetKDefinitionRequest { Id = id };
        }

        public async Task<GetAllKDefinitionRequest> GetAllKDefinitionsAsync()
        {
            // TODO
            await Task.Delay(100);
            return new GetAllKDefinitionRequest { Id = 0 };
        }
    }
}

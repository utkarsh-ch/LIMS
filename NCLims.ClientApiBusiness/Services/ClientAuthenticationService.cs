using NCLims.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.Services
{
    public interface IClientAuthenticationService
    {
        int? AuthenticateClient(string apiId, string apiKey);
    }
    public class ClientAuthenticationService : IClientAuthenticationService
    {
        private readonly NCLimsContextFactory _ctxFactory;

        public ClientAuthenticationService(NCLimsContextFactory ctxFactory)
        {
            _ctxFactory = ctxFactory;
        }

        public int? AuthenticateClient(string apiId, string apiKey)
        {
            using var ctx = _ctxFactory.Create;

            var client = ctx.Clients.Where(c => c.LimsClientApiID == apiId && c.LimsClientApiKey == apiKey && c.Active && !c.Deleted).SingleOrDefault();

            if (client == null)
            {
                return null;
            }

            return client.Id;
        }
    }
}

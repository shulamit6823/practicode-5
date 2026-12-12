using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _service;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(
            IGitHubService service, IMemoryCache cache)
        {
            _service = service;
            _cache = cache;
        }


        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            List<RepositoryInfo>? result;
            var cache =_cache.TryGetValue("portfolio", out  result);
            if (cache)
                return result;
            result = await _service.GetPortfolio();
            _cache.Set("portfolio", result, TimeSpan.FromMinutes(5));
            return result;
        }

        public async Task<List<Repository>> SearchRepositories(string? name = null, Language? language = null, string? username = null)
        {
            return await _service.SearchRepositories(name, language, username);
        }
    }
}

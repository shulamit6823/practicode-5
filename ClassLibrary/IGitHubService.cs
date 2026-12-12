using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolio();

        Task<List<Repository>> SearchRepositories(
            string? name = null,
            Language? language = null,
            string? username = null);
    }
}

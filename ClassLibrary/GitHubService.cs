using CVSite.Service;
using Octokit;
using Microsoft.Extensions.Options;

namespace ClassLibrary
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _client = new GitHubClient(
                new ProductHeaderValue("CVSite"));

            var token = options.Value.Token;
            var tokenAuth = new Credentials(token);
            _client.Credentials = tokenAuth;
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var repos = await _client.Repository.GetAllForCurrent();
            var portfolio = new List<RepositoryInfo>();
            foreach (var item in repos)
            {
                var repo = new RepositoryInfo();
                repo.Name = item.FullName;
                repo.Stars = item.StargazersCount;
                repo.Homepage = item.Homepage;
                // Get all programming languages
                var languages = await _client.Repository
                    .GetAllLanguages(item.Id);

                repo.Languages = languages.Select(l => l.Name).ToList();
                // Get the latest commit
                try
                {
                    var commits = await _client.Repository.Commit.GetAll(
                        item.Id,
                        new CommitRequest(),
                        new ApiOptions { PageCount = 1, PageSize = 1 });

                    repo.LastCommit = commits.FirstOrDefault()
                        ?.Commit.Committer.Date;
                }
                catch (ApiException ex) when (
                    ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    repo.LastCommit = null;
                }

                // Get all pull requests
                var pullRequests = await _client.PullRequest
                    .GetAllForRepository(item.Id,
                        new PullRequestRequest
                        {
                            State = ItemStateFilter.All
                        });

                repo.PullRequests = pullRequests.Count;
                portfolio.Add(repo);

            }
            return portfolio;
        }

        public async Task<List<Repository>> SearchRepositories(
       string? name = null,
       Language? language = null,
       string? username = null)
        {
            var client = new GitHubClient(
                new ProductHeaderValue("CVSite"));

            var request = new SearchRepositoriesRequest(
                name ?? "stars:>=0");

            if (name != null)
                request.In = new[] { InQualifier.Name };

            if (language != null)
                request.Language = language;

            if (username != null)
                request.User = username;

            var result = await client.Search.SearchRepo(request);

            return result.Items.ToList();
        }

    }

}

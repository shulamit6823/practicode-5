using ClassLibrary;
using CVSite.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Octokit;

namespace CVSite.API.Controllers
{
    public class GitHubController : Controller
    {
        public readonly IGitHubService _igitHubService;
        public readonly IMemoryCache _memoryCache;
        public GitHubController(IGitHubService gitHubService, IMemoryCache memoryCache)
        {
            _igitHubService = gitHubService;
            _memoryCache = memoryCache;
        }
        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var portfolio = await _igitHubService.GetPortfolio();
            return Ok(portfolio);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
    string? name = null,
    Language? language = null,
    string? username = null)
        {
            var repository = await _igitHubService.SearchRepositories(name, language, username);
            return Ok(repository);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}

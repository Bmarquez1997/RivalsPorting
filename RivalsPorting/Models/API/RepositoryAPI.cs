using System.Linq;
using System.Threading.Tasks;
using RestSharp;
using RivalsPorting.Models.API.Base;
using RivalsPorting.Models.API.Responses;

namespace RivalsPorting.Models.API;

public class RepositoryAPI(RestClient client) : APIBase(client)
{
    private const string GITHUB_MAIN_BASE = "https://raw.githubusercontent.com/Bmarquez1997/RivalsPorting/refs/heads/main";

    public const string REPOSITORY_URL = $"{GITHUB_MAIN_BASE}/API/Repository.json";
    public const string REPO_MAPPINGS_URL = $"{GITHUB_MAIN_BASE}/API/Mappings.json";
    public const string DEPOT_MAPPINGS_URL = "https://raw.githubusercontent.com/SpaceDepot/rivals-depot/refs/heads/main/Mappings.json";
    public const string NEWS_URL = $"{GITHUB_MAIN_BASE}/API/News.json";
    public const string FEATURED_ART_URL = $"{GITHUB_MAIN_BASE}/API/FeaturedArt.json";

    public async Task<RepositoryResponse?> GetRepositoryAsync(string url = REPOSITORY_URL)
    {
        return await ExecuteAsync<RepositoryResponse>(url);
    }

    public async Task<NewsResponse?> GetNewsAsync(string url = NEWS_URL)
    {
        return await ExecuteAsync<NewsResponse>(url);
    }

    public async Task<FeaturedArtResponse?> GetFeaturedArtAsync(string url = FEATURED_ART_URL)
    {
        return await ExecuteAsync<FeaturedArtResponse>(url);
    }

    public async Task<MappingsResponse[]?> Mappings()
    {
        var depotTask = ExecuteAsync<MappingsResponse[]>(DEPOT_MAPPINGS_URL);
        var repoTask = ExecuteAsync<MappingsResponse[]>(REPO_MAPPINGS_URL);
        var depot = await depotTask.ConfigureAwait(false);
        var repo = await repoTask.ConfigureAwait(false);

        var merged = (depot ?? [])
            .Concat(repo ?? [])
            .Where(m => !string.IsNullOrWhiteSpace(m.URL))
            .OrderByDescending(m => m.Uploaded)
            .ToArray();

        return merged.Length > 0 ? merged : null;
    }
}
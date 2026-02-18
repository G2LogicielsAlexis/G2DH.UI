using G2DH.UI.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace G2DH.UI.Services
{
    public class NavItem
    {
        public string Title { get; set; }
        public string Href { get; set; }
        public string Icon { get; set; }
    }

    public class NavManager
    {
        private readonly AppRegistrationService appRegistrationService;

        public IReadOnlyList<NavItem> NavItems { get; private set; } = [];

        public NavManager(AppRegistrationService appRegistrationService) 
        {
            this.appRegistrationService = appRegistrationService;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            var manifest = await appRegistrationService.GetAppRegistrationAsync(cancellationToken);

            var items = new List<NavItem>();
            using var httpClient = new HttpClient();

            foreach (var site in manifest.Sites)
            {
                using HttpResponseMessage httpResponse = await httpClient.GetAsync($"{site.Url}/api/siteinfo", cancellationToken);

                httpResponse.EnsureSuccessStatusCode();

                var response = await httpResponse.Content.ReadFromJsonAsync<ItemsResponse<NavigationInfo>>(cancellationToken);

                var navItems = response.Items.Select(x => new NavItem
                {
                    Title = x.Title,
                    Href = site.Url,
                    Icon = x.Icon
                });

                items.AddRange(navItems);
            }

            NavItems = items;
        }
    }
}

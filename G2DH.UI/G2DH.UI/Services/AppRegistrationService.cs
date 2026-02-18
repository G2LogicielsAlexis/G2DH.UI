using Microsoft.Data.SqlClient;
using System.Data;

namespace G2DH.UI.Services
{
    public class AppRegistration
    {
        public int Id { get; init; }
        public IList<AppRegistrationSite> Sites { get; init; }
    }

    public class AppRegistrationSite
    {
        public int Id { get; init; }
        public int AppRegistrationId { get; init; }
        public string Url { get; init; }
    }

    public class AppRegistrationService
    {
        private readonly string connectionString;
        private readonly string appId;

        public AppRegistrationService(string connectionString, string appId)
        {
            this.connectionString = connectionString;
            this.appId = appId;
        }

        public async Task<AppRegistration> GetAppRegistrationAsync(CancellationToken cancellationToken = default)
        {
            // TODO: Load parent as seperate query and then load sites, instead of doing a join. This is to avoid loading all sites if there are multiple apps with the same appId.

            ArgumentNullException.ThrowIfNull(appId, nameof(appId));

            const string query = @"
SELECT ARS.Id, ARS.AppRegistrationId, ARS.Url
FROM AppRegistrationSite ARS
INNER JOIN AppRegistration AR ON ARS.AppRegistrationId = AR.Id
WHERE AppId = @pAppId";

            await using var connection = new SqlConnection(connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@pAppId", SqlDbType.NVarChar).Value = appId;

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var sites = new List<AppRegistrationSite>();
            int idOrdinal = reader.GetOrdinal("Id");
            int appRegistrationIdOrdinal = reader.GetOrdinal("AppRegistrationId");
            int urlOrdinal = reader.GetOrdinal("Url");

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var site = new AppRegistrationSite
                {
                    Id = reader.GetInt32(idOrdinal),
                    AppRegistrationId = reader.GetInt32(appRegistrationIdOrdinal),
                    Url = reader.GetString(urlOrdinal)
                };

                sites.Add(site);
            }

            var appRegistration = new AppRegistration
            {
                Id = sites.Select(x => x.AppRegistrationId).First(),
                Sites = sites
            };

            return appRegistration;
        }
    }
}

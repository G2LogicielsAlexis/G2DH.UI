using System.Text.Json.Serialization;

namespace G2DH.UI.Models
{
    public sealed record ItemsResponse<T>(
        [property: JsonPropertyName("items")] IEnumerable<T> Items);

    public sealed record NavigationInfo(
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("icon")] string Icon);
}

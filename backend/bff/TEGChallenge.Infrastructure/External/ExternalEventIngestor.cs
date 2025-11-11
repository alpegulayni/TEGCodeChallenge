using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TEGChallenge.Application.Interfaces;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Infrastructure.External;

public sealed class ExternalEventIngestor : IExternalEventIngestor
{
    private readonly HttpClient _http;
    private readonly string _url = @"https://teg-coding-challenge.s3.ap-southeast-2.amazonaws.com/events/event-data.json";

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public ExternalEventIngestor(HttpClient http) => _http = http;

    public async Task<(IReadOnlyList<Venue>, IReadOnlyList<Event>, string?)> FetchNormalizeWithEtagAsync(
        string? lastEtag, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, _url);
        if (!string.IsNullOrWhiteSpace(lastEtag))
            req.Headers.TryAddWithoutValidation("If-None-Match", lastEtag);

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);

        if (res.StatusCode == HttpStatusCode.NotModified)
            return (Array.Empty<Venue>(), Array.Empty<Event>(), "NotModified");

        res.EnsureSuccessStatusCode();
        var etag = res.Headers.ETag?.Tag;

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var json = await reader.ReadToEndAsync(ct);

        var root = new RootDto();

        try
        {

            root = JsonSerializer.Deserialize<RootDto>(json, JsonOpts) ?? new RootDto();
        }
        catch (Exception ex)
        {
            var aa = "";
        }


        // Normalize Venues
        var venues = (root.venues ?? [])
            .Where(v => v.Id > 0)
            .Select(v =>
            {
                var name = string.IsNullOrWhiteSpace(v.Name) ? $"Venue {v.Id}" : v.Name!;
                var location = !string.IsNullOrWhiteSpace(v.Location)
                    ? v.Location!
                    : string.Join(", ", new[] { v.City, v.State }.Where(s => !string.IsNullOrWhiteSpace(s)))
                      is { Length: > 0 } s ? s : "Unknown";

                return Venue.Create(v.Id, name, v.Capacity ?? 0, location);
            })
            .ToList();


        var venueIds =  venues.Select(x => x.Id).ToHashSet();

        // Normalize Events
        var events = (root.events ?? [])
            .Where(e => e.Id > 0)
            .Select(e =>
            {
                var name = string.IsNullOrWhiteSpace(e.Name) ? $"Event {e.Id}" : e.Name!;
                var start = e.StartDate; // already DateTimeOffset?
                var vid =  e.VenueId ?? 0;
                return (e, name, start, vid);
            })
            .Where(t => t.vid != 0 && venueIds.Contains(t.vid))
            .Select(t => Event.Create(t.e.Id, t.name, t.start, t.vid, t.e.Description))
            .ToList();

        return (venues, events, etag);
    }

    // ---------- DTOs (internal) ----------
    private sealed class RootDto
    {
        [JsonPropertyName("venues")] public List<VenueDto>? venues { get; set; }
        [JsonPropertyName("events")] public List<EventDto>? events { get; set; }
    }

    private sealed class VenueDto
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("capacity")] public int? Capacity { get; set; }
        [JsonPropertyName("location")] public string? Location { get; set; }
        [JsonPropertyName("city")] public string? City { get; set; }
        [JsonPropertyName("state")] public string? State { get; set; }
    }

    private sealed class EventDto
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("description")] public string? Description { get; set; }

        // Handles ISO 8601 strings automatically
        [JsonPropertyName("startDate")] public DateTimeOffset? StartDate { get; set; }

        // Support variations: venueId / VenueID / venueID
        [JsonPropertyName("venueId")] public long? VenueId { get; set; }
    }
}

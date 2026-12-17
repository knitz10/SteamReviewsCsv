using System.Text.Json.Serialization;
using CsvHelper.Configuration.Attributes;

namespace SteamReviewsCsv
{

    internal class SteamResponse
    {
        [JsonPropertyName("response")]
        public ReviewPage? Response { get; set; }
    }

    internal class ReviewPage
    {
        [JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        [JsonPropertyName("reviews")]
        public List<Review>? Reviews { get; set; }
    }

    internal class Review
    {
        public int? ID { get; set; }
        [JsonPropertyName("recommendationid")]
        [Name("Recommendation ID")]
        public string? RecommendationId { get; set; }

        [JsonPropertyName("author")]
        [Name("Author")]
        public Author? Author { get; set; }

        [Name("Recommendation URL")]
        public string? RecommendationUrl =>
        $"https://steamcommunity.com/profiles/{Author.SteamId}/recommended/{App.AppIdStatic}/";

        [JsonPropertyName("language")]
        [Name("Language")]
        public string? Language { get; set; }

        [JsonPropertyName("review")]
        [Name("Review Text")]
        public string? ReviewText { get; set; }

        [JsonPropertyName("timestamp_created")]
        [Ignore]
        public long TimestampCreated { get; set; }
        [Name("Date Created")]
        public DateTime DateCreated =>
        DateTimeOffset.FromUnixTimeSeconds(TimestampCreated).LocalDateTime;

        [JsonPropertyName("timestamp_updated")]
        [Ignore]
        public long TimestampUpdated { get; set; }
        [Name("Date Updated")]
        public DateTime DateUpdated =>
        DateTimeOffset.FromUnixTimeSeconds(TimestampUpdated).LocalDateTime;

        [JsonPropertyName("voted_up")]
        [Ignore]
        public bool VotedUp { get; set; }
        [Name("Vote")]
        public string? Vote =>
        VotedUp ? "positive" : "negative";

        [JsonPropertyName("votes_up")]
        [Name("Votes Up")]
        public int? VotesUp { get; set; }

        [JsonPropertyName("votes_funny")]
        [Name("Votes Funny")]
        public int? VotesFunny { get; set; }

        [JsonPropertyName("weighted_vote_score")]
        [Name("Weighted Vote Score")]
        public double? WeightedVoteScore { get; set; }

        [JsonPropertyName("comment_count")]
        [Name("Comment Count")]
        public int? CommentCount { get; set; }

        [JsonPropertyName("steam_purchase")]
        [Name("Steam Purchase")]
        public bool? SteamPurchase { get; set; }

        [JsonPropertyName("received_for_free")]
        [Name("Received for Free")]
        public bool? ReceivedForFree { get; set; }

        [JsonPropertyName("refunded")]
        [Name("Refunded")]
        public bool? Refunded { get; set; }

        [JsonPropertyName("written_during_early_access")]
        [Name("Written During Early Access")]
        public bool? WrittenDuringEarlyAccess { get; set; }

        [JsonPropertyName("developer_response")]
        [Name("Developer Response")]
        public string? DeveloperResponse {get; set;}

        [JsonPropertyName("primarily_steam_deck")]
        [Name("Primarily Steam Deck")]
        public bool? PrimarilySteamDeck { get; set; }

        [JsonPropertyName("timestamp_dev_responded")]
        [Ignore]
        public long? TimestampDevResponded { get; set; }

        [Name("Developer Response Date")]
        public DateTime? DeveloperResponseDate => TimestampDevResponded is long timestamp
            ? DateTimeOffset.FromUnixTimeSeconds(timestamp).LocalDateTime : null;

        [JsonPropertyName("hardware")]
        [Name("Hardware")]
        public Hardware? Hardware { get; set; }
    }

    internal class Hardware
    {
        public int? ReviewID { get; set; }

        [JsonPropertyName("os")]
        [Name("Operating System")]
        public string? Os { get; set; }

        [JsonPropertyName("cpu_name")]
        [Name("CPU Name")]
        public string? CpuName { get; set; }

        [JsonPropertyName("adapter_description")]
        [Name("Adapter Description")]
        public string? AdapterDescription { get; set; }

        [JsonPropertyName("system_ram")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        [Name("System RAM")]
        public ulong? SystemRam { get; set; }

        [JsonPropertyName("vram_size")]
        [Name("VRAM Size")]
        public uint? VramSize { get; set; }
    }

    internal class Author
    {
        public int? ReviewID { get; set; }

        [JsonPropertyName("steamid")]
        [Name("Steam ID")]
        public string? SteamId { get; set; }

        [JsonPropertyName("num_reviews")]
        [Name("Number of Reviews")]
        public int? NumReviews { get; set; }

        [JsonPropertyName("playtime_forever")]
        [Name("Playtime Forever")]
        public int? PlaytimeForever { get; set; }

        [JsonPropertyName("playtime_last_two_weeks")]
        [Name("Playtime Last Two Weeks")]
        public int? PlaytimeLastTwoWeeks { get; set; }

        [JsonPropertyName("playtime_at_review")]
        [Name("Playtime at Review")]
        public int? PlaytimeAtReview { get; set; }

        [JsonPropertyName("deck_playtime_at_review")]
        [Name("Deck Playtime at Review")]
        public int? DeckPlaytimeAtReview { get; set; }

        [JsonPropertyName("last_played")]
        [Ignore]
        public long LastPlayed { get; set; }

        [Name("Last Played")]
        public DateTime LastPlayedDateTime =>
            DateTimeOffset.FromUnixTimeSeconds(LastPlayed).LocalDateTime;
    }
}

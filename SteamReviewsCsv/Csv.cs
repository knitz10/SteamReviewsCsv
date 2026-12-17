using CsvHelper;
using System.Globalization;
using CsvHelper.Configuration.Attributes;
namespace SteamReviewsCsv
{
    internal class Csv
    {
        public static void SaveCsv(List<Review> reviews, string gameName, bool useRecommendedOutput, CustomOutput customOutput, bool useAdditionalOutput)
        {
            var FullRecords = new List<Review>(reviews);
            var HardwareRecords = new List<Hardware>();



            foreach (var review in reviews)
            {
                if (review.Hardware != null)
                {
                    HardwareRecords.Add(review.Hardware);
                }
            }

            var AuthorRecords = new List<Author>();

            foreach (var review in reviews)
            {
                AuthorRecords.Add(review.Author);
            }

            // Full Records
            using (var writer = new StreamWriter($"{gameName}_reviews_FullRecords.csv"))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(FullRecords);
            }

            // Author Records
            if (useAdditionalOutput)
            {
                using var writer = new StreamWriter($"{gameName}_reviews_AuthorRecords.csv");
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(AuthorRecords);
            }

            // Hardware Records
            if (useAdditionalOutput)
            {
                using var writer = new StreamWriter($"{gameName}_reviews_HardwareRecords.csv");
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(HardwareRecords);
            }

            // Custom Output
            if (customOutput.Fields.Count > 0)
            {
                using var writer = new StreamWriter($"{gameName}_reviews_CustomOutput.csv");
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                using var reader = new StreamReader($"{gameName}_reviews_FullRecords.csv");
                using var fullFile = new CsvReader(reader, CultureInfo.InvariantCulture);
                var records = fullFile.GetRecords<ReviewCsv>();
                foreach (var field in customOutput.Fields)
                {
                    csv.WriteField(field);
                }
                csv.NextRecord();
                foreach (var record in records)
                {
                    foreach (var field in customOutput.Fields)
                    {
                        csv.WriteField(
                        record.GetType()
                        .GetProperty(field)?
                        .GetValue(record)?
                        .ToString() ?? ""
                        );
                    }

                    csv.NextRecord();
                }
            }

            // Recommended Output
            if (useRecommendedOutput)
            {
                using var writer = new StreamWriter($"{gameName}_reviews_RecommendedOutput.csv");
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                using var reader = new StreamReader($"{gameName}_reviews_FullRecords.csv");
                using var fullFile = new CsvReader(reader, CultureInfo.InvariantCulture);
                var records = fullFile.GetRecords<ReviewCsv>();
                CustomOutput RecommendedOutput = CustomOutput.Parse("ID,SteamId,Language,DateCreated,PlaytimeAtReview,PlaytimeForever,ReviewText,Vote,VotesUp,VotesFunny,WeightedVoteScore,SteamPurchase,ReceivedForFree,WrittenDuringEarlyAccess");
                foreach (var field in RecommendedOutput.Fields)
                {
                    csv.WriteField(field);
                }
                csv.NextRecord();
                foreach (var record in records)
                {
                    foreach (var field in RecommendedOutput.Fields)
                    {
                        csv.WriteField(
                        record.GetType()
                        .GetProperty(field)?
                        .GetValue(record)?
                        .ToString() ?? ""
                        );
                    }

                    csv.NextRecord();
                }
            }
        }
    }

    internal class CustomOutput
    {
        public List<string> Fields { get; set; }
        public CustomOutput(List<string> fields) { this.Fields = fields; }

        public static CustomOutput Parse(string input)
        {
            var fields = input.Split(',').ToList();
            return new CustomOutput(fields);
        }
    }

    internal class ReviewCsv
    {
        // Review
        [Name("ID")]
        public int ID { get; set; }

        [Name("Recommendation ID")]
        public string? RecommendationId { get; set; }
        [Name("Recommendation URL")]
        public string? RecommendationUrl { get; set; }

        // Author
        [Name("Steam ID")]
        public string? SteamId { get; set; }
        [Name("Number of Reviews")]
        public int NumReviews { get; set; }
        [Name("Playtime Forever")]
        public int PlaytimeForever { get; set; }
        [Name("Playtime Last Two Weeks")]
        public int PlaytimeLastTwoWeeks { get; set; }
        [Name("Playtime at Review")]
        public int PlaytimeAtReview { get; set; }
        [Name("Deck Playtime at Review")]
        public int? DeckPlaytimeAtReview { get; set; }
        [Name("Last Played")]
        public DateTime LastPlayedDateTime { get; set; }

        // Review content
        [Name("Language")]
        public string? Language { get; set; }
        [Name("Review Text")]
        public string? ReviewText { get; set; }

        [Name("Date Created")]
        public DateTime DateCreated { get; set; }

        [Name("Date Updated")]
        public DateTime DateUpdated { get; set; }

        [Name("Vote")]
        public string? Vote { get; set; }

        [Name("Votes Up")]
        public int VotesUp { get; set; }
        [Name("Votes Funny")]
        public int VotesFunny { get; set; }

        [Name("Weighted Vote Score")]
        public double WeightedVoteScore { get; set; }

        [Name("Comment Count")]
        public int CommentCount { get; set; }

        [Name("Steam Purchase")]
        public bool SteamPurchase { get; set; }
        [Name("Received for Free")]
        public bool ReceivedForFree { get; set; }
        [Name("Refunded")]
        public bool Refunded { get; set; }
        [Name("Written During Early Access")]
        public bool WrittenDuringEarlyAccess { get; set; }
        [Name("Developer Response")]
        public string? DeveloperResponse {get; set;}
        [Name("Developer Response Date")]
        public DateTime? DeveloperResponseDate { get; set; }
        [Name("Primarily Steam Deck")]
        public bool PrimarilySteamDeck { get; set; }

        // Hardware
        [Name("System RAM")]
        public ulong? SystemRam { get; set; }
        [Name("Operating System")]
        public string? Os { get; set; }
        [Name("CPU Name")]
        public string? CpuName { get; set; }
        [Name("Adapter Description")]
        public string? AdapterDescription { get; set; }
        [Name("VRAM Size")]
        public int? VramSize { get; set; }
    }
}

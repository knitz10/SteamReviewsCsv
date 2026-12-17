using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using CsvHelper.Configuration.Attributes;

namespace SteamReviewsCsv
{
    internal class App
    {
        public static int AppIdStatic = 440;


        public App(int appId)
        {
            AppIdStatic = appId;
        }

        public async Task<List<Review>> GetReviews(CustomFilters customFilters)
        {
            string filter = "recent";
            string language = "all";
            string reviewType = "all";
            string purchaseType = "all";
            int numPerPage = 100;
            string cursor = "*";

            HttpClient client = new();

            List<Review> allReviews = [];

            while (true)
            {
                string selectedFilter = string.IsNullOrWhiteSpace(customFilters.filter) ? filter : customFilters.filter;
                var input = new Dictionary<string, object>
                {
                    ["appid"] = AppIdStatic,
                    ["filter"] = selectedFilter switch { "all" or "all-doesnt-work" => 0, "recent" => 1, "updated" => 2, "funny" => 3, _ => throw new ArgumentException($"Unknown filter: {selectedFilter}") },
                    ["languages"] = new[] { string.IsNullOrWhiteSpace(customFilters.language) ? language : customFilters.language },
                    ["review_type"] = (string.IsNullOrWhiteSpace(customFilters.reviewType) ? reviewType : customFilters.reviewType) switch { "all" => 0, "positive" => 1, "negative" => 2, var value => throw new ArgumentException($"Unknown review type: {value}") },
                    ["purchase_type"] = (string.IsNullOrWhiteSpace(customFilters.purchaseType) ? purchaseType : customFilters.purchaseType) switch { "steam" => 0, "all" => 1, "non_steam_purchase" => 2, var value => throw new ArgumentException($"Unknown purchase type: {value}") },
                    ["num_per_page"] = customFilters.numPerPage > 0 ? customFilters.numPerPage : numPerPage,
                    ["filter_offtopic_activity"] = customFilters.filterOfftopicActivity != 0,
                    ["cursor"] = cursor
                };
                if (!string.IsNullOrWhiteSpace(customFilters.dayRange)) input["day_range"] = int.Parse(customFilters.dayRange);
                string requestUrl = "https://api.steampowered.com/IUserReviewsService/GetAppReviews/v1/?input_json=" +
                    Uri.EscapeDataString(JsonSerializer.Serialize(input));
                // Only prints the request URL if the debugger is attached, to avoid cluttering the console in normal use
                if (Program.debugMode) { Console.WriteLine($"Requesting: {requestUrl}"); }
                var response = await client.GetAsync(requestUrl);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new Exception($"Steam returned {response.StatusCode} which was not OK");
                }

                var json = await response.Content.ReadAsStringAsync();

                var steamResponse = JsonSerializer.Deserialize<SteamResponse>(json)?.Response
                    ?? throw new Exception("Steam returned a response without review data");

                if (steamResponse?.Reviews == null ||
                steamResponse.Reviews.Count == 0)
                {
                    break;
                }

                allReviews.AddRange(steamResponse.Reviews);
                if (steamResponse.Reviews.Count < (customFilters.numPerPage > 0 ? customFilters.numPerPage : numPerPage))
                {
                    break;
                }
                cursor = steamResponse.Cursor ?? throw new Exception("Steam did not return a pagination cursor");
            }
            for (int i = 0; i < allReviews.Count; i++)
            {
                allReviews[i].ID = i + 1;
                #pragma warning disable CS8602 // Dereference of a possibly null reference.
                if (allReviews[i].Hardware != null) { allReviews[i].Hardware.ReviewID = i + 1; }
                allReviews[i].Author.ReviewID = i + 1;
                #pragma warning restore CS8602 // Dereference of a possibly null reference.

            }

            return allReviews;
        }
    }

    internal class CustomFilters
    {
        public string filter = "recent";
        public string language = "all";
        public string reviewType = "all";
        public string purchaseType = "all";
        public string dayRange = "";
        public int numPerPage = 100;
        public int startOffset = 0;
        public int filterOfftopicActivity = 0;
        public CustomFilters(string filter, string language, string reviewType, string purchaseType, string dayRange, int numPerPage, int startOffset, int filterOfftopicActivity)
        {
            this.filter = filter;
            this.language = language;
            this.reviewType = reviewType;
            this.purchaseType = purchaseType;
            this.dayRange = dayRange;
            this.numPerPage = numPerPage;
            this.startOffset = startOffset;
            this.filterOfftopicActivity = filterOfftopicActivity;
        }
    }

}

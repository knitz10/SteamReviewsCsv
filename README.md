# SteamReviewsCsv

This tool allows for easy downloading reviews from Steam using the [IUserReviewsService/GetAppReviews](https://partner.steamgames.com/doc/webapi/IUserReviewsService#GetAppReviews) endpoint.

You can customize the Url's filters and have a custom csv output if you wish to. More on that further down.

## Usage

To run this program, open your Cmd/Terminal, because this is a console application, and run ```path/to/program/binary``` (for example ```C:/Users/{YourUsername}/Downloads/SteamReviewCsv.exe``` on Windows)

**This program supports these arguments:**

- ```--help``` - shows general help
- ```{appID/Steam URL}``` - The appID of the game/app on Steam you'd want to get the reviews of(for example: 440). You can find it in the url:<br>[https://store.steampowered.com/app/**440**/Team_Fortress_2/](https://store.steampowered.com/app/440/Team_Fortress_2/). You can also use the full url. 
- ```--use-recommended-output``` - also include the recommended (by me) output. Off by default.
- ```--additional-output``` - also include Author Records and Hardware Records separately. Off by default.
- ```--custom-output``` - when used correctly, the app will generate an additional {appId}_reviews_CustomOutput.csv, which will have whatever values you set. Comma separated(example: ID,SteamId,ReviewText). Fields written in *italic* are fields modified/added by me to make it easier for you - the user.

  <details><summary>Available values</summary>
        <details>
        <summary>Review</summary>
            - ID - Id of the review in the csv<br>
            - RecommendationId - The unique id of the recommendation<br>
            - <i>RecommendationUrl</i> - The url(based on the id) of the recommendation<br>
            - Language - language the user indicated when authoring the review<br>
            - ReviewText - text of written review<br>
            <!-- - TimestampCreated - date the review was created (unix timestamp)<br> -->
            - <i>DateCreated</i> - date the review was created<br>
            <!-- - TimestampUpdated - date the review was last updated (unix timestamp)<br> -->
            - <i>DateUpdated</i> - date the review was last updated<br>
            - <i>Vote</i> - Vote in written text (positive/negative)<br>
            - VotesUp - the number of users that found this review helpful<br>
            - VotesFunny - the number of users that found this review funny<br>
            - WeightedVoteScore - helpfulness score<br>
            - CommentCount - number of comments posted on this review<br>
            - SteamPurchase - <b>true</b> if the user purchased the game on Steam<br>
            - ReceivedForFree - <b>true</b> if the user checked a box saying they got the app for free<br>
            - Refunded - <b>true</b> if the author was refunded for the app<br>
            - WrittenDuringEarlyAccess - <b>true</b> if the user posted this review while the game was in Early Access<br>
            - DeveloperResponse - text of the developer response, if any<br>
            - DeveloperResponseDate - date of the developer response, if any<br>
            - PrimarilySteamDeck - <b>true</b> if the author played primarily on Steam Deck when writing the review<br>
    </details>
    <details>
    <summary>Author</summary>
            - ReviewID - Id of the review in the csv<br>
            - SteamId - SteamID of user<br>
            - NumReviews - number of reviews written by the user<br>
            - PlaytimeForever - lifetime playtime in this app, in minutes<br>
            - PlaytimeLastTwoWeeks - playtime in the past two weeks, in minutes<br>
            - PlaytimeAtReview - playtime when the review was written, in minutes<br>
            - DeckPlaytimeAtReview - Steam Deck playtime when the review was written, in minutes, if reported<br>
            - LastPlayedDateTime - time for when the user last played<br>
    </details>
    <details>
    <summary>Hardware</summary>
            - ReviewID - Id of the review in the CSV<br>
            - Os - operating system reported by the Steam client<br>
            - CpuName - CPU reported by the Steam client<br>
            - AdapterDescription - GPU reported by the Steam client<br>
            - SystemRam - system RAM in MB<br>
            - VramSize - video RAM in MB<br>
    </details>
</details>

- ```--custom-filters``` - when used correctly(parameter by parameter(can be null)), the app will use customized filters in the URL. Not recommended to use, and for example: ```recent,english,positive,non_steam_purchase,10,30,0,0```. It maps to ```filter,language,review_type,purchase_type,day_range,num_per_page,start_offset,filter_offtopic_activity```. `start_offset` is retained in the CLI for compatibility but is ignored by the new API. Filters: `all` (helpful), `recent`, `updated`, `funny`; review types: `all`, `positive`, `negative`; purchase types: `steam`, `all`, `non_steam_purchase`. `language` accepts one Steam API language code or `all`; `day_range` applies only to the helpful filter. To find out more about these, look at [Steam's docs](https://partner.steamgames.com/doc/webapi/IUserReviewsService#GetAppReviews).

## How to build for different systems (single file release):
<!-- Ngl, this is more for me than anyone haha -->
Windows: ```dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true```

Linux: ```dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true```

Intel Mac: ```dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true```

Apple Silicon Mac: ```dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true```

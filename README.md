# Club Search: Assignment 5 (Q1a, Q2c, Q2d, Q3, Q4)

## Where each question is answered
| Question | Where |
|---|---|
| **1a** Default page + Service Directory | `ClubSearchWeb/Default.aspx`: intro, how to sign up, how to test (test-case table), Member/Staff buttons, Service Directory with TryIt links, deployment URL row |
| **2c** Session state | `ClubSearchWeb/SearchHistory.cs` (recently viewed clubs) |
| **2d** User control | `ClubSearchWeb/ClubStatsSearch.ascx` (search bar + View Statistics) |
| **3** Web service | `ClubStatsWebService/` (`ClubStatsService.svc`, 3 operations, reads `App_Data/Clubs.xml`) |
| **4** Integrated application | `ClubSearch.sln`: Default page links everything; `StaffStatsTryIt.aspx` runs the user control, Session state, and every service operation together |

## Solution layout
```
ClubSearch.sln
ClubStatsWebService/          service project (IIS Express port 50451)
  IClubStatsService.cs, ClubStatsService.svc(.cs), App_Data/Clubs.xml, Web.config
ClubSearchWeb/                web application (IIS Express port 50450)
  Default.aspx                public home page + Service Directory (Q1a)
  StaffStatsTryIt.aspx        TryIt: user control, session info, direct service calls
  ClubStatsSearch.ascx        user control (Q2d)
  SearchHistory.cs            Session state (Q2c)
  ClubStatsServiceProxy.cs    client contract + helper that calls the service
  Member/Member.aspx, Staff/Staff.aspx   placeholders (completed in A6)
  Web.config, Web.Release.config
```

## Run it locally
1. Unzip, then open **ClubSearch.sln** in Visual Studio 2022 (needs the "ASP.NET and web
   development" workload). If VS asks to retarget .NET Framework 4.7.2, accept or pick 4.8.
2. Right-click the solution > **Configure Startup Projects** > **Multiple startup projects**, and
   set both projects to **Start**.
3. Press F5. Open `http://localhost:50450/Default.aspx`. The web app already points to the
   service at `http://localhost:50451/ClubStatsService.svc`.
4. Follow the test-case table on the Default page.

## Deploy to WebStrar
- **Service (required for A5):** right-click `ClubStatsWebService` > Publish > Folder. Zip the
  *contents* of the output folder (with `App_Data`) and upload it to **Page1**. To check it, open
  `/sites/websiteX/Page1/ClubStatsService.svc`.
- **Web app (optional for A5, required for A6):** publish `ClubSearchWeb` the same way and upload
  it to **Page0**. Publishing uses the Release config, which blanks the localhost URL, so the
  app automatically calls `../Page1/ClubStatsService.svc`. If the service goes in a different
  Page slot, change `DefaultRelativeUrl` in `ClubStatsServiceProxy.cs`.

## Canvas submission (A5 is individual)
Zip the whole `ClubStats` folder (source code, not the published output). Before submitting:
- Replace every `[Your Name]` and fill in the contribution percentages on the Default page.
- Put your WebStrar service URL in your submission comments.
- Download your own zip and test it on another machine, if you can.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;

namespace ClubStatsWebService
{
    /// Implementation of the Club Statistics service.
    /// Author / provider: Divyesh Kotthakota
    ///
    /// Data source: App_Data/Clubs.xml. Each club looks like:
    ///   <Club id="1">
    ///     <Name>Robotics Club</Name>
    ///     <Category>Engineering</Category>
    ///     <MemberCount>48</MemberCount>
    ///     <MeetingDay>Tuesday</MeetingDay>
    ///     <YearFounded>2012</YearFounded>
    ///   </Club>
    /// The file is read on every call, so clubs added later (e.g. by the Staff page
    /// in Assignment 6) show up immediately without restarting the service.
    public class ClubStatsService : IClubStatsService
    {
        // Virtual path of the XML data file, relative to this service's root folder.
        private const string DataFile = "~/App_Data/Clubs.xml";

        // Operation 1: statistics for one club
        public ClubStats GetClubStatistics(string clubName)
        {
            ClubStats result = new ClubStats();

            // Input validation: an empty search cannot match anything.
            if (string.IsNullOrWhiteSpace(clubName))
            {
                result.Found = false;
                result.Message = "Please enter a club name.";
                return result;
            }

            string target = clubName.Trim();

            // Look for an exact name match.
            XElement club = LoadClubs().FirstOrDefault(c =>
                string.Equals(ReadText(c, "Name"), target, StringComparison.OrdinalIgnoreCase));

            if (club == null)
            {
                result.Found = false;
                result.Message = "No club named \"" + target + "\" was found.";
                return result;
            }

            // Copy the club's fields into the data contract.
            result.Found = true;
            result.Name = ReadText(club, "Name");
            result.Category = ReadText(club, "Category");
            result.MemberCount = ReadInt(club, "MemberCount");
            result.MeetingDay = ReadText(club, "MeetingDay");
            result.YearFounded = ReadInt(club, "YearFounded");
            result.Message = "OK";
            return result;
        }

        // Operation 2: keyword search (partial matches on name or category)
        public string[] SearchClubs(string keyword)
        {
            string key = (keyword ?? string.Empty).Trim();

            return LoadClubs()
                .Where(c => key.Length == 0
                         || ReadText(c, "Name").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                         || ReadText(c, "Category").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(c => ReadText(c, "Name"))
                .OrderBy(name => name)
                .ToArray();
        }

        // Operation 3: totals for a whole category
        public CategoryStats GetCategoryStatistics(string category)
        {
            CategoryStats result = new CategoryStats();
            result.Category = (category ?? string.Empty).Trim();

            if (result.Category.Length == 0)
            {
                result.Message = "Please enter a category.";
                return result;
            }

            // All clubs in the requested category (case-insensitive).
            List<XElement> clubs = LoadClubs()
                .Where(c => string.Equals(ReadText(c, "Category"), result.Category,
                                          StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (clubs.Count == 0)
            {
                result.Message = "No clubs found in category \"" + result.Category + "\".";
                return result;
            }

            result.ClubCount = clubs.Count;
            result.TotalMembers = clubs.Sum(c => ReadInt(c, "MemberCount"));
            result.AverageMembers = Math.Round((double)result.TotalMembers / clubs.Count, 1);

            // The club with the most members in this category.
            XElement largest = clubs.OrderByDescending(c => ReadInt(c, "MemberCount")).First();
            result.LargestClub = ReadText(largest, "Name");
            result.Message = "OK";
            return result;
        }

        // Helper methods

        /// Loads every &lt;Club&gt; element from App_Data/Clubs.xml.
        private static List<XElement> LoadClubs()
        {
            string path = HostingEnvironment.MapPath(DataFile);
            XDocument doc = XDocument.Load(path);
            return doc.Root.Elements("Club").ToList();
        }

        /// Returns the trimmed text of a child element, or "" if it is missing.
        private static string ReadText(XElement club, string elementName)
        {
            XElement child = club.Element(elementName);
            return child == null ? string.Empty : child.Value.Trim();
        }

        /// Returns a child element as an int, or 0 if it is missing or not a number.
        private static int ReadInt(XElement club, string elementName)
        {
            int value;
            return int.TryParse(ReadText(club, elementName), out value) ? value : 0;
        }
    }
}

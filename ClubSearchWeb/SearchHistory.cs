using System;
using System.Collections.Generic;
using System.Web.SessionState;

namespace ClubSearchWeb
{
    /// Local component (2c) - Session state.
    /// Author / provider: Divyesh Kotthakota
    ///
    /// Keeps the list of clubs a staff member has viewed during the current
    /// session so they can jump back to a previous club with one click.
    /// The list is stored in Session["RecentClubSearches"] as a List&lt;string&gt;,
    /// newest first, with no duplicates and at most MaxItems entries.
    /// Session state lives on the server and lasts until the session times out
    /// (20 minutes of inactivity by default) or the browser session ends.
    public static class SearchHistory
    {
        private const string SessionKey = "RecentClubSearches";

        /// Maximum number of clubs remembered.
        public const int MaxItems = 5;

        ///Returns the history list, creating an empty one on first use.
        public static List<string> Get(HttpSessionState session)
        {
            List<string> history = session[SessionKey] as List<string>;
            if (history == null)
            {
                history = new List<string>();
                session[SessionKey] = history;
            }
            return history;
        }

        /// Records a club as the most recent search. If the club is already in the
        /// list it is moved to the top instead of being added twice.
        public static void Add(HttpSessionState session, string clubName)
        {
            if (string.IsNullOrWhiteSpace(clubName))
            {
                return;
            }

            List<string> history = Get(session);

            // Remove an existing entry for the same club (case-insensitive).
            history.RemoveAll(name => string.Equals(name, clubName, StringComparison.OrdinalIgnoreCase));

            // Newest search goes first.
            history.Insert(0, clubName);

            // Keep only the most recent MaxItems searches.
            if (history.Count > MaxItems)
            {
                history.RemoveRange(MaxItems, history.Count - MaxItems);
            }
        }

        ///Removes all saved searches for this session.
        public static void Clear(HttpSessionState session)
        {
            session.Remove(SessionKey);
        }
    }
}

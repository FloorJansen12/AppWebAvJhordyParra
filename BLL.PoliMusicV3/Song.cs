using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.PoliMusicV3
{
    /// <summary>
    /// Business Logic Layer for Song entity.
    /// Acts as intermediary between the presentation layer (WebAppPoliMusicV3)
    /// and the data access layer (DAL.PoliMusicV3).
    /// Follows the same pattern as BLL.User.cs.
    /// </summary>
    public class Song
    {
        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        /// <summary>
        /// Retrieves all songs with album and artist information.
        /// Delegates to DAL.PoliMusicV3.Song.GetSongs().
        /// </summary>
        /// <returns>DataTable containing song data.</returns>
        public DataTable GetSongs()
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).GetSongs();
        }

        /// <summary>
        /// Retrieves songs matching a search term.
        /// Delegates to DAL.PoliMusicV3.Song.GetSongsBySearch().
        /// </summary>
        /// <param name="searchTerm">The text to search for.</param>
        /// <returns>DataTable containing matching songs.</returns>
        public DataTable GetSongsBySearch(string searchTerm)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).GetSongsBySearch(searchTerm);
        }
    }
}

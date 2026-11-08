using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.PoliMusicV3
{
    /// <summary>
    /// Data Access Layer for Song entity.
    /// Queries TBL_SONG joined with TBL_TRACKLIST, TBL_ALBUM, TBL_PLAYER and TBL_ARTIST
    /// to retrieve complete song information including album cover and artist data.
    /// Follows the same pattern as DAL.User.cs.
    /// </summary>
    public class Song
    {
        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        /// <summary>
        /// Retrieves all songs with their album and artist information.
        /// Uses LEFT JOINs on junction tables so songs without album or artist
        /// assignments are still returned.
        /// </summary>
        /// <returns>DataTable containing song, album and artist columns.</returns>
        public DataTable GetSongs()
        {
            DataTable dtSong = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                string sentence = "SELECT " +
                    "S.[ID_SONG], " +
                    "S.[SONG_NAME], " +
                    "S.[SONG_PATH], " +
                    "S.[PLAYS], " +
                    "A.[ID_ALBUM], " +
                    "A.[TITLE_ALBUM], " +
                    "A.[RELEASE_YEAR], " +
                    "A.[ALBUM_IMAGE_PATH], " +
                    "AR.[ID_ARTIST], " +
                    "AR.[ARTIST_NAME], " +
                    "AR.[ARTIST_LASTNAME], " +
                    "AR.[ARTIST_IMAGE] " +
                    "FROM [TBL_SONG] S " +
                    "LEFT JOIN [TBL_TRACKLIST] TL ON S.[ID_SONG] = TL.[ID_SONG] " +
                    "LEFT JOIN [TBL_ALBUM] A ON TL.[ID_ALBUM] = A.[ID_ALBUM] " +
                    "LEFT JOIN [TBL_PLAYER] PL ON S.[ID_SONG] = PL.[ID_SONG] " +
                    "LEFT JOIN [TBL_ARTIST] AR ON PL.[ID_ARTIST] = AR.[ID_ARTIST] " +
                    "ORDER BY S.[SONG_NAME]";
                using (SqlCommand cmd = new SqlCommand(sentence, con))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtSong);
                        return dtSong;
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves songs whose name contains the search term.
        /// Uses parameterized query to prevent SQL injection.
        /// </summary>
        /// <param name="searchTerm">The text to search for in SONG_NAME.</param>
        /// <returns>DataTable containing matching songs with album and artist data.</returns>
        public DataTable GetSongsBySearch(string searchTerm)
        {
            DataTable dtSong = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                string sentence = "SELECT " +
                    "S.[ID_SONG], " +
                    "S.[SONG_NAME], " +
                    "S.[SONG_PATH], " +
                    "S.[PLAYS], " +
                    "A.[ID_ALBUM], " +
                    "A.[TITLE_ALBUM], " +
                    "A.[RELEASE_YEAR], " +
                    "A.[ALBUM_IMAGE_PATH], " +
                    "AR.[ID_ARTIST], " +
                    "AR.[ARTIST_NAME], " +
                    "AR.[ARTIST_LASTNAME], " +
                    "AR.[ARTIST_IMAGE] " +
                    "FROM [TBL_SONG] S " +
                    "LEFT JOIN [TBL_TRACKLIST] TL ON S.[ID_SONG] = TL.[ID_SONG] " +
                    "LEFT JOIN [TBL_ALBUM] A ON TL.[ID_ALBUM] = A.[ID_ALBUM] " +
                    "LEFT JOIN [TBL_PLAYER] PL ON S.[ID_SONG] = PL.[ID_SONG] " +
                    "LEFT JOIN [TBL_ARTIST] AR ON PL.[ID_ARTIST] = AR.[ID_ARTIST] " +
                    "WHERE S.[SONG_NAME] LIKE @SONG_NAME " +
                    "ORDER BY S.[SONG_NAME]";
                using (SqlCommand cmd = new SqlCommand(sentence, con))
                {
                    cmd.Parameters.AddWithValue("@SONG_NAME", "%" + searchTerm + "%");
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtSong);
                        return dtSong;
                    }
                }
            }
        }
    }
}

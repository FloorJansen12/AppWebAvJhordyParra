using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.PoliMusicV3
{
    /// <summary>
    /// Entity class that represents a Song and its related Album and Artist information.
    /// Maps to TBL_SONG, TBL_ALBUM, TBL_ARTIST and junction tables TBL_TRACKLIST, TBL_PLAYER.
    /// </summary>
    public class Song
    {
        public Song()
        {
        }

        public Song(int idSong, string songName, string songPath, int plays)
        {
            IDSong = idSong;
            SongName = songName;
            SongPath = songPath;
            Plays = plays;
        }

        /// <summary>
        /// Primary key from TBL_SONG.ID_SONG
        /// </summary>
        public int IDSong { get; set; }

        /// <summary>
        /// Song name from TBL_SONG.SONG_NAME
        /// </summary>
        public string SongName { get; set; }

        /// <summary>
        /// Relative path to the MP3 file from TBL_SONG.SONG_PATH
        /// </summary>
        public string SongPath { get; set; }

        /// <summary>
        /// Play count from TBL_SONG.PLAYS
        /// </summary>
        public int Plays { get; set; }

        /// <summary>
        /// Album ID from TBL_ALBUM.ID_ALBUM (via TBL_TRACKLIST)
        /// </summary>
        public int IDAlbum { get; set; }

        /// <summary>
        /// Album title from TBL_ALBUM.TITLE_ALBUM
        /// </summary>
        public string TitleAlbum { get; set; }

        /// <summary>
        /// Album release year from TBL_ALBUM.RELEASE_YEAR
        /// </summary>
        public int ReleaseYear { get; set; }

        /// <summary>
        /// Album cover image path from TBL_ALBUM.ALBUM_IMAGE_PATH
        /// </summary>
        public string AlbumImagePath { get; set; }

        /// <summary>
        /// Artist ID from TBL_ARTIST.ID_ARTIST (via TBL_PLAYER)
        /// </summary>
        public int IDArtist { get; set; }

        /// <summary>
        /// Artist first name from TBL_ARTIST.ARTIST_NAME
        /// </summary>
        public string ArtistName { get; set; }

        /// <summary>
        /// Artist last name from TBL_ARTIST.ARTIST_LASTNAME
        /// </summary>
        public string ArtistLastName { get; set; }

        /// <summary>
        /// Artist image path from TBL_ARTIST.ARTIST_IMAGE
        /// </summary>
        public string ArtistImage { get; set; }
    }
}

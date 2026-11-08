using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV3
{
    /// <summary>
    /// Code-behind for Song.aspx page.
    /// Uses BLL.PoliMusicV3.Song to retrieve songs from the database,
    /// respecting the N-Tier architecture (Web -> BLL -> DAL).
    /// </summary>
    public partial class Song : System.Web.UI.Page
    {
        string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verify user session
            EntityLayer.PoliMusicV3.User currentUser = Session[EntityLayer.PoliMusicV3.Util.Constants.USER] as EntityLayer.PoliMusicV3.User;
            if (currentUser == null)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            if (!Page.IsPostBack)
            {
                spanUserName.InnerText = currentUser.UserName;
                LoadSongs();
            }
        }

        /// <summary>
        /// Loads all songs from the database via BLL and binds them to the GridView
        /// and the song cards section.
        /// </summary>
        private void LoadSongs()
        {
            try
            {
                BLL.PoliMusicV3.Song songBLL = new BLL.PoliMusicV3.Song(strConnString);
                DataTable dtSongs = songBLL.GetSongs();

                if (dtSongs != null && dtSongs.Rows.Count > 0)
                {
                    pnlNoSongs.Visible = false;
                    pnlError.Visible = false;
                    pnlGrid.Visible = true;
                    cardsSection.Visible = true;

                    gvSongs.DataSource = dtSongs;
                    gvSongs.DataBind();

                    BuildSongCards(dtSongs);
                }
                else
                {
                    pnlNoSongs.Visible = true;
                    pnlError.Visible = false;
                    pnlGrid.Visible = false;
                    cardsSection.Visible = false;
                }
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlNoSongs.Visible = false;
                pnlGrid.Visible = false;
                cardsSection.Visible = false;
                lblErrorMessage.Text = "Error al cargar las canciones: " + ex.Message;
            }
        }

        /// <summary>
        /// Loads songs filtered by a search term.
        /// </summary>
        private void LoadSongsBySearch(string searchTerm)
        {
            try
            {
                BLL.PoliMusicV3.Song songBLL = new BLL.PoliMusicV3.Song(strConnString);
                DataTable dtSongs = songBLL.GetSongsBySearch(searchTerm);

                if (dtSongs != null && dtSongs.Rows.Count > 0)
                {
                    pnlNoSongs.Visible = false;
                    pnlError.Visible = false;
                    pnlGrid.Visible = true;
                    cardsSection.Visible = true;

                    gvSongs.DataSource = dtSongs;
                    gvSongs.DataBind();

                    BuildSongCards(dtSongs);
                }
                else
                {
                    pnlNoSongs.Visible = true;
                    pnlError.Visible = false;
                    pnlGrid.Visible = false;
                    cardsSection.Visible = false;
                }
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlNoSongs.Visible = false;
                pnlGrid.Visible = false;
                cardsSection.Visible = false;
                lblErrorMessage.Text = "Error al buscar canciones: " + ex.Message;
            }
        }

        /// <summary>
        /// Builds the visual song cards from the DataTable data.
        /// Each card shows album cover, song name, artist and a play button.
        /// </summary>
        private void BuildSongCards(DataTable dtSongs)
        {
            System.Text.StringBuilder html = new System.Text.StringBuilder();

            int maxCards = Math.Min(dtSongs.Rows.Count, 6);

            for (int i = 0; i < maxCards; i++)
            {
                DataRow row = dtSongs.Rows[i];

                string songName = row["SONG_NAME"] != DBNull.Value ? row["SONG_NAME"].ToString() : "Unknown";
                string songPath = row["SONG_PATH"] != DBNull.Value ? row["SONG_PATH"].ToString() : "";
                string albumImage = row["ALBUM_IMAGE_PATH"] != DBNull.Value ? row["ALBUM_IMAGE_PATH"].ToString() : "";
                string artistName = GetArtistFullName(row["ARTIST_NAME"], row["ARTIST_LASTNAME"]);
                string titleAlbum = row["TITLE_ALBUM"] != DBNull.Value ? row["TITLE_ALBUM"].ToString() : "";
                string songId = row["ID_SONG"] != DBNull.Value ? row["ID_SONG"].ToString() : "0";

                string coverUrl = GetAlbumImageUrl(row["ALBUM_IMAGE_PATH"]);
                string audioUrl = GetAudioUrl(row["SONG_PATH"]);

                html.Append("<div class=\"pm-card\">");
                html.Append("  <div class=\"pm-card-cover-wrapper\">");
                html.Append("    <img src=\"" + coverUrl + "\" alt=\"" + HttpUtility.HtmlEncode(songName) + "\" class=\"pm-card-cover\" onerror=\"this.src='" + ResolveUrl("~/SongFiles/default-album.png") + "'\" />");
                html.Append("    <button type=\"button\" class=\"pm-card-play\" ");
                html.Append("      data-song-id='" + songId + "' ");
                html.Append("      data-song-name='" + HttpUtility.HtmlEncode(songName) + "' ");
                html.Append("      data-song-path='" + audioUrl + "' ");
                html.Append("      data-song-artist='" + HttpUtility.HtmlEncode(artistName) + "' ");
                html.Append("      data-song-cover='" + coverUrl + "' title=\"Reproducir\">");
                html.Append("      <svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path d=\"M8 5v14l11-7z\"/></svg>");
                html.Append("    </button>");
                html.Append("  </div>");
                html.Append("  <div class=\"pm-card-info\">");
                html.Append("    <div class=\"pm-card-title\">" + HttpUtility.HtmlEncode(songName) + "</div>");
                html.Append("    <div class=\"pm-card-artist\">" + HttpUtility.HtmlEncode(artistName) + "</div>");
                if (!string.IsNullOrEmpty(titleAlbum))
                {
                    html.Append("    <div class=\"pm-card-album\">" + HttpUtility.HtmlEncode(titleAlbum) + "</div>");
                }
                html.Append("  </div>");
                html.Append("</div>");
            }

            cardsContainer.InnerHtml = html.ToString();
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                lnkClearSearch.Visible = true;
                LoadSongsBySearch(searchTerm);
            }
            else
            {
                lnkClearSearch.Visible = false;
                LoadSongs();
            }
        }

        protected void LnkClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            lnkClearSearch.Visible = false;
            LoadSongs();
        }

        protected void GvSongs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSongs.PageIndex = e.NewPageIndex;

            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                LoadSongsBySearch(searchTerm);
            }
            else
            {
                LoadSongs();
            }
        }

        protected void GvSongs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Apply alternating class manually for consistent styling
                if ((e.Row.RowState & DataControlRowState.Alternate) == DataControlRowState.Alternate)
                {
                    e.Row.CssClass = "pm-grid-row-alt";
                }
                else
                {
                    e.Row.CssClass = "pm-grid-row";
                }
            }
        }

        #region Helper Methods for Data Binding

        /// <summary>
        /// Converts the stored SONG_PATH into a resolvable URL for the HTML5 audio element.
        /// The path may be stored as a relative server path like "../songFiles/song.mp3"
        /// or "~/SongFiles/song.mp3" or just "songFiles/song.mp3".
        /// </summary>
        public string GetAudioUrl(object songPathObj)
        {
            if (songPathObj == null || songPathObj == DBNull.Value)
                return string.Empty;

            string path = songPathObj.ToString();
            if (string.IsNullOrEmpty(path))
                return string.Empty;

            // Normalize path to use ~/SongFiles/ convention
            // Remove leading ../ or ./
            path = path.Replace("\\", "/");

            // If path starts with ../songFiles/ or ../SongFiles/, convert to ~/SongFiles/
            if (path.StartsWith("../", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/" + path.Substring(3);
            }
            else if (path.StartsWith("./", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/" + path.Substring(2);
            }
            else if (!path.StartsWith("~/", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("/", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/SongFiles/" + path;
            }

            return ResolveUrl(path);
        }

        /// <summary>
        /// Converts the stored ALBUM_IMAGE_PATH into a resolvable URL for the img element.
        /// Falls back to a default placeholder when the path is empty.
        /// </summary>
        public string GetAlbumImageUrl(object albumImagePathObj)
        {
            if (albumImagePathObj == null || albumImagePathObj == DBNull.Value)
                return ResolveUrl("~/SongFiles/default-album.png");

            string path = albumImagePathObj.ToString();
            if (string.IsNullOrEmpty(path))
                return ResolveUrl("~/SongFiles/default-album.png");

            path = path.Replace("\\", "/");

            if (path.StartsWith("../", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/" + path.Substring(3);
            }
            else if (path.StartsWith("./", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/" + path.Substring(2);
            }
            else if (!path.StartsWith("~/", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("/", StringComparison.OrdinalIgnoreCase))
            {
                path = "~/albumImages/" + path;
            }

            return ResolveUrl(path);
        }

        /// <summary>
        /// Combines the artist's first name and last name into a full name string.
        /// </summary>
        public string GetArtistFullName(object artistNameObj, object artistLastNameObj)
        {
            string firstName = (artistNameObj == null || artistNameObj == DBNull.Value) ? string.Empty : artistNameObj.ToString();
            string lastName = (artistLastNameObj == null || artistLastNameObj == DBNull.Value) ? string.Empty : artistLastNameObj.ToString();

            string fullName = (firstName + " " + lastName).Trim();
            return string.IsNullOrEmpty(fullName) ? "Artista desconocido" : fullName;
        }

        #endregion
    }
}

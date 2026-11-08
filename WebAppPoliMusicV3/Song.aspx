<%@ Page Title="Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- PolyMusic Song Page - Spotify-inspired dark UI -->
    <link href="<%: ResolveUrl("~/Content/SongPage.css") %>" rel="stylesheet" type="text/css" />

    <!-- Main layout: sidebar + content area -->
    <div class="polimusic-layout">

        <!-- ============ SIDEBAR ============ -->
        <aside class="pm-sidebar" id="pmSidebar">
            <div class="pm-sidebar-header">
                <span class="pm-logo-icon">&#9835;</span>
                <span class="pm-logo-text">PoliMusic</span>
            </div>
            <nav class="pm-sidebar-nav">
                <a href="<%: ResolveUrl("~/") %>" class="pm-nav-item">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 12l9-9 9 9M5 10v10h4v-6h6v6h4V10"/></svg>
                    <span>Inicio</span>
                </a>
                <a href="<%: ResolveUrl("~/Song") %>" class="pm-nav-item pm-nav-active">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M9 18V5l12-2v13"/><circle cx="6" cy="18" r="3"/><circle cx="18" cy="16" r="3"/></svg>
                    <span>Canciones</span>
                </a>
                <a href="<%: ResolveUrl("~/") %>" class="pm-nav-item">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 19V5a2 2 0 012-2h14v18l-8-4-8 4z"/></svg>
                    <span>Biblioteca</span>
                </a>
            </nav>
            <div class="pm-sidebar-divider"></div>
            <div class="pm-sidebar-section-title">Playlists</div>
            <div class="pm-sidebar-playlists">
                <div class="pm-playlist-item-empty">No hay playlists creadas</div>
            </div>
        </aside>

        <!-- ============ MAIN CONTENT ============ -->
        <div class="pm-main" id="pmMain">

            <!-- Header -->
            <header class="pm-header">
                <div class="pm-header-left">
                    <button type="button" class="pm-sidebar-toggle" id="btnToggleSidebar" title="Menu">
                        <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><line x1="3" y1="6" x2="21" y2="6"/><line x1="3" y1="12" x2="21" y2="12"/><line x1="3" y1="18" x2="21" y2="18"/></svg>
                    </button>
                    <div class="pm-welcome">
                        <h1 class="pm-welcome-title">Explorar canciones</h1>
                        <p class="pm-welcome-subtitle">Bienvenido, <span class="pm-username" id="spanUserName" runat="server"></span></p>
                    </div>
                </div>
                <div class="pm-header-right">
                    <div class="pm-search-box">
                        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="pm-search-input" placeholder="Buscar canciones..." autocomplete="off"></asp:TextBox>
                        <asp:Button ID="btnSearch" runat="server" Text="Buscar" CssClass="pm-btn-search" OnClick="BtnSearch_Click" />
                        <asp:LinkButton ID="lnkClearSearch" runat="server" CssClass="pm-btn-clear" OnClick="LnkClearSearch_Click" Visible="false">Limpiar</asp:LinkButton>
                    </div>
                </div>
            </header>

            <!-- Song cards section -->
            <section class="pm-cards-section" id="cardsSection" runat="server">
                <div class="pm-section-header">
                    <h2 class="pm-section-title">Canciones destacadas</h2>
                </div>
                <div class="pm-cards-grid" id="cardsContainer" runat="server">
                </div>
            </section>

            <!-- GridView table section -->
            <section class="pm-table-section">
                <div class="pm-section-header">
                    <h2 class="pm-section-title">Listado de canciones</h2>
                </div>

                <asp:Panel ID="pnlNoSongs" runat="server" CssClass="pm-empty-state" Visible="false">
                    <div class="pm-empty-icon">
                        <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5"><path d="M9 18V5l12-2v13"/><circle cx="6" cy="18" r="3"/><circle cx="18" cy="16" r="3"/></svg>
                    </div>
                    <p class="pm-empty-text">No se encontraron canciones en la base de datos.</p>
                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server" CssClass="pm-error-state" Visible="false">
                    <p class="pm-error-text">
                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                    </p>
                </asp:Panel>

                <asp:Panel ID="pnlGrid" runat="server" CssClass="pm-grid-wrapper">
                    <asp:GridView ID="gvSongs"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="pm-gridview"
                        GridLines="None"
                        AllowPaging="true"
                        PageSize="10"
                        OnPageIndexChanging="GvSongs_PageIndexChanging"
                        OnRowDataBound="GvSongs_RowDataBound"
                        EmptyDataText="No hay canciones disponibles.">
                        <PagerStyle CssClass="pm-pager" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" FirstPageText="Primera" LastPageText="&Uacute;ltima" NextPageText="&rsaquo;" PreviousPageText="&lsaquo;" />
                        <HeaderStyle CssClass="pm-grid-header" />
                        <RowStyle CssClass="pm-grid-row" />
                        <AlternatingRowStyle CssClass="pm-grid-row-alt" />
                        <Columns>
                            <asp:TemplateField HeaderText="#" ItemStyle-CssClass="pm-col-number">
                                <ItemTemplate>
                                    <span class="pm-row-number"><%# Container.DataItemIndex + 1 %></span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Portada" ItemStyle-CssClass="pm-col-cover">
                                <ItemTemplate>
                                    <div class="pm-cover-wrapper">
                                        <img src='<%# GetAlbumImageUrl(Eval("ALBUM_IMAGE_PATH")) %>'
                                            alt='<%# Eval("SONG_NAME") %>'
                                            class="pm-cover-img"
                                            onerror="this.src='<%: ResolveUrl("~/SongFiles/default-album.png") %>'" />
                                        <div class="pm-cover-overlay">
                                            <svg width="28" height="28" viewBox="0 0 24 24" fill="currentColor"><path d="M8 5v14l11-7z"/></svg>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="SONG_NAME" HeaderText="Canci&#243;n" ItemStyle-CssClass="pm-col-song" />

                            <asp:TemplateField HeaderText="Artista" ItemStyle-CssClass="pm-col-artist">
                                <ItemTemplate>
                                    <span class="pm-artist-name"><%# GetArtistFullName(Eval("ARTIST_NAME"), Eval("ARTIST_LASTNAME")) %></span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="TITLE_ALBUM" HeaderText="&#193;lbum" ItemStyle-CssClass="pm-col-album" />

                            <asp:TemplateField HeaderText="Reproducciones" ItemStyle-CssClass="pm-col-plays">
                                <ItemTemplate>
                                    <span class="pm-plays-count"><%# Eval("PLAYS") == DBNull.Value ? "0" : Eval("PLAYS") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="pm-col-actions">
                                <ItemTemplate>
                                    <button type="button"
                                        class="pm-btn-play"
                                        data-song-id='<%# Eval("ID_SONG") %>'
                                        data-song-name='<%# Eval("SONG_NAME") %>'
                                        data-song-path='<%# GetAudioUrl(Eval("SONG_PATH")) %>'
                                        data-song-artist='<%# GetArtistFullName(Eval("ARTIST_NAME"), Eval("ARTIST_LASTNAME")) %>'
                                        data-song-cover='<%# GetAlbumImageUrl(Eval("ALBUM_IMAGE_PATH")) %>'
                                        title="Reproducir">
                                        <svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor"><path d="M8 5v14l11-7z"/></svg>
                                        <span class="pm-btn-play-label">Reproducir</span>
                                    </button>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </section>

        </div>
    </div>

    <!-- ============ BOTTOM PLAYER ============ -->
    <div class="pm-player" id="bottomPlayer">
        <audio id="audioPlayer" preload="none"></audio>
        <div class="pm-player-info">
            <div class="pm-player-cover">
                <img id="playerCover" src="" alt="Cover" />
                <div class="pm-player-cover-placeholder" id="playerCoverPlaceholder">
                    <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5"><path d="M9 18V5l12-2v13"/><circle cx="6" cy="18" r="3"/><circle cx="18" cy="16" r="3"/></svg>
                </div>
            </div>
            <div class="pm-player-meta">
                <div class="pm-player-title" id="playerTitle">Selecciona una canci&#243;n</div>
                <div class="pm-player-artist" id="playerArtist">PoliMusic</div>
            </div>
        </div>
        <div class="pm-player-controls">
            <div class="pm-player-buttons">
                <button type="button" id="btnPrev" class="pm-player-btn" title="Anterior">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor"><path d="M6 6h2v12H6zm3.5 6l8.5 6V6z"/></svg>
                </button>
                <button type="button" id="btnPlayPause" class="pm-player-btn pm-play-pause-btn" title="Reproducir/Pausar">
                    <svg id="iconPlay" width="24" height="24" viewBox="0 0 24 24" fill="currentColor"><path d="M8 5v14l11-7z"/></svg>
                    <svg id="iconPause" width="24" height="24" viewBox="0 0 24 24" fill="currentColor" style="display:none;"><path d="M6 4h4v16H6zm8 0h4v16h-4z"/></svg>
                </button>
                <button type="button" id="btnNext" class="pm-player-btn" title="Siguiente">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor"><path d="M6 18l8.5-6L6 6v12zM16 6v12h2V6h-2z"/></svg>
                </button>
            </div>
            <div class="pm-player-progress">
                <span class="pm-time" id="currentTime">0:00</span>
                <div class="pm-progress-bar" id="progressBar">
                    <div class="pm-progress-fill" id="progressFill"></div>
                    <div class="pm-progress-handle" id="progressHandle"></div>
                </div>
                <span class="pm-time" id="durationTime">0:00</span>
            </div>
        </div>
        <div class="pm-player-volume">
            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M11 5L6 9H2v6h4l5 4V5z"/><path d="M15.54 8.46a5 5 0 010 7.07"/></svg>
            <div class="pm-volume-bar" id="volumeBar">
                <div class="pm-volume-fill" id="volumeFill"></div>
                <div class="pm-volume-handle" id="volumeHandle"></div>
            </div>
        </div>
    </div>

    <!-- Hidden field for current song list (used by JS for next/prev) -->
    <input type="hidden" id="hdnSongList" runat="server" />

    <script type="text/javascript">
        // PolyMusic Player Logic
        (function () {
            var audio = document.getElementById('audioPlayer');
            var btnPlayPause = document.getElementById('btnPlayPause');
            var btnPrev = document.getElementById('btnPrev');
            var btnNext = document.getElementById('btnNext');
            var iconPlay = document.getElementById('iconPlay');
            var iconPause = document.getElementById('iconPause');
            var playerTitle = document.getElementById('playerTitle');
            var playerArtist = document.getElementById('playerArtist');
            var playerCover = document.getElementById('playerCover');
            var playerCoverPlaceholder = document.getElementById('playerCoverPlaceholder');
            var currentTimeEl = document.getElementById('currentTime');
            var durationTimeEl = document.getElementById('durationTime');
            var progressBar = document.getElementById('progressBar');
            var progressFill = document.getElementById('progressFill');
            var progressHandle = document.getElementById('progressHandle');
            var volumeBar = document.getElementById('volumeBar');
            var volumeFill = document.getElementById('volumeFill');
            var volumeHandle = document.getElementById('volumeHandle');
            var bottomPlayer = document.getElementById('bottomPlayer');
            var btnToggleSidebar = document.getElementById('btnToggleSidebar');
            var pmSidebar = document.getElementById('pmSidebar');
            var pmMain = document.getElementById('pmMain');

            var playButtons = document.querySelectorAll('.pm-btn-play');
            var currentSongIndex = -1;
            var songList = [];

            // Build song list from data attributes on play buttons
            for (var i = 0; i < playButtons.length; i++) {
                var btn = playButtons[i];
                songList.push({
                    id: btn.getAttribute('data-song-id'),
                    name: btn.getAttribute('data-song-name'),
                    path: btn.getAttribute('data-song-path'),
                    artist: btn.getAttribute('data-song-artist'),
                    cover: btn.getAttribute('data-song-cover')
                });
                (function (index) {
                    btn.addEventListener('click', function () { playSong(index); });
                })(i);
            }

            // Volume initialization
            audio.volume = 0.7;
            updateVolumeUI(0.7);

            function playSong(index) {
                if (index < 0 || index >= songList.length) return;
                currentSongIndex = index;
                var song = songList[index];
                audio.src = song.path;
                playerTitle.textContent = song.name;
                playerArtist.textContent = song.artist;

                if (song.cover && song.cover !== '') {
                    playerCover.src = song.cover;
                    playerCover.style.display = 'block';
                    playerCoverPlaceholder.style.display = 'none';
                } else {
                    playerCover.style.display = 'none';
                    playerCoverPlaceholder.style.display = 'flex';
                }

                bottomPlayer.classList.add('pm-player-active');

                // Highlight current row
                var allRows = document.querySelectorAll('.pm-grid-row, .pm-grid-row-alt');
                for (var i = 0; i < allRows.length; i++) {
                    allRows[i].classList.remove('pm-row-playing');
                }

                audio.play().then(function () {
                    iconPlay.style.display = 'none';
                    iconPause.style.display = 'block';
                }).catch(function (err) {
                    console.log('Playback error:', err);
                });
            }

            function togglePlayPause() {
                if (!audio.src) {
                    if (songList.length > 0) { playSong(0); }
                    return;
                }
                if (audio.paused) {
                    audio.play().then(function () {
                        iconPlay.style.display = 'none';
                        iconPause.style.display = 'block';
                    }).catch(function () { });
                } else {
                    audio.pause();
                    iconPlay.style.display = 'block';
                    iconPause.style.display = 'none';
                }
            }

            function playNext() {
                if (currentSongIndex >= 0 && currentSongIndex < songList.length - 1) {
                    playSong(currentSongIndex + 1);
                }
            }

            function playPrev() {
                if (currentSongIndex > 0) {
                    playSong(currentSongIndex - 1);
                }
            }

            function formatTime(seconds) {
                if (isNaN(seconds)) return '0:00';
                var m = Math.floor(seconds / 60);
                var s = Math.floor(seconds % 60);
                return m + ':' + (s < 10 ? '0' + s : s);
            }

            function updateVolumeUI(vol) {
                var pct = Math.max(0, Math.min(1, vol)) * 100;
                volumeFill.style.width = pct + '%';
                volumeHandle.style.left = pct + '%';
            }

            // Event listeners
            btnPlayPause.addEventListener('click', togglePlayPause);
            btnNext.addEventListener('click', playNext);
            btnPrev.addEventListener('click', playPrev);

            audio.addEventListener('loadedmetadata', function () {
                durationTimeEl.textContent = formatTime(audio.duration);
            });

            audio.addEventListener('timeupdate', function () {
                currentTimeEl.textContent = formatTime(audio.currentTime);
                if (audio.duration > 0) {
                    var pct = (audio.currentTime / audio.duration) * 100;
                    progressFill.style.width = pct + '%';
                    progressHandle.style.left = pct + '%';
                }
            });

            audio.addEventListener('ended', function () {
                playNext();
            });

            // Progress bar seek
            var isSeeking = false;
            progressBar.addEventListener('mousedown', function (e) {
                isSeeking = true;
                seekTo(e);
            });
            document.addEventListener('mousemove', function (e) {
                if (isSeeking) { seekTo(e); }
            });
            document.addEventListener('mouseup', function () { isSeeking = false; });

            function seekTo(e) {
                if (!audio.duration) return;
                var rect = progressBar.getBoundingClientRect();
                var pct = Math.max(0, Math.min(1, (e.clientX - rect.left) / rect.width));
                audio.currentTime = pct * audio.duration;
                progressFill.style.width = (pct * 100) + '%';
                progressHandle.style.left = (pct * 100) + '%';
            }

            // Volume bar control
            var isVolumeDragging = false;
            volumeBar.addEventListener('mousedown', function (e) {
                isVolumeDragging = true;
                setVolume(e);
            });
            document.addEventListener('mousemove', function (e) {
                if (isVolumeDragging) { setVolume(e); }
            });
            document.addEventListener('mouseup', function () { isVolumeDragging = false; });

            function setVolume(e) {
                var rect = volumeBar.getBoundingClientRect();
                var pct = Math.max(0, Math.min(1, (e.clientX - rect.left) / rect.width));
                audio.volume = pct;
                updateVolumeUI(pct);
            }

            // Sidebar toggle for mobile
            if (btnToggleSidebar) {
                btnToggleSidebar.addEventListener('click', function () {
                    pmSidebar.classList.toggle('pm-sidebar-open');
                });
            }

            // Close sidebar when clicking on main content (mobile)
            if (pmMain) {
                pmMain.addEventListener('click', function () {
                    if (pmSidebar.classList.contains('pm-sidebar-open')) {
                        pmSidebar.classList.remove('pm-sidebar-open');
                    }
                });
            }
        })();
    </script>

</asp:Content>

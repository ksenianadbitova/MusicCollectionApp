using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MusicCollectionApp
{
    public partial class Form1 : Form
    {
        private DatabaseHelper dbHelper;
        private DataTable currentData;

        public Form1()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            ConfigureDataGridView();
            LoadAlbums();
        }

        private void ConfigureDataGridView()
        {
            // Настройка внешнего вида DataGridView
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
        }

        private void LoadAlbums()
        {
            try
            {
                DataTable albums = dbHelper.GetAlbums();
                cboAlbumSearch.DisplayMember = "Album";
                cboAlbumSearch.ValueMember = "Album";
                cboAlbumSearch.DataSource = albums;
                cboAlbumSearch.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки альбомов: " + ex.Message);
            }
        }

        private void UpdateTotalDurationLabel()
        {
            TimeSpan total = dbHelper.GetTotalDuration();
            lblTotalDuration.Text = $"Коллекция: {total.Hours}ч {total.Minutes}м";
        }

        private void FormatDataGridViewForDuration()
        {
            if (dataGridView1.Columns.Contains("Duration"))
            {
                // Форматирование столбца Duration
                dataGridView1.Columns["Duration"].DefaultCellStyle.Format = "hh\\:mm\\:ss";
                dataGridView1.Columns["Duration"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Скрыть Id если есть
            if (dataGridView1.Columns.Contains("Id"))
            {
                dataGridView1.Columns["Id"].Visible = false;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                currentData = dbHelper.GetTracks();
                dataGridView1.DataSource = currentData;
                FormatDataGridViewForDuration();
                UpdateTotalDurationLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void btnTop10_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable top10 = dbHelper.GetTop10();

                // Добавление эмодзи к названиям треков
                string[] emojis = { "🥇", "🥈", "🥉", "4️⃣", "5️⃣", "6️⃣", "7️⃣", "8️⃣", "9️⃣", "🔟" };

                for (int i = 0; i < top10.Rows.Count; i++)
                {
                    string trackName = top10.Rows[i]["TrackName"].ToString();
                    string emoji = i < emojis.Length ? emojis[i] : "🎵";
                    top10.Rows[i]["TrackName"] = $"{emoji} {trackName} ({top10.Rows[i]["PlayCount"]}x)";
                }

                dataGridView1.DataSource = top10;
                FormatDataGridViewForDuration();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки топ-10: " + ex.Message);
            }
        }

        private void btnAlbumPlaylist_Click(object sender, EventArgs e)
        {
            if (cboAlbumSearch.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите альбом из списка");
                return;
            }

            try
            {
                string selectedAlbum = cboAlbumSearch.SelectedValue.ToString();
                DataTable playlist = dbHelper.GetAlbumPlaylist(selectedAlbum);

                dataGridView1.DataSource = playlist;
                FormatDataGridViewForDuration();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки плейлиста: " + ex.Message);
            }
        }

        private void btnTotalTime_Click(object sender, EventArgs e)
        {
            UpdateTotalDurationLabel();
            MessageBox.Show($"Общее время коллекции:\n{lblTotalDuration.Text}",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
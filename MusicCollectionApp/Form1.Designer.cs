namespace MusicCollectionApp
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cboAlbumSearch = new System.Windows.Forms.ComboBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnTop10 = new System.Windows.Forms.Button();
            this.btnAlbumPlaylist = new System.Windows.Forms.Button();
            this.btnTotalTime = new System.Windows.Forms.Button();
            this.lblTotalDuration = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(25, 24);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(751, 236);
            this.dataGridView1.TabIndex = 0;
            // 
            // cboAlbumSearch
            // 
            this.cboAlbumSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlbumSearch.FormattingEnabled = true;
            this.cboAlbumSearch.Location = new System.Drawing.Point(25, 284);
            this.cboAlbumSearch.Name = "cboAlbumSearch";
            this.cboAlbumSearch.Size = new System.Drawing.Size(172, 24);
            this.cboAlbumSearch.TabIndex = 1;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(618, 284);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(102, 23);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnTop10
            // 
            this.btnTop10.Location = new System.Drawing.Point(618, 328);
            this.btnTop10.Name = "btnTop10";
            this.btnTop10.Size = new System.Drawing.Size(102, 23);
            this.btnTop10.TabIndex = 3;
            this.btnTop10.Text = "Топ-10";
            this.btnTop10.UseVisualStyleBackColor = true;
            // 
            // btnAlbumPlaylist
            // 
            this.btnAlbumPlaylist.Location = new System.Drawing.Point(618, 370);
            this.btnAlbumPlaylist.Name = "btnAlbumPlaylist";
            this.btnAlbumPlaylist.Size = new System.Drawing.Size(102, 23);
            this.btnAlbumPlaylist.TabIndex = 4;
            this.btnAlbumPlaylist.Text = "Плейлист альбома";
            this.btnAlbumPlaylist.UseVisualStyleBackColor = true;
            // 
            // btnTotalTime
            // 
            this.btnTotalTime.Location = new System.Drawing.Point(618, 415);
            this.btnTotalTime.Name = "btnTotalTime";
            this.btnTotalTime.Size = new System.Drawing.Size(102, 23);
            this.btnTotalTime.TabIndex = 5;
            this.btnTotalTime.Text = "Общее время";
            this.btnTotalTime.UseVisualStyleBackColor = true;
            // 
            // lblTotalDuration
            // 
            this.lblTotalDuration.AutoSize = true;
            this.lblTotalDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalDuration.Location = new System.Drawing.Point(21, 418);
            this.lblTotalDuration.Name = "lblTotalDuration";
            this.lblTotalDuration.Size = new System.Drawing.Size(170, 20);
            this.lblTotalDuration.TabIndex = 6;
            this.lblTotalDuration.Text = "Коллекция: 0ч 0м";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTotalDuration);
            this.Controls.Add(this.btnTotalTime);
            this.Controls.Add(this.btnAlbumPlaylist);
            this.Controls.Add(this.btnTop10);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.cboAlbumSearch);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cboAlbumSearch;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnTop10;
        private System.Windows.Forms.Button btnAlbumPlaylist;
        private System.Windows.Forms.Button btnTotalTime;
        private System.Windows.Forms.Label lblTotalDuration;
    }
}


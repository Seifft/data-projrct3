namespace data_projrct
{
    partial class form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tapword = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnredo = new System.Windows.Forms.Button();
            this.btnundo = new System.Windows.Forms.Button();
            this.txtdefinition = new System.Windows.Forms.TextBox();
            this.btndeleteword = new System.Windows.Forms.Button();
            this.btnsearchword = new System.Windows.Forms.Button();
            this.btnaddword = new System.Windows.Forms.Button();
            this.btneditword = new System.Windows.Forms.Button();
            this.txtwordadd = new System.Windows.Forms.TextBox();
            this.dgvword = new System.Windows.Forms.DataGridView();
            this.colword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefinition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colfavorite = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colreview = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnremovefav = new System.Windows.Forms.Button();
            this.listBoxFavorites = new System.Windows.Forms.ListBox();
            this.btnclearfev = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvReview = new System.Windows.Forms.DataGridView();
            this.colwordrev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coldefrev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnMarkAsReviewed = new System.Windows.Forms.Button();
            this.btnstart = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnClearReviewQueue = new System.Windows.Forms.Button();
            this.listBoxReviewQueue = new System.Windows.Forms.ListBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.listBoxActionHistory = new System.Windows.Forms.ListBox();
            this.listBoxSearchHistory = new System.Windows.Forms.ListBox();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.btnClearSearchHistory = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txttotalwords = new System.Windows.Forms.TextBox();
            this.tapword.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvword)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReview)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tapword
            // 
            this.tapword.Controls.Add(this.tabPage1);
            this.tapword.Controls.Add(this.tabPage2);
            this.tapword.Controls.Add(this.tabPage3);
            this.tapword.Controls.Add(this.tabPage4);
            this.tapword.Location = new System.Drawing.Point(0, 0);
            this.tapword.Name = "tapword";
            this.tapword.SelectedIndex = 0;
            this.tapword.Size = new System.Drawing.Size(1259, 463);
            this.tapword.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txttotalwords);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.btnredo);
            this.tabPage1.Controls.Add(this.btnundo);
            this.tabPage1.Controls.Add(this.txtdefinition);
            this.tabPage1.Controls.Add(this.btndeleteword);
            this.tabPage1.Controls.Add(this.btnsearchword);
            this.tabPage1.Controls.Add(this.btnaddword);
            this.tabPage1.Controls.Add(this.btneditword);
            this.tabPage1.Controls.Add(this.txtwordadd);
            this.tabPage1.Controls.Add(this.dgvword);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1251, 434);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnredo
            // 
            this.btnredo.Location = new System.Drawing.Point(704, 265);
            this.btnredo.Name = "btnredo";
            this.btnredo.Size = new System.Drawing.Size(75, 28);
            this.btnredo.TabIndex = 10;
            this.btnredo.Text = "redo";
            this.btnredo.UseVisualStyleBackColor = true;
            this.btnredo.Click += new System.EventHandler(this.btnredo_Click);
            // 
            // btnundo
            // 
            this.btnundo.Location = new System.Drawing.Point(580, 268);
            this.btnundo.Name = "btnundo";
            this.btnundo.Size = new System.Drawing.Size(75, 23);
            this.btnundo.TabIndex = 9;
            this.btnundo.Text = "undo";
            this.btnundo.UseVisualStyleBackColor = true;
            this.btnundo.Click += new System.EventHandler(this.btnundo_Click);
            // 
            // txtdefinition
            // 
            this.txtdefinition.Location = new System.Drawing.Point(471, 193);
            this.txtdefinition.Name = "txtdefinition";
            this.txtdefinition.Size = new System.Drawing.Size(308, 22);
            this.txtdefinition.TabIndex = 8;
            // 
            // btndeleteword
            // 
            this.btndeleteword.Location = new System.Drawing.Point(296, 257);
            this.btndeleteword.Name = "btndeleteword";
            this.btndeleteword.Size = new System.Drawing.Size(75, 23);
            this.btndeleteword.TabIndex = 6;
            this.btndeleteword.Text = "Delete";
            this.btndeleteword.UseVisualStyleBackColor = true;
            this.btndeleteword.Click += new System.EventHandler(this.btndeleteword_Click);
            // 
            // btnsearchword
            // 
            this.btnsearchword.Location = new System.Drawing.Point(394, 257);
            this.btnsearchword.Name = "btnsearchword";
            this.btnsearchword.Size = new System.Drawing.Size(75, 23);
            this.btnsearchword.TabIndex = 4;
            this.btnsearchword.Text = "search";
            this.btnsearchword.UseVisualStyleBackColor = true;
            this.btnsearchword.Click += new System.EventHandler(this.btnsearchword_Click);
            // 
            // btnaddword
            // 
            this.btnaddword.Location = new System.Drawing.Point(31, 257);
            this.btnaddword.Name = "btnaddword";
            this.btnaddword.Size = new System.Drawing.Size(75, 36);
            this.btnaddword.TabIndex = 3;
            this.btnaddword.Text = "Add";
            this.btnaddword.UseVisualStyleBackColor = true;
            this.btnaddword.Click += new System.EventHandler(this.btnaddword_Click);
            // 
            // btneditword
            // 
            this.btneditword.Location = new System.Drawing.Point(176, 257);
            this.btneditword.Name = "btneditword";
            this.btneditword.Size = new System.Drawing.Size(75, 23);
            this.btneditword.TabIndex = 2;
            this.btneditword.Text = "Edit";
            this.btneditword.UseVisualStyleBackColor = true;
            this.btneditword.Click += new System.EventHandler(this.btneditword_Click);
            // 
            // txtwordadd
            // 
            this.txtwordadd.Location = new System.Drawing.Point(21, 195);
            this.txtwordadd.Name = "txtwordadd";
            this.txtwordadd.Size = new System.Drawing.Size(308, 22);
            this.txtwordadd.TabIndex = 1;
            // 
            // dgvword
            // 
            this.dgvword.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvword.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colword,
            this.colDefinition,
            this.colfavorite,
            this.colreview});
            this.dgvword.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvword.Location = new System.Drawing.Point(3, 3);
            this.dgvword.MultiSelect = false;
            this.dgvword.Name = "dgvword";
            this.dgvword.RowHeadersWidth = 51;
            this.dgvword.RowTemplate.Height = 24;
            this.dgvword.Size = new System.Drawing.Size(1245, 168);
            this.dgvword.TabIndex = 0;
            this.dgvword.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvword_CellClick);
            this.dgvword.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvword_CellValueChanged);
            this.dgvword.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvword_CurrentCellDirtyStateChanged);
            // 
            // colword
            // 
            this.colword.DataPropertyName = "Text";
            this.colword.HeaderText = "word";
            this.colword.MinimumWidth = 6;
            this.colword.Name = "colword";
            this.colword.ReadOnly = true;
            this.colword.Width = 125;
            // 
            // colDefinition
            // 
            this.colDefinition.DataPropertyName = "Definition";
            this.colDefinition.HeaderText = "Definition";
            this.colDefinition.MinimumWidth = 6;
            this.colDefinition.Name = "colDefinition";
            this.colDefinition.ReadOnly = true;
            this.colDefinition.Width = 200;
            // 
            // colfavorite
            // 
            this.colfavorite.HeaderText = "Favorite";
            this.colfavorite.MinimumWidth = 6;
            this.colfavorite.Name = "colfavorite";
            this.colfavorite.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colfavorite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colfavorite.Width = 70;
            // 
            // colreview
            // 
            this.colreview.HeaderText = "Review";
            this.colreview.MinimumWidth = 6;
            this.colreview.Name = "colreview";
            this.colreview.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colreview.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colreview.Width = 125;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnremovefav);
            this.tabPage2.Controls.Add(this.listBoxFavorites);
            this.tabPage2.Controls.Add(this.btnclearfev);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1251, 434);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnremovefav
            // 
            this.btnremovefav.Location = new System.Drawing.Point(582, 266);
            this.btnremovefav.Name = "btnremovefav";
            this.btnremovefav.Size = new System.Drawing.Size(86, 23);
            this.btnremovefav.TabIndex = 8;
            this.btnremovefav.Text = "remove";
            this.btnremovefav.UseVisualStyleBackColor = true;
            this.btnremovefav.Click += new System.EventHandler(this.btnremovefav_Click);
            // 
            // listBoxFavorites
            // 
            this.listBoxFavorites.FormattingEnabled = true;
            this.listBoxFavorites.ItemHeight = 16;
            this.listBoxFavorites.Location = new System.Drawing.Point(385, 23);
            this.listBoxFavorites.Name = "listBoxFavorites";
            this.listBoxFavorites.Size = new System.Drawing.Size(326, 196);
            this.listBoxFavorites.TabIndex = 0;
            // 
            // btnclearfev
            // 
            this.btnclearfev.Location = new System.Drawing.Point(385, 266);
            this.btnclearfev.Name = "btnclearfev";
            this.btnclearfev.Size = new System.Drawing.Size(75, 23);
            this.btnclearfev.TabIndex = 7;
            this.btnclearfev.Text = "clear";
            this.btnclearfev.UseVisualStyleBackColor = true;
            this.btnclearfev.Click += new System.EventHandler(this.btnclearfev_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvReview);
            this.tabPage3.Controls.Add(this.btnMarkAsReviewed);
            this.tabPage3.Controls.Add(this.btnstart);
            this.tabPage3.Controls.Add(this.btnNext);
            this.tabPage3.Controls.Add(this.btnClearReviewQueue);
            this.tabPage3.Controls.Add(this.listBoxReviewQueue);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1251, 434);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvReview
            // 
            this.dgvReview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colwordrev,
            this.coldefrev});
            this.dgvReview.Location = new System.Drawing.Point(694, 20);
            this.dgvReview.Name = "dgvReview";
            this.dgvReview.RowHeadersWidth = 51;
            this.dgvReview.RowTemplate.Height = 24;
            this.dgvReview.Size = new System.Drawing.Size(425, 150);
            this.dgvReview.TabIndex = 7;
            // 
            // colwordrev
            // 
            this.colwordrev.HeaderText = "word";
            this.colwordrev.MinimumWidth = 6;
            this.colwordrev.Name = "colwordrev";
            this.colwordrev.ReadOnly = true;
            this.colwordrev.Width = 125;
            // 
            // coldefrev
            // 
            this.coldefrev.HeaderText = "definition";
            this.coldefrev.MinimumWidth = 6;
            this.coldefrev.Name = "coldefrev";
            this.coldefrev.ReadOnly = true;
            this.coldefrev.Width = 125;
            // 
            // btnMarkAsReviewed
            // 
            this.btnMarkAsReviewed.Location = new System.Drawing.Point(173, 260);
            this.btnMarkAsReviewed.Name = "btnMarkAsReviewed";
            this.btnMarkAsReviewed.Size = new System.Drawing.Size(146, 62);
            this.btnMarkAsReviewed.TabIndex = 6;
            this.btnMarkAsReviewed.Text = "MarkAsReviewed";
            this.btnMarkAsReviewed.UseVisualStyleBackColor = true;
            // 
            // btnstart
            // 
            this.btnstart.Location = new System.Drawing.Point(80, 208);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(75, 23);
            this.btnstart.TabIndex = 4;
            this.btnstart.Text = "start";
            this.btnstart.UseVisualStyleBackColor = true;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(472, 201);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(117, 37);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnClearReviewQueue
            // 
            this.btnClearReviewQueue.Location = new System.Drawing.Point(259, 197);
            this.btnClearReviewQueue.Name = "btnClearReviewQueue";
            this.btnClearReviewQueue.Size = new System.Drawing.Size(140, 45);
            this.btnClearReviewQueue.TabIndex = 2;
            this.btnClearReviewQueue.Text = "ClearReviewQueue";
            this.btnClearReviewQueue.UseVisualStyleBackColor = true;
            // 
            // listBoxReviewQueue
            // 
            this.listBoxReviewQueue.FormattingEnabled = true;
            this.listBoxReviewQueue.ItemHeight = 16;
            this.listBoxReviewQueue.Location = new System.Drawing.Point(21, 6);
            this.listBoxReviewQueue.Name = "listBoxReviewQueue";
            this.listBoxReviewQueue.Size = new System.Drawing.Size(353, 164);
            this.listBoxReviewQueue.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.listBoxActionHistory);
            this.tabPage4.Controls.Add(this.listBoxSearchHistory);
            this.tabPage4.Controls.Add(this.btnClearHistory);
            this.tabPage4.Controls.Add(this.btnClearSearchHistory);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1251, 434);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // listBoxActionHistory
            // 
            this.listBoxActionHistory.FormattingEnabled = true;
            this.listBoxActionHistory.ItemHeight = 16;
            this.listBoxActionHistory.Location = new System.Drawing.Point(577, 24);
            this.listBoxActionHistory.Name = "listBoxActionHistory";
            this.listBoxActionHistory.Size = new System.Drawing.Size(398, 164);
            this.listBoxActionHistory.TabIndex = 5;
            // 
            // listBoxSearchHistory
            // 
            this.listBoxSearchHistory.FormattingEnabled = true;
            this.listBoxSearchHistory.ItemHeight = 16;
            this.listBoxSearchHistory.Location = new System.Drawing.Point(8, 6);
            this.listBoxSearchHistory.Name = "listBoxSearchHistory";
            this.listBoxSearchHistory.Size = new System.Drawing.Size(252, 180);
            this.listBoxSearchHistory.TabIndex = 4;
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.Location = new System.Drawing.Point(515, 285);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(141, 65);
            this.btnClearHistory.TabIndex = 3;
            this.btnClearHistory.Text = "ClearHistory";
            this.btnClearHistory.UseVisualStyleBackColor = true;
            // 
            // btnClearSearchHistory
            // 
            this.btnClearSearchHistory.Location = new System.Drawing.Point(8, 297);
            this.btnClearSearchHistory.Name = "btnClearSearchHistory";
            this.btnClearSearchHistory.Size = new System.Drawing.Size(157, 40);
            this.btnClearSearchHistory.TabIndex = 0;
            this.btnClearSearchHistory.Text = "ClearSearchHistory";
            this.btnClearSearchHistory.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(883, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "label1";
            // 
            // txttotalwords
            // 
            this.txttotalwords.Location = new System.Drawing.Point(933, 316);
            this.txttotalwords.Name = "txttotalwords";
            this.txttotalwords.Size = new System.Drawing.Size(100, 22);
            this.txttotalwords.TabIndex = 12;
            this.txttotalwords.Text = "0";
            // 
            // form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 464);
            this.Controls.Add(this.tapword);
            this.Name = "form1";
            this.Text = "form1";
            this.Load += new System.EventHandler(this.form1_Load);
            this.tapword.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvword)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReview)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tapword;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btndeleteword;
        private System.Windows.Forms.Button btnsearchword;
        private System.Windows.Forms.Button btnaddword;
        private System.Windows.Forms.Button btneditword;
        private System.Windows.Forms.TextBox txtwordadd;
        private System.Windows.Forms.DataGridView dgvword;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnClearReviewQueue;
        private System.Windows.Forms.ListBox listBoxReviewQueue;
        private System.Windows.Forms.ListBox listBoxFavorites;
        private System.Windows.Forms.Button btnMarkAsReviewed;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ListBox listBoxActionHistory;
        private System.Windows.Forms.ListBox listBoxSearchHistory;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.Button btnClearSearchHistory;
        private System.Windows.Forms.TextBox txtdefinition;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnremovefav;
        private System.Windows.Forms.Button btnclearfev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colword;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefinition;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colfavorite;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colreview;
        private System.Windows.Forms.DataGridView dgvReview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colwordrev;
        private System.Windows.Forms.DataGridViewTextBoxColumn coldefrev;
        private System.Windows.Forms.Button btnredo;
        private System.Windows.Forms.Button btnundo;
        private System.Windows.Forms.TextBox txttotalwords;
        private System.Windows.Forms.Label label1;
    }
}


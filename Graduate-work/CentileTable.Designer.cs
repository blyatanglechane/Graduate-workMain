namespace Graduate_work
{
    partial class CentileTable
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CentileTable));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Возраст = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.n = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.M = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.δ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._50 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._75 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._90 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._97 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 50;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Возраст,
            this.n,
            this.M,
            this.mm,
            this.δ,
            this._3,
            this._10,
            this._25,
            this._50,
            this._75,
            this._90,
            this._97});
            this.dataGridView1.Location = new System.Drawing.Point(47, 56);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(705, 198);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridView1_CellPainting);
            // 
            // Возраст
            // 
            this.Возраст.HeaderText = "Возраст";
            this.Возраст.Name = "Возраст";
            // 
            // n
            // 
            this.n.HeaderText = "n";
            this.n.Name = "n";
            this.n.Width = 50;
            // 
            // M
            // 
            this.M.HeaderText = "M";
            this.M.Name = "M";
            this.M.Width = 50;
            // 
            // mm
            // 
            this.mm.HeaderText = "m";
            this.mm.Name = "mm";
            this.mm.Width = 50;
            // 
            // δ
            // 
            this.δ.HeaderText = "δ";
            this.δ.Name = "δ";
            this.δ.Width = 50;
            // 
            // _3
            // 
            this._3.HeaderText = "3-й";
            this._3.Name = "_3";
            this._3.Width = 50;
            // 
            // _10
            // 
            this._10.HeaderText = "10-й";
            this._10.Name = "_10";
            this._10.Width = 50;
            // 
            // _25
            // 
            this._25.HeaderText = "25-й";
            this._25.Name = "_25";
            this._25.Width = 50;
            // 
            // _50
            // 
            this._50.HeaderText = "50-й";
            this._50.Name = "_50";
            this._50.Width = 50;
            // 
            // _75
            // 
            this._75.HeaderText = "75-й";
            this._75.Name = "_75";
            this._75.Width = 50;
            // 
            // _90
            // 
            this._90.HeaderText = "90-й";
            this._90.Name = "_90";
            this._90.Width = 50;
            // 
            // _97
            // 
            this._97.HeaderText = "97-й";
            this._97.Name = "_97";
            this._97.Width = 50;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(182, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // button1
            // 
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Location = new System.Drawing.Point(722, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(30, 30);
            this.button1.TabIndex = 2;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CentileTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(755, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "CentileTable";
            this.Text = "CentileTable";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Возраст;
        private System.Windows.Forms.DataGridViewTextBoxColumn n;
        private System.Windows.Forms.DataGridViewTextBoxColumn M;
        private System.Windows.Forms.DataGridViewTextBoxColumn mm;
        private System.Windows.Forms.DataGridViewTextBoxColumn δ;
        private System.Windows.Forms.DataGridViewTextBoxColumn _3;
        private System.Windows.Forms.DataGridViewTextBoxColumn _10;
        private System.Windows.Forms.DataGridViewTextBoxColumn _25;
        private System.Windows.Forms.DataGridViewTextBoxColumn _50;
        private System.Windows.Forms.DataGridViewTextBoxColumn _75;
        private System.Windows.Forms.DataGridViewTextBoxColumn _90;
        private System.Windows.Forms.DataGridViewTextBoxColumn _97;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}
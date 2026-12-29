namespace kollok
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnLoad = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.txtCharge = new System.Windows.Forms.ToolStripTextBox();
            this.btnQuery1 = new System.Windows.Forms.ToolStripButton();
            this.btnQuerty2 = new System.Windows.Forms.ToolStripButton();
            this.btnQuery3 = new System.Windows.Forms.ToolStripButton();
            this.dgvPoints = new System.Windows.Forms.DataGridView();
            this.dgvScooters = new System.Windows.Forms.DataGridView();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.btnUpgrade = new System.Windows.Forms.Button();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScooters)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnLoad,
            this.toolStripSeparator1,
            this.toolStripLabel1,
            this.txtCharge,
            this.btnQuery1,
            this.btnQuerty2,
            this.btnQuery3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnSave
            // 
            this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 22);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLoad.Image = ((System.Drawing.Image)(resources.GetObject("btnLoad.Image")));
            this.btnLoad.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(65, 22);
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(39, 22);
            this.toolStripLabel1.Text = "Заряд";
            this.toolStripLabel1.Click += new System.EventHandler(this.toolStripLabel1_Click);
            // 
            // txtCharge
            // 
            this.txtCharge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCharge.Name = "txtCharge";
            this.txtCharge.Size = new System.Drawing.Size(100, 25);
            this.txtCharge.Text = "75%";
            this.txtCharge.Click += new System.EventHandler(this.txtCharge_Click);
            // 
            // btnQuery1
            // 
            this.btnQuery1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnQuery1.Image = ((System.Drawing.Image)(resources.GetObject("btnQuery1.Image")));
            this.btnQuery1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnQuery1.Name = "btnQuery1";
            this.btnQuery1.Size = new System.Drawing.Size(126, 22);
            this.btnQuery1.Text = "Запрос 1 (По заряду)";
            this.btnQuery1.Click += new System.EventHandler(this.btnQuery1_Click);
            // 
            // btnQuerty2
            // 
            this.btnQuerty2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnQuerty2.Image = ((System.Drawing.Image)(resources.GetObject("btnQuerty2.Image")));
            this.btnQuerty2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnQuerty2.Name = "btnQuerty2";
            this.btnQuerty2.Size = new System.Drawing.Size(127, 22);
            this.btnQuerty2.Text = "Запрос 2 (По кол-ву)";
            this.btnQuerty2.Click += new System.EventHandler(this.btnQuerty2_Click);
            // 
            // btnQuery3
            // 
            this.btnQuery3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnQuery3.Image = ((System.Drawing.Image)(resources.GetObject("btnQuery3.Image")));
            this.btnQuery3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnQuery3.Name = "btnQuery3";
            this.btnQuery3.Size = new System.Drawing.Size(124, 22);
            this.btnQuery3.Text = "Запрос 3 (По типам)";
            this.btnQuery3.Click += new System.EventHandler(this.btnQuery3_Click);
            // 
            // dgvPoints
            // 
            this.dgvPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoints.Location = new System.Drawing.Point(464, 41);
            this.dgvPoints.Name = "dgvPoints";
            this.dgvPoints.Size = new System.Drawing.Size(240, 150);
            this.dgvPoints.TabIndex = 1;
            this.dgvPoints.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPoints_CellContentClick);
            // 
            // dgvScooters
            // 
            this.dgvScooters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScooters.Location = new System.Drawing.Point(29, 41);
            this.dgvScooters.Name = "dgvScooters";
            this.dgvScooters.Size = new System.Drawing.Size(240, 150);
            this.dgvScooters.TabIndex = 2;
            this.dgvScooters.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvScooters_CellContentClick);
            // 
            // dgvResult
            // 
            this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResult.Location = new System.Drawing.Point(29, 242);
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.Size = new System.Drawing.Size(725, 226);
            this.dgvResult.TabIndex = 3;
            this.dgvResult.SelectionChanged += new System.EventHandler(this.dgvResult_SelectionChanged);
            // 
            // btnUpgrade
            // 
            this.btnUpgrade.Location = new System.Drawing.Point(481, 198);
            this.btnUpgrade.Name = "btnUpgrade";
            this.btnUpgrade.Size = new System.Drawing.Size(160, 23);
            this.btnUpgrade.TabIndex = 4;
            this.btnUpgrade.Text = "Улучшить заряд";
            this.btnUpgrade.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.btnUpgrade);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.dgvScooters);
            this.Controls.Add(this.dgvPoints);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScooters)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnLoad;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripTextBox txtCharge;
        private System.Windows.Forms.ToolStripButton btnQuery1;
        private System.Windows.Forms.ToolStripButton btnQuerty2;
        private System.Windows.Forms.ToolStripButton btnQuery3;
        private System.Windows.Forms.DataGridView dgvPoints;
        private System.Windows.Forms.DataGridView dgvScooters;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.Button btnUpgrade;
    }
}


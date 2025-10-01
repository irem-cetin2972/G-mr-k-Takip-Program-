namespace GümrükTakipProgramı
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cikisaracBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gumrukDataSet = new GümrükTakipProgramı.gumrukDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.cikisaracTableAdapter = new GümrükTakipProgramı.gumrukDataSetTableAdapters.cikisaracTableAdapter();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.girisaracBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.girisaracTableAdapter = new GümrükTakipProgramı.gumrukDataSetTableAdapters.girisaracTableAdapter();
            this.girisaracBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.plakaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yukcinsiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.olcubirimiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.miktarDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ulkesiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firmaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.araccinsiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uyrukDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soyadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pasaportnoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.giriszamanıDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gidecegiyerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.geldigiyerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cikisaracBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cikisaracBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gumrukDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.girisaracBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.girisaracBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cikisaracBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.CadetBlue;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(350, 324);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 59);
            this.button1.TabIndex = 0;
            this.button1.Text = "GİREN ARAÇ EKLE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(588, 324);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(137, 65);
            this.button2.TabIndex = 1;
            this.button2.Text = "ÇIKAN ARAÇ EKLE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.plakaDataGridViewTextBoxColumn,
            this.yukcinsiDataGridViewTextBoxColumn,
            this.olcubirimiDataGridViewTextBoxColumn,
            this.miktarDataGridViewTextBoxColumn,
            this.ulkesiDataGridViewTextBoxColumn,
            this.firmaDataGridViewTextBoxColumn,
            this.araccinsiDataGridViewTextBoxColumn,
            this.uyrukDataGridViewTextBoxColumn,
            this.adDataGridViewTextBoxColumn,
            this.soyadDataGridViewTextBoxColumn,
            this.pasaportnoDataGridViewTextBoxColumn,
            this.giriszamanıDataGridViewTextBoxColumn,
            this.gidecegiyerDataGridViewTextBoxColumn,
            this.geldigiyerDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.girisaracBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(33, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(730, 88);
            this.dataGridView1.TabIndex = 2;
            // 
            // cikisaracBindingSource
            // 
            this.cikisaracBindingSource.DataMember = "cikisarac";
            this.cikisaracBindingSource.DataSource = this.gumrukDataSet;
            // 
            // gumrukDataSet
            // 
            this.gumrukDataSet.DataSetName = "gumrukDataSet";
            this.gumrukDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(207, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(358, 46);
            this.label1.TabIndex = 3;
            this.label1.Text = "ARAÇ KAYITLARI";
            // 
            // button3
            // 
            this.button3.ImageKey = "button.png";
            this.button3.ImageList = this.ımageList1;
            this.button3.Location = new System.Drawing.Point(726, 12);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(37, 36);
            this.button3.TabIndex = 4;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "button.png");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(24, 330);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "PLAKA:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(109, 332);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(122, 22);
            this.textBox1.TabIndex = 6;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightSkyBlue;
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button5.Location = new System.Drawing.Point(109, 360);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(122, 37);
            this.button5.TabIndex = 8;
            this.button5.Text = "ARA";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // cikisaracTableAdapter
            // 
            this.cikisaracTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14});
            this.dataGridView2.DataSource = this.cikisaracBindingSource1;
            this.dataGridView2.Location = new System.Drawing.Point(35, 181);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(730, 88);
            this.dataGridView2.TabIndex = 9;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "plaka";
            this.dataGridViewTextBoxColumn1.HeaderText = "plaka";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "yukcinsi";
            this.dataGridViewTextBoxColumn2.HeaderText = "yukcinsi";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "olcubirimi";
            this.dataGridViewTextBoxColumn3.HeaderText = "olcubirimi";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "miktar";
            this.dataGridViewTextBoxColumn4.HeaderText = "miktar";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "ulkesi";
            this.dataGridViewTextBoxColumn5.HeaderText = "ulkesi";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "firma";
            this.dataGridViewTextBoxColumn6.HeaderText = "firma";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "araccinsi";
            this.dataGridViewTextBoxColumn7.HeaderText = "araccinsi";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "uyruk";
            this.dataGridViewTextBoxColumn8.HeaderText = "uyruk";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "ad";
            this.dataGridViewTextBoxColumn9.HeaderText = "ad";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 125;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "soyad";
            this.dataGridViewTextBoxColumn10.HeaderText = "soyad";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 125;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "pasaportno";
            this.dataGridViewTextBoxColumn11.HeaderText = "pasaportno";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.Width = 125;
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.DataPropertyName = "gidecegiyer";
            this.dataGridViewTextBoxColumn13.HeaderText = "gidecegiyer";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.Width = 125;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.DataPropertyName = "geldigiyer";
            this.dataGridViewTextBoxColumn14.HeaderText = "geldigiyer";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.Width = 125;
            // 
            // girisaracBindingSource
            // 
            this.girisaracBindingSource.DataMember = "girisarac";
            this.girisaracBindingSource.DataSource = this.gumrukDataSet;
            // 
            // girisaracTableAdapter
            // 
            this.girisaracTableAdapter.ClearBeforeFill = true;
            // 
            // girisaracBindingSource1
            // 
            this.girisaracBindingSource1.DataMember = "girisarac";
            this.girisaracBindingSource1.DataSource = this.gumrukDataSet;
            // 
            // plakaDataGridViewTextBoxColumn
            // 
            this.plakaDataGridViewTextBoxColumn.DataPropertyName = "plaka";
            this.plakaDataGridViewTextBoxColumn.HeaderText = "plaka";
            this.plakaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.plakaDataGridViewTextBoxColumn.Name = "plakaDataGridViewTextBoxColumn";
            this.plakaDataGridViewTextBoxColumn.Width = 125;
            // 
            // yukcinsiDataGridViewTextBoxColumn
            // 
            this.yukcinsiDataGridViewTextBoxColumn.DataPropertyName = "yukcinsi";
            this.yukcinsiDataGridViewTextBoxColumn.HeaderText = "yukcinsi";
            this.yukcinsiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.yukcinsiDataGridViewTextBoxColumn.Name = "yukcinsiDataGridViewTextBoxColumn";
            this.yukcinsiDataGridViewTextBoxColumn.Width = 125;
            // 
            // olcubirimiDataGridViewTextBoxColumn
            // 
            this.olcubirimiDataGridViewTextBoxColumn.DataPropertyName = "olcubirimi";
            this.olcubirimiDataGridViewTextBoxColumn.HeaderText = "olcubirimi";
            this.olcubirimiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.olcubirimiDataGridViewTextBoxColumn.Name = "olcubirimiDataGridViewTextBoxColumn";
            this.olcubirimiDataGridViewTextBoxColumn.Width = 125;
            // 
            // miktarDataGridViewTextBoxColumn
            // 
            this.miktarDataGridViewTextBoxColumn.DataPropertyName = "miktar";
            this.miktarDataGridViewTextBoxColumn.HeaderText = "miktar";
            this.miktarDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.miktarDataGridViewTextBoxColumn.Name = "miktarDataGridViewTextBoxColumn";
            this.miktarDataGridViewTextBoxColumn.Width = 125;
            // 
            // ulkesiDataGridViewTextBoxColumn
            // 
            this.ulkesiDataGridViewTextBoxColumn.DataPropertyName = "ulkesi";
            this.ulkesiDataGridViewTextBoxColumn.HeaderText = "ulkesi";
            this.ulkesiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ulkesiDataGridViewTextBoxColumn.Name = "ulkesiDataGridViewTextBoxColumn";
            this.ulkesiDataGridViewTextBoxColumn.Width = 125;
            // 
            // firmaDataGridViewTextBoxColumn
            // 
            this.firmaDataGridViewTextBoxColumn.DataPropertyName = "firma";
            this.firmaDataGridViewTextBoxColumn.HeaderText = "firma";
            this.firmaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.firmaDataGridViewTextBoxColumn.Name = "firmaDataGridViewTextBoxColumn";
            this.firmaDataGridViewTextBoxColumn.Width = 125;
            // 
            // araccinsiDataGridViewTextBoxColumn
            // 
            this.araccinsiDataGridViewTextBoxColumn.DataPropertyName = "araccinsi";
            this.araccinsiDataGridViewTextBoxColumn.HeaderText = "araccinsi";
            this.araccinsiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.araccinsiDataGridViewTextBoxColumn.Name = "araccinsiDataGridViewTextBoxColumn";
            this.araccinsiDataGridViewTextBoxColumn.Width = 125;
            // 
            // uyrukDataGridViewTextBoxColumn
            // 
            this.uyrukDataGridViewTextBoxColumn.DataPropertyName = "uyruk";
            this.uyrukDataGridViewTextBoxColumn.HeaderText = "uyruk";
            this.uyrukDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.uyrukDataGridViewTextBoxColumn.Name = "uyrukDataGridViewTextBoxColumn";
            this.uyrukDataGridViewTextBoxColumn.Width = 125;
            // 
            // adDataGridViewTextBoxColumn
            // 
            this.adDataGridViewTextBoxColumn.DataPropertyName = "ad";
            this.adDataGridViewTextBoxColumn.HeaderText = "ad";
            this.adDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.adDataGridViewTextBoxColumn.Name = "adDataGridViewTextBoxColumn";
            this.adDataGridViewTextBoxColumn.Width = 125;
            // 
            // soyadDataGridViewTextBoxColumn
            // 
            this.soyadDataGridViewTextBoxColumn.DataPropertyName = "soyad";
            this.soyadDataGridViewTextBoxColumn.HeaderText = "soyad";
            this.soyadDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.soyadDataGridViewTextBoxColumn.Name = "soyadDataGridViewTextBoxColumn";
            this.soyadDataGridViewTextBoxColumn.Width = 125;
            // 
            // pasaportnoDataGridViewTextBoxColumn
            // 
            this.pasaportnoDataGridViewTextBoxColumn.DataPropertyName = "pasaportno";
            this.pasaportnoDataGridViewTextBoxColumn.HeaderText = "pasaportno";
            this.pasaportnoDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.pasaportnoDataGridViewTextBoxColumn.Name = "pasaportnoDataGridViewTextBoxColumn";
            this.pasaportnoDataGridViewTextBoxColumn.Width = 125;
            // 
            // giriszamanıDataGridViewTextBoxColumn
            // 
            this.giriszamanıDataGridViewTextBoxColumn.DataPropertyName = "giriszamanı";
            this.giriszamanıDataGridViewTextBoxColumn.HeaderText = "giriszamanı";
            this.giriszamanıDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.giriszamanıDataGridViewTextBoxColumn.Name = "giriszamanıDataGridViewTextBoxColumn";
            this.giriszamanıDataGridViewTextBoxColumn.Width = 125;
            // 
            // gidecegiyerDataGridViewTextBoxColumn
            // 
            this.gidecegiyerDataGridViewTextBoxColumn.DataPropertyName = "gidecegiyer";
            this.gidecegiyerDataGridViewTextBoxColumn.HeaderText = "gidecegiyer";
            this.gidecegiyerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.gidecegiyerDataGridViewTextBoxColumn.Name = "gidecegiyerDataGridViewTextBoxColumn";
            this.gidecegiyerDataGridViewTextBoxColumn.Width = 125;
            // 
            // geldigiyerDataGridViewTextBoxColumn
            // 
            this.geldigiyerDataGridViewTextBoxColumn.DataPropertyName = "geldigiyer";
            this.geldigiyerDataGridViewTextBoxColumn.HeaderText = "geldigiyer";
            this.geldigiyerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.geldigiyerDataGridViewTextBoxColumn.Name = "geldigiyerDataGridViewTextBoxColumn";
            this.geldigiyerDataGridViewTextBoxColumn.Width = 125;
            // 
            // cikisaracBindingSource1
            // 
            this.cikisaracBindingSource1.DataMember = "cikisarac";
            this.cikisaracBindingSource1.DataSource = this.gumrukDataSet;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cikisaracBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gumrukDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.girisaracBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.girisaracBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cikisaracBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Button button5;
        private gumrukDataSet gumrukDataSet;
        private System.Windows.Forms.BindingSource cikisaracBindingSource;
        private gumrukDataSetTableAdapters.cikisaracTableAdapter cikisaracTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.BindingSource girisaracBindingSource;
        private gumrukDataSetTableAdapters.girisaracTableAdapter girisaracTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn plakaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn yukcinsiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn olcubirimiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn miktarDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ulkesiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firmaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn araccinsiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uyrukDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn soyadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pasaportnoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn giriszamanıDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gidecegiyerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn geldigiyerDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource girisaracBindingSource1;
        private System.Windows.Forms.BindingSource cikisaracBindingSource1;
    }
}
namespace cloudFinal
{
    partial class Form1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.richTextBox_Logger = new System.Windows.Forms.RichTextBox();
            this.button_refreshLoggerData = new System.Windows.Forms.Button();
            this.buttonResetLoggerData = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBox_envType = new System.Windows.Forms.TextBox();
            this.textBox_Uri = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_primaryKey = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_mail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dataGridView_Ex38 = new System.Windows.Forms.DataGridView();
            this.btn_Ex38 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_CrateDataInCloud = new System.Windows.Forms.Button();
            this.textBox_DatabaseNameToCreate = new System.Windows.Forms.TextBox();
            this.textBox_containerNameToCreate = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox14 = new System.Windows.Forms.GroupBox();
            this.radioButton_delete = new System.Windows.Forms.RadioButton();
            this.radioButton_replace = new System.Windows.Forms.RadioButton();
            this.radioButton_insert = new System.Windows.Forms.RadioButton();
            this.buttonPerformActivityInCloud = new System.Windows.Forms.Button();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.loadJsonFileBtn = new System.Windows.Forms.Button();
            this.jsonRichTextBox = new System.Windows.Forms.RichTextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Ex38)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox14.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(6, 3);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1696, 1123);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.TabIndexChanged += new System.EventHandler(this.tabControl1_TabIndexChanged);
            this.tabControl1.Enter += new System.EventHandler(this.tabControl1_Enter);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage1.Controls.Add(this.groupBox5);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(1680, 1076);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cloud Account information";
            this.tabPage1.Enter += new System.EventHandler(this.tabPage1_Enter);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.richTextBox_Logger);
            this.groupBox5.Controls.Add(this.button_refreshLoggerData);
            this.groupBox5.Controls.Add(this.buttonResetLoggerData);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox5.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox5.Location = new System.Drawing.Point(10, 619);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox5.Size = new System.Drawing.Size(1664, 451);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Log data";
            // 
            // richTextBox_Logger
            // 
            this.richTextBox_Logger.Location = new System.Drawing.Point(36, 56);
            this.richTextBox_Logger.Margin = new System.Windows.Forms.Padding(6);
            this.richTextBox_Logger.Name = "richTextBox_Logger";
            this.richTextBox_Logger.Size = new System.Drawing.Size(1597, 312);
            this.richTextBox_Logger.TabIndex = 11;
            this.richTextBox_Logger.Text = "";
            // 
            // button_refreshLoggerData
            // 
            this.button_refreshLoggerData.Location = new System.Drawing.Point(36, 380);
            this.button_refreshLoggerData.Margin = new System.Windows.Forms.Padding(6);
            this.button_refreshLoggerData.Name = "button_refreshLoggerData";
            this.button_refreshLoggerData.Size = new System.Drawing.Size(462, 66);
            this.button_refreshLoggerData.TabIndex = 10;
            this.button_refreshLoggerData.Text = "refresh data";
            this.button_refreshLoggerData.UseVisualStyleBackColor = true;
            this.button_refreshLoggerData.Click += new System.EventHandler(this.button_refreshLoggerData_Click);
            // 
            // buttonResetLoggerData
            // 
            this.buttonResetLoggerData.Location = new System.Drawing.Point(1171, 380);
            this.buttonResetLoggerData.Margin = new System.Windows.Forms.Padding(6);
            this.buttonResetLoggerData.Name = "buttonResetLoggerData";
            this.buttonResetLoggerData.Size = new System.Drawing.Size(462, 66);
            this.buttonResetLoggerData.TabIndex = 2;
            this.buttonResetLoggerData.Text = "reset data";
            this.buttonResetLoggerData.UseVisualStyleBackColor = true;
            this.buttonResetLoggerData.Click += new System.EventHandler(this.buttonResetLoggerData_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBox_envType);
            this.groupBox3.Controls.Add(this.textBox_Uri);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.textBox_primaryKey);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox3.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox3.Location = new System.Drawing.Point(10, 310);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox3.Size = new System.Drawing.Size(1052, 297);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "env Data";
            // 
            // textBox_envType
            // 
            this.textBox_envType.Location = new System.Drawing.Point(396, 66);
            this.textBox_envType.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_envType.Name = "textBox_envType";
            this.textBox_envType.ReadOnly = true;
            this.textBox_envType.Size = new System.Drawing.Size(637, 51);
            this.textBox_envType.TabIndex = 1;
            // 
            // textBox_Uri
            // 
            this.textBox_Uri.Location = new System.Drawing.Point(396, 153);
            this.textBox_Uri.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_Uri.Name = "textBox_Uri";
            this.textBox_Uri.ReadOnly = true;
            this.textBox_Uri.Size = new System.Drawing.Size(637, 51);
            this.textBox_Uri.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label4.Location = new System.Drawing.Point(202, 72);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(178, 44);
            this.label4.TabIndex = 0;
            this.label4.Text = "Env Type";
            // 
            // textBox_primaryKey
            // 
            this.textBox_primaryKey.Location = new System.Drawing.Point(396, 223);
            this.textBox_primaryKey.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_primaryKey.Name = "textBox_primaryKey";
            this.textBox_primaryKey.ReadOnly = true;
            this.textBox_primaryKey.Size = new System.Drawing.Size(637, 51);
            this.textBox_primaryKey.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label5.Location = new System.Drawing.Point(294, 153);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 44);
            this.label5.TabIndex = 0;
            this.label5.Text = "uri";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label6.Location = new System.Drawing.Point(170, 228);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(221, 44);
            this.label6.TabIndex = 0;
            this.label6.Text = "Primary key";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxId);
            this.groupBox1.Controls.Add(this.textBoxName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_mail);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox1.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox1.Location = new System.Drawing.Point(10, 21);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox1.Size = new System.Drawing.Size(1052, 277);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Developer Details";
            // 
            // textBoxId
            // 
            this.textBoxId.Location = new System.Drawing.Point(396, 64);
            this.textBoxId.Margin = new System.Windows.Forms.Padding(6);
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.ReadOnly = true;
            this.textBoxId.Size = new System.Drawing.Size(637, 51);
            this.textBoxId.TabIndex = 1;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(396, 127);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(6);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(637, 51);
            this.textBoxName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(268, 72);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // textBox_mail
            // 
            this.textBox_mail.Location = new System.Drawing.Point(396, 190);
            this.textBox_mail.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_mail.Name = "textBox_mail";
            this.textBox_mail.ReadOnly = true;
            this.textBox_mail.Size = new System.Drawing.Size(637, 51);
            this.textBox_mail.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label2.Location = new System.Drawing.Point(28, 131);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(304, 44);
            this.label2.TabIndex = 0;
            this.label2.Text = "Developer Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Location = new System.Drawing.Point(212, 190);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 44);
            this.label3.TabIndex = 0;
            this.label3.Text = "Email";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Location = new System.Drawing.Point(8, 39);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage3.Size = new System.Drawing.Size(1680, 1076);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "DBs And Containers";
            this.tabPage3.Enter += new System.EventHandler(this.tabPage3_Enter);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dataGridView_Ex38);
            this.groupBox4.Controls.Add(this.btn_Ex38);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox4.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox4.Location = new System.Drawing.Point(42, 341);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox4.Size = new System.Drawing.Size(1524, 706);
            this.groupBox4.TabIndex = 13;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Tables With All Objects";
            // 
            // dataGridView_Ex38
            // 
            this.dataGridView_Ex38.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Ex38.Location = new System.Drawing.Point(52, 187);
            this.dataGridView_Ex38.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView_Ex38.Name = "dataGridView_Ex38";
            this.dataGridView_Ex38.ReadOnly = true;
            this.dataGridView_Ex38.RowHeadersWidth = 51;
            this.dataGridView_Ex38.RowTemplate.Height = 24;
            this.dataGridView_Ex38.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Ex38.Size = new System.Drawing.Size(1419, 477);
            this.dataGridView_Ex38.TabIndex = 7;
            this.dataGridView_Ex38.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Ex38_CellDoubleClick);
            // 
            // btn_Ex38
            // 
            this.btn_Ex38.Location = new System.Drawing.Point(0, 80);
            this.btn_Ex38.Margin = new System.Windows.Forms.Padding(6);
            this.btn_Ex38.Name = "btn_Ex38";
            this.btn_Ex38.Size = new System.Drawing.Size(1449, 66);
            this.btn_Ex38.TabIndex = 2;
            this.btn_Ex38.Text = "show all objects from Tables in cloud";
            this.btn_Ex38.UseVisualStyleBackColor = true;
            this.btn_Ex38.Click += new System.EventHandler(this.btn_Ex38_Click_1);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_CrateDataInCloud);
            this.groupBox2.Controls.Add(this.textBox_DatabaseNameToCreate);
            this.groupBox2.Controls.Add(this.textBox_containerNameToCreate);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox2.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox2.Location = new System.Drawing.Point(42, 11);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox2.Size = new System.Drawing.Size(1524, 289);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Create DBs And Containers";
            // 
            // button_CrateDataInCloud
            // 
            this.button_CrateDataInCloud.Location = new System.Drawing.Point(484, 175);
            this.button_CrateDataInCloud.Margin = new System.Windows.Forms.Padding(6);
            this.button_CrateDataInCloud.Name = "button_CrateDataInCloud";
            this.button_CrateDataInCloud.Size = new System.Drawing.Size(454, 81);
            this.button_CrateDataInCloud.TabIndex = 2;
            this.button_CrateDataInCloud.Text = "create data in cloud";
            this.button_CrateDataInCloud.UseVisualStyleBackColor = true;
            this.button_CrateDataInCloud.Click += new System.EventHandler(this.button_CrateDataInCloud_Click);
            // 
            // textBox_DatabaseNameToCreate
            // 
            this.textBox_DatabaseNameToCreate.Location = new System.Drawing.Point(232, 66);
            this.textBox_DatabaseNameToCreate.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_DatabaseNameToCreate.Name = "textBox_DatabaseNameToCreate";
            this.textBox_DatabaseNameToCreate.Size = new System.Drawing.Size(320, 51);
            this.textBox_DatabaseNameToCreate.TabIndex = 1;
            // 
            // textBox_containerNameToCreate
            // 
            this.textBox_containerNameToCreate.Location = new System.Drawing.Point(1014, 66);
            this.textBox_containerNameToCreate.Margin = new System.Windows.Forms.Padding(6);
            this.textBox_containerNameToCreate.Name = "textBox_containerNameToCreate";
            this.textBox_containerNameToCreate.Size = new System.Drawing.Size(320, 51);
            this.textBox_containerNameToCreate.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label7.Location = new System.Drawing.Point(42, 72);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(185, 44);
            this.label7.TabIndex = 0;
            this.label7.Text = "DataBase";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label8.Location = new System.Drawing.Point(798, 75);
            this.label8.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(184, 44);
            this.label8.TabIndex = 0;
            this.label8.Text = "Container";
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage4.Controls.Add(this.groupBox14);
            this.tabPage4.Controls.Add(this.groupBox13);
            this.tabPage4.Location = new System.Drawing.Point(8, 39);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage4.Size = new System.Drawing.Size(1680, 1076);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            // 
            // groupBox14
            // 
            this.groupBox14.Controls.Add(this.radioButton_delete);
            this.groupBox14.Controls.Add(this.radioButton_replace);
            this.groupBox14.Controls.Add(this.radioButton_insert);
            this.groupBox14.Controls.Add(this.buttonPerformActivityInCloud);
            this.groupBox14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox14.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox14.Location = new System.Drawing.Point(10, 502);
            this.groupBox14.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox14.Name = "groupBox14";
            this.groupBox14.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox14.Size = new System.Drawing.Size(1620, 197);
            this.groupBox14.TabIndex = 11;
            this.groupBox14.TabStop = false;
            this.groupBox14.Text = "Perform Activity";
            // 
            // radioButton_delete
            // 
            this.radioButton_delete.AutoSize = true;
            this.radioButton_delete.Location = new System.Drawing.Point(256, 71);
            this.radioButton_delete.Margin = new System.Windows.Forms.Padding(6);
            this.radioButton_delete.Name = "radioButton_delete";
            this.radioButton_delete.Size = new System.Drawing.Size(144, 41);
            this.radioButton_delete.TabIndex = 3;
            this.radioButton_delete.TabStop = true;
            this.radioButton_delete.Text = "Delete";
            this.radioButton_delete.UseVisualStyleBackColor = true;
            // 
            // radioButton_replace
            // 
            this.radioButton_replace.AutoSize = true;
            this.radioButton_replace.Location = new System.Drawing.Point(482, 71);
            this.radioButton_replace.Margin = new System.Windows.Forms.Padding(6);
            this.radioButton_replace.Name = "radioButton_replace";
            this.radioButton_replace.Size = new System.Drawing.Size(170, 41);
            this.radioButton_replace.TabIndex = 2;
            this.radioButton_replace.TabStop = true;
            this.radioButton_replace.Text = "Replace";
            this.radioButton_replace.UseVisualStyleBackColor = true;
            // 
            // radioButton_insert
            // 
            this.radioButton_insert.AutoSize = true;
            this.radioButton_insert.Location = new System.Drawing.Point(36, 71);
            this.radioButton_insert.Margin = new System.Windows.Forms.Padding(6);
            this.radioButton_insert.Name = "radioButton_insert";
            this.radioButton_insert.Size = new System.Drawing.Size(133, 41);
            this.radioButton_insert.TabIndex = 1;
            this.radioButton_insert.TabStop = true;
            this.radioButton_insert.Text = "Insert";
            this.radioButton_insert.UseVisualStyleBackColor = true;
            // 
            // buttonPerformActivityInCloud
            // 
            this.buttonPerformActivityInCloud.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.buttonPerformActivityInCloud.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonPerformActivityInCloud.Font = new System.Drawing.Font("MV Boli", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPerformActivityInCloud.ForeColor = System.Drawing.Color.Maroon;
            this.buttonPerformActivityInCloud.Location = new System.Drawing.Point(952, 48);
            this.buttonPerformActivityInCloud.Margin = new System.Windows.Forms.Padding(6);
            this.buttonPerformActivityInCloud.Name = "buttonPerformActivityInCloud";
            this.buttonPerformActivityInCloud.Size = new System.Drawing.Size(656, 88);
            this.buttonPerformActivityInCloud.TabIndex = 0;
            this.buttonPerformActivityInCloud.Text = "Perform Activity In Cloud";
            this.buttonPerformActivityInCloud.UseVisualStyleBackColor = false;
            this.buttonPerformActivityInCloud.Click += new System.EventHandler(this.button_performActivityInCloud);
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.loadJsonFileBtn);
            this.groupBox13.Controls.Add(this.jsonRichTextBox);
            this.groupBox13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox13.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox13.Location = new System.Drawing.Point(10, 11);
            this.groupBox13.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox13.Size = new System.Drawing.Size(1620, 488);
            this.groupBox13.TabIndex = 12;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "Type Json Data Or Upload One";
            this.groupBox13.Leave += new System.EventHandler(this.groupBox13_Leave);
            // 
            // loadJsonFileBtn
            // 
            this.loadJsonFileBtn.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.loadJsonFileBtn.Cursor = System.Windows.Forms.Cursors.Default;
            this.loadJsonFileBtn.Font = new System.Drawing.Font("MV Boli", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadJsonFileBtn.ForeColor = System.Drawing.Color.Maroon;
            this.loadJsonFileBtn.Location = new System.Drawing.Point(36, 421);
            this.loadJsonFileBtn.Margin = new System.Windows.Forms.Padding(6);
            this.loadJsonFileBtn.Name = "loadJsonFileBtn";
            this.loadJsonFileBtn.Size = new System.Drawing.Size(328, 58);
            this.loadJsonFileBtn.TabIndex = 8;
            this.loadJsonFileBtn.Text = "Load Json File";
            this.loadJsonFileBtn.UseVisualStyleBackColor = false;
            this.loadJsonFileBtn.Click += new System.EventHandler(this.loadJsonFileBtn_Click);
            // 
            // jsonRichTextBox
            // 
            this.jsonRichTextBox.Location = new System.Drawing.Point(36, 48);
            this.jsonRichTextBox.Margin = new System.Windows.Forms.Padding(6);
            this.jsonRichTextBox.Name = "jsonRichTextBox";
            this.jsonRichTextBox.Size = new System.Drawing.Size(1538, 358);
            this.jsonRichTextBox.TabIndex = 0;
            this.jsonRichTextBox.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1702, 1145);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Ex38)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.groupBox14.ResumeLayout(false);
            this.groupBox14.PerformLayout();
            this.groupBox13.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox textBox_envType;
        private System.Windows.Forms.TextBox textBox_Uri;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_primaryKey;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_mail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button_CrateDataInCloud;
        private System.Windows.Forms.TextBox textBox_DatabaseNameToCreate;
        private System.Windows.Forms.TextBox textBox_containerNameToCreate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dataGridView_Ex38;
        private System.Windows.Forms.Button btn_Ex38;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RichTextBox richTextBox_Logger;
        private System.Windows.Forms.Button button_refreshLoggerData;
        private System.Windows.Forms.Button buttonResetLoggerData;
        private System.Windows.Forms.GroupBox groupBox14;
        private System.Windows.Forms.RadioButton radioButton_delete;
        private System.Windows.Forms.RadioButton radioButton_replace;
        private System.Windows.Forms.RadioButton radioButton_insert;
        private System.Windows.Forms.Button buttonPerformActivityInCloud;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.Button loadJsonFileBtn;
        private System.Windows.Forms.RichTextBox jsonRichTextBox;
    }
}


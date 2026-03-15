namespace PC_Parts_Editor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvParts = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnUpdate = new Button();
            comboType = new ComboBox();
            gbCpu = new GroupBox();
            label5 = new Label();
            numCpuTdp = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtCpuSocket = new TextBox();
            numCpuCores = new TextBox();
            txtName = new TextBox();
            txtBrand = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label6 = new Label();
            gbGpu = new GroupBox();
            label7 = new Label();
            numGpuPsu = new TextBox();
            label8 = new Label();
            label9 = new Label();
            numGpuVram = new TextBox();
            numGpuLength = new TextBox();
            gbMobo = new GroupBox();
            label10 = new Label();
            comboMoboRam = new TextBox();
            label11 = new Label();
            label12 = new Label();
            txtMoboSocket = new TextBox();
            comboMoboForm = new TextBox();
            gbRam = new GroupBox();
            label13 = new Label();
            numRamFreq = new TextBox();
            label14 = new Label();
            label15 = new Label();
            numRamSize = new TextBox();
            comboRamType = new TextBox();
            gbStorage = new GroupBox();
            label16 = new Label();
            numStorageSpeed = new TextBox();
            label17 = new Label();
            label18 = new Label();
            numStorageSize = new TextBox();
            comboStorageType = new TextBox();
            gbPsu = new GroupBox();
            label20 = new Label();
            label21 = new Label();
            numPsuWatt = new TextBox();
            comboPsuEff = new TextBox();
            gbCase = new GroupBox();
            label23 = new Label();
            label24 = new Label();
            comboCaseForm = new TextBox();
            numCaseMaxGpu = new TextBox();
            gbCooler = new GroupBox();
            chkIsWater = new CheckBox();
            label27 = new Label();
            numCoolerTdp = new TextBox();
            comboSort = new ComboBox();
            label19 = new Label();
            gbSmartFill = new GroupBox();
            label32 = new Label();
            label31 = new Label();
            label30 = new Label();
            label29 = new Label();
            label28 = new Label();
            label26 = new Label();
            label25 = new Label();
            label22 = new Label();
            txtQuickInput = new RichTextBox();
            chkEnableSmart = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dgvParts).BeginInit();
            gbCpu.SuspendLayout();
            gbGpu.SuspendLayout();
            gbMobo.SuspendLayout();
            gbRam.SuspendLayout();
            gbStorage.SuspendLayout();
            gbPsu.SuspendLayout();
            gbCase.SuspendLayout();
            gbCooler.SuspendLayout();
            gbSmartFill.SuspendLayout();
            SuspendLayout();
            // 
            // dgvParts
            // 
            dgvParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParts.Location = new Point(522, 12);
            dgvParts.Name = "dgvParts";
            dgvParts.Size = new Size(397, 607);
            dgvParts.TabIndex = 0;
            dgvParts.CellClick += dgvParts_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(398, 385);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(207, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(398, 430);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(317, 430);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Изменить";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // comboType
            // 
            comboType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboType.FormattingEnabled = true;
            comboType.Items.AddRange(new object[] { "Процессор", "Видеокарта", "Материнская плата", "Оперативная память", "Накопитель", "Блок питания", "Корпус", "Охлаждение" });
            comboType.Location = new Point(12, 38);
            comboType.Name = "comboType";
            comboType.Size = new Size(121, 23);
            comboType.TabIndex = 7;
            comboType.SelectedIndexChanged += comboType_SelectedIndexChanged;
            // 
            // gbCpu
            // 
            gbCpu.Controls.Add(label5);
            gbCpu.Controls.Add(numCpuTdp);
            gbCpu.Controls.Add(label3);
            gbCpu.Controls.Add(label4);
            gbCpu.Controls.Add(txtCpuSocket);
            gbCpu.Controls.Add(numCpuCores);
            gbCpu.Location = new Point(168, 144);
            gbCpu.Name = "gbCpu";
            gbCpu.Size = new Size(305, 235);
            gbCpu.TabIndex = 8;
            gbCpu.TabStop = false;
            gbCpu.Text = "Характеристики процессора";
            gbCpu.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 119);
            label5.Name = "label5";
            label5.Size = new Size(29, 15);
            label5.TabIndex = 12;
            label5.Text = "TDP";
            // 
            // numCpuTdp
            // 
            numCpuTdp.Location = new Point(6, 137);
            numCpuTdp.Name = "numCpuTdp";
            numCpuTdp.Size = new Size(283, 23);
            numCpuTdp.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 75);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 10;
            label3.Text = "Ядра";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 31);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 9;
            label4.Text = "Сокет";
            // 
            // txtCpuSocket
            // 
            txtCpuSocket.Location = new Point(6, 49);
            txtCpuSocket.Name = "txtCpuSocket";
            txtCpuSocket.Size = new Size(283, 23);
            txtCpuSocket.TabIndex = 7;
            // 
            // numCpuCores
            // 
            numCpuCores.Location = new Point(6, 93);
            numCpuCores.Name = "numCpuCores";
            numCpuCores.Size = new Size(283, 23);
            numCpuCores.TabIndex = 8;
            // 
            // txtName
            // 
            txtName.Location = new Point(178, 38);
            txtName.Name = "txtName";
            txtName.Size = new Size(283, 23);
            txtName.TabIndex = 3;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(178, 82);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(283, 23);
            txtBrand.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(178, 20);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 5;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(178, 64);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 6;
            label2.Text = "Бренд";
            label2.Click += label2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 20);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 10;
            label6.Text = "Категория";
            // 
            // gbGpu
            // 
            gbGpu.Controls.Add(label7);
            gbGpu.Controls.Add(numGpuPsu);
            gbGpu.Controls.Add(label8);
            gbGpu.Controls.Add(label9);
            gbGpu.Controls.Add(numGpuVram);
            gbGpu.Controls.Add(numGpuLength);
            gbGpu.Location = new Point(168, 144);
            gbGpu.Name = "gbGpu";
            gbGpu.Size = new Size(305, 235);
            gbGpu.TabIndex = 13;
            gbGpu.TabStop = false;
            gbGpu.Text = "Характеристики видеокарты";
            gbGpu.Visible = false;
            gbGpu.Enter += gbGpu_Enter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 119);
            label7.Name = "label7";
            label7.Size = new Size(122, 15);
            label7.TabIndex = 12;
            label7.Text = "Рекомендованый БП";
            // 
            // numGpuPsu
            // 
            numGpuPsu.Location = new Point(6, 137);
            numGpuPsu.Name = "numGpuPsu";
            numGpuPsu.Size = new Size(283, 23);
            numGpuPsu.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 75);
            label8.Name = "label8";
            label8.Size = new Size(71, 15);
            label8.TabIndex = 10;
            label8.Text = "Длина (мм)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 31);
            label9.Name = "label9";
            label9.Size = new Size(79, 15);
            label9.TabIndex = 9;
            label9.Text = "Видеопамять";
            // 
            // numGpuVram
            // 
            numGpuVram.Location = new Point(6, 49);
            numGpuVram.Name = "numGpuVram";
            numGpuVram.Size = new Size(283, 23);
            numGpuVram.TabIndex = 7;
            // 
            // numGpuLength
            // 
            numGpuLength.Location = new Point(6, 93);
            numGpuLength.Name = "numGpuLength";
            numGpuLength.Size = new Size(283, 23);
            numGpuLength.TabIndex = 8;
            // 
            // gbMobo
            // 
            gbMobo.Controls.Add(label10);
            gbMobo.Controls.Add(comboMoboRam);
            gbMobo.Controls.Add(label11);
            gbMobo.Controls.Add(label12);
            gbMobo.Controls.Add(txtMoboSocket);
            gbMobo.Controls.Add(comboMoboForm);
            gbMobo.Location = new Point(168, 144);
            gbMobo.Name = "gbMobo";
            gbMobo.Size = new Size(305, 235);
            gbMobo.TabIndex = 14;
            gbMobo.TabStop = false;
            gbMobo.Text = "Характеристики материнской платы";
            gbMobo.Visible = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 119);
            label10.Name = "label10";
            label10.Size = new Size(71, 15);
            label10.TabIndex = 12;
            label10.Text = "Тип памяти";
            // 
            // comboMoboRam
            // 
            comboMoboRam.Location = new Point(6, 137);
            comboMoboRam.Name = "comboMoboRam";
            comboMoboRam.Size = new Size(283, 23);
            comboMoboRam.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 75);
            label11.Name = "label11";
            label11.Size = new Size(84, 15);
            label11.TabIndex = 10;
            label11.Text = "Форм-фактор";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 31);
            label12.Name = "label12";
            label12.Size = new Size(39, 15);
            label12.TabIndex = 9;
            label12.Text = "Сокет";
            // 
            // txtMoboSocket
            // 
            txtMoboSocket.Location = new Point(6, 49);
            txtMoboSocket.Name = "txtMoboSocket";
            txtMoboSocket.Size = new Size(283, 23);
            txtMoboSocket.TabIndex = 7;
            // 
            // comboMoboForm
            // 
            comboMoboForm.Location = new Point(6, 93);
            comboMoboForm.Name = "comboMoboForm";
            comboMoboForm.Size = new Size(283, 23);
            comboMoboForm.TabIndex = 8;
            // 
            // gbRam
            // 
            gbRam.Controls.Add(label13);
            gbRam.Controls.Add(numRamFreq);
            gbRam.Controls.Add(label14);
            gbRam.Controls.Add(label15);
            gbRam.Controls.Add(numRamSize);
            gbRam.Controls.Add(comboRamType);
            gbRam.Location = new Point(168, 144);
            gbRam.Name = "gbRam";
            gbRam.Size = new Size(305, 235);
            gbRam.TabIndex = 15;
            gbRam.TabStop = false;
            gbRam.Text = "Характеристики оперативной памяти";
            gbRam.Visible = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 119);
            label13.Name = "label13";
            label13.Size = new Size(50, 15);
            label13.TabIndex = 12;
            label13.Text = "Частота";
            // 
            // numRamFreq
            // 
            numRamFreq.Location = new Point(6, 137);
            numRamFreq.Name = "numRamFreq";
            numRamFreq.Size = new Size(283, 23);
            numRamFreq.TabIndex = 11;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 75);
            label14.Name = "label14";
            label14.Size = new Size(71, 15);
            label14.TabIndex = 10;
            label14.Text = "Тип памяти";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 31);
            label15.Name = "label15";
            label15.Size = new Size(45, 15);
            label15.TabIndex = 9;
            label15.Text = "Объем";
            // 
            // numRamSize
            // 
            numRamSize.Location = new Point(6, 49);
            numRamSize.Name = "numRamSize";
            numRamSize.Size = new Size(283, 23);
            numRamSize.TabIndex = 7;
            // 
            // comboRamType
            // 
            comboRamType.Location = new Point(6, 93);
            comboRamType.Name = "comboRamType";
            comboRamType.Size = new Size(283, 23);
            comboRamType.TabIndex = 8;
            // 
            // gbStorage
            // 
            gbStorage.Controls.Add(label16);
            gbStorage.Controls.Add(numStorageSpeed);
            gbStorage.Controls.Add(label17);
            gbStorage.Controls.Add(label18);
            gbStorage.Controls.Add(numStorageSize);
            gbStorage.Controls.Add(comboStorageType);
            gbStorage.Location = new Point(168, 144);
            gbStorage.Name = "gbStorage";
            gbStorage.Size = new Size(305, 235);
            gbStorage.TabIndex = 16;
            gbStorage.TabStop = false;
            gbStorage.Text = "Характеристики накопителя";
            gbStorage.Visible = false;
            gbStorage.Enter += groupBox2_Enter;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(6, 119);
            label16.Name = "label16";
            label16.Size = new Size(59, 15);
            label16.TabIndex = 12;
            label16.Text = "Скорость";
            // 
            // numStorageSpeed
            // 
            numStorageSpeed.Location = new Point(6, 137);
            numStorageSpeed.Name = "numStorageSpeed";
            numStorageSpeed.Size = new Size(283, 23);
            numStorageSpeed.TabIndex = 11;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(6, 75);
            label17.Name = "label17";
            label17.Size = new Size(89, 15);
            label17.TabIndex = 10;
            label17.Text = "Тип (SSD/HDD)";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 31);
            label18.Name = "label18";
            label18.Size = new Size(45, 15);
            label18.TabIndex = 9;
            label18.Text = "Объем";
            // 
            // numStorageSize
            // 
            numStorageSize.Location = new Point(6, 49);
            numStorageSize.Name = "numStorageSize";
            numStorageSize.Size = new Size(283, 23);
            numStorageSize.TabIndex = 7;
            // 
            // comboStorageType
            // 
            comboStorageType.Location = new Point(6, 93);
            comboStorageType.Name = "comboStorageType";
            comboStorageType.Size = new Size(283, 23);
            comboStorageType.TabIndex = 8;
            // 
            // gbPsu
            // 
            gbPsu.Controls.Add(label20);
            gbPsu.Controls.Add(label21);
            gbPsu.Controls.Add(numPsuWatt);
            gbPsu.Controls.Add(comboPsuEff);
            gbPsu.Location = new Point(168, 144);
            gbPsu.Name = "gbPsu";
            gbPsu.Size = new Size(305, 235);
            gbPsu.TabIndex = 17;
            gbPsu.TabStop = false;
            gbPsu.Text = "Характеристики блока питания";
            gbPsu.Visible = false;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(6, 75);
            label20.Name = "label20";
            label20.Size = new Size(73, 15);
            label20.TabIndex = 10;
            label20.Text = "Сертификат";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(6, 31);
            label21.Name = "label21";
            label21.Size = new Size(90, 15);
            label21.TabIndex = 9;
            label21.Text = "Мощность (Вт)";
            // 
            // numPsuWatt
            // 
            numPsuWatt.Location = new Point(6, 49);
            numPsuWatt.Name = "numPsuWatt";
            numPsuWatt.Size = new Size(283, 23);
            numPsuWatt.TabIndex = 7;
            // 
            // comboPsuEff
            // 
            comboPsuEff.Location = new Point(6, 93);
            comboPsuEff.Name = "comboPsuEff";
            comboPsuEff.Size = new Size(283, 23);
            comboPsuEff.TabIndex = 8;
            // 
            // gbCase
            // 
            gbCase.Controls.Add(label23);
            gbCase.Controls.Add(label24);
            gbCase.Controls.Add(comboCaseForm);
            gbCase.Controls.Add(numCaseMaxGpu);
            gbCase.Location = new Point(168, 144);
            gbCase.Name = "gbCase";
            gbCase.Size = new Size(305, 235);
            gbCase.TabIndex = 18;
            gbCase.TabStop = false;
            gbCase.Text = "Характеристики корпуса";
            gbCase.Visible = false;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(6, 75);
            label23.Name = "label23";
            label23.Size = new Size(65, 15);
            label23.TabIndex = 10;
            label23.Text = "Макс. GPU";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(6, 31);
            label24.Name = "label24";
            label24.Size = new Size(119, 15);
            label24.TabIndex = 9;
            label24.Text = "Макс. Форм-фактор";
            // 
            // comboCaseForm
            // 
            comboCaseForm.Location = new Point(6, 49);
            comboCaseForm.Name = "comboCaseForm";
            comboCaseForm.Size = new Size(283, 23);
            comboCaseForm.TabIndex = 7;
            // 
            // numCaseMaxGpu
            // 
            numCaseMaxGpu.Location = new Point(6, 93);
            numCaseMaxGpu.Name = "numCaseMaxGpu";
            numCaseMaxGpu.Size = new Size(283, 23);
            numCaseMaxGpu.TabIndex = 8;
            // 
            // gbCooler
            // 
            gbCooler.Controls.Add(chkIsWater);
            gbCooler.Controls.Add(label27);
            gbCooler.Controls.Add(numCoolerTdp);
            gbCooler.Location = new Point(168, 144);
            gbCooler.Name = "gbCooler";
            gbCooler.Size = new Size(305, 235);
            gbCooler.TabIndex = 19;
            gbCooler.TabStop = false;
            gbCooler.Text = "Характеристики системы охлаждения";
            gbCooler.Visible = false;
            gbCooler.Enter += groupBox5_Enter;
            // 
            // chkIsWater
            // 
            chkIsWater.AutoSize = true;
            chkIsWater.Location = new Point(6, 86);
            chkIsWater.Name = "chkIsWater";
            chkIsWater.Size = new Size(141, 19);
            chkIsWater.TabIndex = 20;
            chkIsWater.Text = "Водяное охлаждение";
            chkIsWater.UseVisualStyleBackColor = true;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(6, 31);
            label27.Name = "label27";
            label27.Size = new Size(64, 15);
            label27.TabIndex = 9;
            label27.Text = "Макс. TDP";
            // 
            // numCoolerTdp
            // 
            numCoolerTdp.Location = new Point(6, 49);
            numCoolerTdp.Name = "numCoolerTdp";
            numCoolerTdp.Size = new Size(283, 23);
            numCoolerTdp.TabIndex = 7;
            // 
            // comboSort
            // 
            comboSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboSort.FormattingEnabled = true;
            comboSort.Items.AddRange(new object[] { "По категории", "По названию", "По бренду", "По ID" });
            comboSort.Location = new Point(362, 581);
            comboSort.Name = "comboSort";
            comboSort.Size = new Size(121, 23);
            comboSort.TabIndex = 20;
            comboSort.SelectedIndexChanged += comboSort_SelectedIndexChanged;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(362, 563);
            label19.Name = "label19";
            label19.Size = new Size(73, 15);
            label19.TabIndex = 21;
            label19.Text = "Сортировка";
            // 
            // gbSmartFill
            // 
            gbSmartFill.Controls.Add(label32);
            gbSmartFill.Controls.Add(label31);
            gbSmartFill.Controls.Add(label30);
            gbSmartFill.Controls.Add(label29);
            gbSmartFill.Controls.Add(label28);
            gbSmartFill.Controls.Add(label26);
            gbSmartFill.Controls.Add(label25);
            gbSmartFill.Controls.Add(label22);
            gbSmartFill.Controls.Add(txtQuickInput);
            gbSmartFill.Location = new Point(12, 20);
            gbSmartFill.Name = "gbSmartFill";
            gbSmartFill.Size = new Size(504, 359);
            gbSmartFill.TabIndex = 22;
            gbSmartFill.TabStop = false;
            gbSmartFill.Text = "Консольный ввод";
            gbSmartFill.Visible = false;
            gbSmartFill.Enter += gbSmartFill_Enter;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(6, 142);
            label32.Name = "label32";
            label32.Size = new Size(132, 15);
            label32.TabIndex = 31;
            label32.Text = "Примеры заполнения:";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(10, 305);
            label31.Name = "label31";
            label31.Size = new Size(363, 15);
            label31.TabIndex = 30;
            label31.Text = "cat:Охлаждение, name:iCUE H100i, brand:Corsair, tdp:300, water:да";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(10, 280);
            label30.Name = "label30";
            label30.Size = new Size(322, 15);
            label30.TabIndex = 29;
            label30.Text = "cat:Корпус, name:H510i, brand:NZXT, form:ATX, length:381";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(10, 258);
            label29.Name = "label29";
            label29.Size = new Size(396, 15);
            label29.TabIndex = 28;
            label29.Text = "cat:Блок питания, name:RM750x, brand:Corsair, watt:750, eff:80 Plus Gold";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(10, 233);
            label28.Name = "label28";
            label28.Size = new Size(445, 15);
            label28.TabIndex = 27;
            label28.Text = "cat:Накопитель, name:980 PRO, brand:Samsung, size:1000, type:NVMe, speed:7000";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(10, 210);
            label26.Name = "label26";
            label26.Size = new Size(480, 15);
            label26.TabIndex = 26;
            label26.Text = "cat:Оперативная память, name:FURY Beast, brand:Kingston, size:16, type:DDR4, freq:3200";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(10, 189);
            label25.Name = "label25";
            label25.Size = new Size(454, 15);
            label25.TabIndex = 25;
            label25.Text = "cat:Видеокарта, name:GeForce RTX 4070, brand:NVIDIA, vram:12, length:240, psu:600";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(10, 166);
            label22.Name = "label22";
            label22.Size = new Size(484, 15);
            label22.TabIndex = 24;
            label22.Text = "cat:Процессор, name:Core i5-12400F, brand:Intel, socket:LGA1700, cores:6, freq:2.5, tdp:65";
            // 
            // txtQuickInput
            // 
            txtQuickInput.Location = new Point(10, 31);
            txtQuickInput.Name = "txtQuickInput";
            txtQuickInput.Size = new Size(480, 87);
            txtQuickInput.TabIndex = 23;
            txtQuickInput.Text = "";
            // 
            // chkEnableSmart
            // 
            chkEnableSmart.AutoSize = true;
            chkEnableSmart.Location = new Point(22, 388);
            chkEnableSmart.Name = "chkEnableSmart";
            chkEnableSmart.Size = new Size(124, 19);
            chkEnableSmart.TabIndex = 23;
            chkEnableSmart.Text = "Консольный ввод";
            chkEnableSmart.UseVisualStyleBackColor = true;
            chkEnableSmart.CheckedChanged += chkEnableSmart_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(966, 639);
            Controls.Add(chkEnableSmart);
            Controls.Add(gbSmartFill);
            Controls.Add(label19);
            Controls.Add(comboSort);
            Controls.Add(gbCooler);
            Controls.Add(gbCase);
            Controls.Add(gbPsu);
            Controls.Add(gbRam);
            Controls.Add(gbStorage);
            Controls.Add(gbMobo);
            Controls.Add(gbGpu);
            Controls.Add(label6);
            Controls.Add(gbCpu);
            Controls.Add(comboType);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(label2);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(dgvParts);
            Controls.Add(txtName);
            Controls.Add(txtBrand);
            ForeColor = SystemColors.WindowText;
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvParts).EndInit();
            gbCpu.ResumeLayout(false);
            gbCpu.PerformLayout();
            gbGpu.ResumeLayout(false);
            gbGpu.PerformLayout();
            gbMobo.ResumeLayout(false);
            gbMobo.PerformLayout();
            gbRam.ResumeLayout(false);
            gbRam.PerformLayout();
            gbStorage.ResumeLayout(false);
            gbStorage.PerformLayout();
            gbPsu.ResumeLayout(false);
            gbPsu.PerformLayout();
            gbCase.ResumeLayout(false);
            gbCase.PerformLayout();
            gbCooler.ResumeLayout(false);
            gbCooler.PerformLayout();
            gbSmartFill.ResumeLayout(false);
            gbSmartFill.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvParts;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnUpdate_Click;
        private Button btnUpdate;
        private ComboBox comboType;
        private GroupBox gbCpu;
        private TextBox txtName;
        private TextBox txtBrand;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCpuSocket;
        private TextBox numCpuCores;
        private Label label5;
        private TextBox numCpuTdp;
        private Label label6;
        private GroupBox gbGpu;
        private Label label7;
        private TextBox numGpuPsu;
        private Label label8;
        private Label label9;
        private TextBox numGpuVram;
        private TextBox numGpuLength;
        private GroupBox gbMobo;
        private Label label10;
        private TextBox comboMoboRam;
        private Label label11;
        private Label label12;
        private TextBox txtMoboSocket;
        private TextBox comboMoboForm;
        private GroupBox gbRam;
        private Label label13;
        private TextBox numRamFreq;
        private Label label14;
        private Label label15;
        private TextBox numRamSize;
        private TextBox comboRamType;
        private GroupBox gbStorage;
        private Label label16;
        private TextBox numStorageSpeed;
        private Label label17;
        private Label label18;
        private TextBox numStorageSize;
        private TextBox comboStorageType;
        private GroupBox gbPsu;
        private Label label20;
        private Label label21;
        private TextBox numPsuWatt;
        private TextBox comboPsuEff;
        private GroupBox gbCase;
        private GroupBox gbCooler;
        private Label label27;
        private TextBox numCoolerTdp;
        private Label label23;
        private Label label24;
        private TextBox comboCaseForm;
        private TextBox numCaseMaxGpu;
        private CheckBox chkIsWater;
        private ComboBox comboSort;
        private Label label19;
        private GroupBox gbSmartFill;
        private RichTextBox txtQuickInput;
        private CheckBox chkEnableSmart;
        private Label label22;
        private Label label32;
        private Label label31;
        private Label label30;
        private Label label29;
        private Label label28;
        private Label label26;
        private Label label25;
    }
}

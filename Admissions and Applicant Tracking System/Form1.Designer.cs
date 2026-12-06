namespace Admissions_and_Applicant_Tracking_System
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuFileOpen = new ToolStripMenuItem();
            menuFileSave = new ToolStripMenuItem();
            menuFileSaveAs = new ToolStripMenuItem();
            menuFileSeparator = new ToolStripSeparator();
            menuFileExit = new ToolStripMenuItem();
            menuLists = new ToolStripMenuItem();
            menuListsGeneral = new ToolStripMenuItem();
            menuListsRecommended = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpGuide = new ToolStripMenuItem();
            menuHelpSeparator = new ToolStripSeparator();
            menuHelpAbout = new ToolStripMenuItem();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            statusStrip = new StatusStrip();
            lblFilePath = new ToolStripStatusLabel();
            lblTotalCount = new ToolStripStatusLabel();
            grpCard = new GroupBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            lblSpec2 = new Label();
            lblSpec1 = new Label();
            lblExtraEdu = new Label();
            lblBaseEdu = new Label();
            lblBasis = new Label();
            lblForm = new Label();
            lblCategory = new Label();
            lblScore = new Label();
            lblSnils = new Label();
            chkPaid = new CheckBox();
            chkOriginal = new CheckBox();
            cmbSpec2 = new ComboBox();
            cmbSpec1 = new ComboBox();
            txtExtraEdu = new TextBox();
            txtBaseEdu = new TextBox();
            cmbBasis = new ComboBox();
            cmbForm = new ComboBox();
            txtCategory = new TextBox();
            txtScore = new TextBox();
            mtxtSnils = new MaskedTextBox();
            grpTable = new GroupBox();
            dgvApplicants = new DataGridView();
            colNum = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colScore = new DataGridViewTextBoxColumn();
            colSnils = new DataGridViewTextBoxColumn();
            colForm = new DataGridViewTextBoxColumn();
            colBasis = new DataGridViewTextBoxColumn();
            colBaseEdu = new DataGridViewTextBoxColumn();
            colExtraEdu = new DataGridViewTextBoxColumn();
            colOriginal = new DataGridViewTextBoxColumn();
            colPaid = new DataGridViewTextBoxColumn();
            colSpec1 = new DataGridViewTextBoxColumn();
            colSpec2 = new DataGridViewTextBoxColumn();
            lblFilterSpec = new Label();
            cmbFilter = new ComboBox();
            btnSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            grpCard.SuspendLayout();
            grpTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApplicants).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuLists, menuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1184, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileOpen, menuFileSave, menuFileSaveAs, menuFileSeparator, menuFileExit });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(48, 20);
            menuFile.Text = "&Файл";
            // 
            // menuFileOpen
            // 
            menuFileOpen.Name = "menuFileOpen";
            menuFileOpen.ShortcutKeys = Keys.Control | Keys.O;
            menuFileOpen.Size = new Size(234, 22);
            menuFileOpen.Text = "&Открыть...";
            // 
            // menuFileSave
            // 
            menuFileSave.Name = "menuFileSave";
            menuFileSave.ShortcutKeys = Keys.Control | Keys.S;
            menuFileSave.Size = new Size(234, 22);
            menuFileSave.Text = "&Сохранить";
            // 
            // menuFileSaveAs
            // 
            menuFileSaveAs.Name = "menuFileSaveAs";
            menuFileSaveAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuFileSaveAs.Size = new Size(234, 22);
            menuFileSaveAs.Text = "Сохранить &как...";
            // 
            // menuFileSeparator
            // 
            menuFileSeparator.Name = "menuFileSeparator";
            menuFileSeparator.Size = new Size(231, 6);
            // 
            // menuFileExit
            // 
            menuFileExit.Name = "menuFileExit";
            menuFileExit.ShortcutKeys = Keys.Alt | Keys.F4;
            menuFileExit.Size = new Size(234, 22);
            menuFileExit.Text = "В&ыход";
            // 
            // menuLists
            // 
            menuLists.DropDownItems.AddRange(new ToolStripItem[] { menuListsGeneral, menuListsRecommended });
            menuLists.Name = "menuLists";
            menuLists.Size = new Size(60, 20);
            menuLists.Text = "С&писки";
            // 
            // menuListsGeneral
            // 
            menuListsGeneral.Name = "menuListsGeneral";
            menuListsGeneral.ShortcutKeys = Keys.Control | Keys.D1;
            menuListsGeneral.Size = new Size(305, 22);
            menuListsGeneral.Text = "&Общий рейтинговый список";
            // 
            // menuListsRecommended
            // 
            menuListsRecommended.Name = "menuListsRecommended";
            menuListsRecommended.ShortcutKeys = Keys.Control | Keys.D2;
            menuListsRecommended.Size = new Size(305, 22);
            menuListsRecommended.Text = "&Рекомендованные к зачислению...";
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpGuide, menuHelpSeparator, menuHelpAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(65, 20);
            menuHelp.Text = "&Справка";
            // 
            // menuHelpGuide
            // 
            menuHelpGuide.Name = "menuHelpGuide";
            menuHelpGuide.ShortcutKeys = Keys.F1;
            menuHelpGuide.Size = new Size(162, 22);
            menuHelpGuide.Text = "&Руководство";
            // 
            // menuHelpSeparator
            // 
            menuHelpSeparator.Name = "menuHelpSeparator";
            menuHelpSeparator.Size = new Size(159, 6);
            // 
            // menuHelpAbout
            // 
            menuHelpAbout.Name = "menuHelpAbout";
            menuHelpAbout.Size = new Size(162, 22);
            menuHelpAbout.Text = "&О программе...";
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Файлы Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Открыть файл Excel";
            // 
            // saveFileDialog
            // 
            saveFileDialog.DefaultExt = "xlsx";
            saveFileDialog.Filter = "Книга Excel (*.xlsx)|*.xlsx";
            saveFileDialog.Title = "Сохранить файл Excel как";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblFilePath, lblTotalCount });
            statusStrip.Location = new Point(0, 737);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1184, 24);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // lblFilePath
            // 
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(1036, 19);
            lblFilePath.Spring = true;
            lblFilePath.Text = "Файл не открыт";
            lblFilePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCount
            // 
            lblTotalCount.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(133, 19);
            lblTotalCount.Text = "Всего абитуриентов: 0";
            // 
            // grpCard
            // 
            grpCard.Controls.Add(btnClear);
            grpCard.Controls.Add(btnDelete);
            grpCard.Controls.Add(btnEdit);
            grpCard.Controls.Add(btnAdd);
            grpCard.Controls.Add(lblSpec2);
            grpCard.Controls.Add(lblSpec1);
            grpCard.Controls.Add(lblExtraEdu);
            grpCard.Controls.Add(lblBaseEdu);
            grpCard.Controls.Add(lblBasis);
            grpCard.Controls.Add(lblForm);
            grpCard.Controls.Add(lblCategory);
            grpCard.Controls.Add(lblScore);
            grpCard.Controls.Add(lblSnils);
            grpCard.Controls.Add(chkPaid);
            grpCard.Controls.Add(chkOriginal);
            grpCard.Controls.Add(cmbSpec2);
            grpCard.Controls.Add(cmbSpec1);
            grpCard.Controls.Add(txtExtraEdu);
            grpCard.Controls.Add(txtBaseEdu);
            grpCard.Controls.Add(cmbBasis);
            grpCard.Controls.Add(cmbForm);
            grpCard.Controls.Add(txtCategory);
            grpCard.Controls.Add(txtScore);
            grpCard.Controls.Add(mtxtSnils);
            grpCard.Dock = DockStyle.Left;
            grpCard.Location = new Point(0, 24);
            grpCard.Name = "grpCard";
            grpCard.Size = new Size(370, 713);
            grpCard.TabIndex = 2;
            grpCard.TabStop = false;
            grpCard.Text = "Карточка абитуриента";
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Location = new Point(188, 672);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(176, 35);
            btnClear.TabIndex = 23;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Enabled = false;
            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(6, 672);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(176, 35);
            btnDelete.TabIndex = 22;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnEdit.Enabled = false;
            btnEdit.Location = new Point(6, 631);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(358, 35);
            btnEdit.TabIndex = 21;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.Location = new Point(6, 590);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(358, 35);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Добавить абитуриента";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblSpec2
            // 
            lblSpec2.AutoSize = true;
            lblSpec2.Location = new Point(6, 414);
            lblSpec2.Name = "lblSpec2";
            lblSpec2.Size = new Size(117, 15);
            lblSpec2.TabIndex = 19;
            lblSpec2.Text = "Специальность №2:";
            // 
            // lblSpec1
            // 
            lblSpec1.AutoSize = true;
            lblSpec1.Location = new Point(6, 350);
            lblSpec1.Name = "lblSpec1";
            lblSpec1.Size = new Size(125, 15);
            lblSpec1.TabIndex = 18;
            lblSpec1.Text = "Специальность №1 *:";
            // 
            // lblExtraEdu
            // 
            lblExtraEdu.AutoSize = true;
            lblExtraEdu.Location = new Point(6, 286);
            lblExtraEdu.Name = "lblExtraEdu";
            lblExtraEdu.Size = new Size(178, 15);
            lblExtraEdu.TabIndex = 17;
            lblExtraEdu.Text = "Дополнительное образование:";
            // 
            // lblBaseEdu
            // 
            lblBaseEdu.AutoSize = true;
            lblBaseEdu.Location = new Point(6, 222);
            lblBaseEdu.Name = "lblBaseEdu";
            lblBaseEdu.Size = new Size(128, 15);
            lblBaseEdu.TabIndex = 16;
            lblBaseEdu.Text = "Базовое образование:";
            // 
            // lblBasis
            // 
            lblBasis.AutoSize = true;
            lblBasis.Location = new Point(188, 158);
            lblBasis.Name = "lblBasis";
            lblBasis.Size = new Size(115, 15);
            lblBasis.TabIndex = 15;
            lblBasis.Text = "Основа обучения *:";
            // 
            // lblForm
            // 
            lblForm.AutoSize = true;
            lblForm.Location = new Point(6, 158);
            lblForm.Name = "lblForm";
            lblForm.Size = new Size(112, 15);
            lblForm.TabIndex = 14;
            lblForm.Text = "Форма обучения *:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(6, 94);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(113, 15);
            lblCategory.TabIndex = 13;
            lblCategory.Text = "Категория (льгота):";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(188, 30);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(96, 15);
            lblScore.TabIndex = 12;
            lblScore.Text = "Средний балл *:\n";
            // 
            // lblSnils
            // 
            lblSnils.AutoSize = true;
            lblSnils.Location = new Point(6, 30);
            lblSnils.Name = "lblSnils";
            lblSnils.Size = new Size(132, 15);
            lblSnils.TabIndex = 11;
            lblSnils.Text = "СНИЛС абитуриента *:";
            // 
            // chkPaid
            // 
            chkPaid.AutoSize = true;
            chkPaid.Location = new Point(6, 506);
            chkPaid.Name = "chkPaid";
            chkPaid.Size = new Size(175, 19);
            chkPaid.TabIndex = 10;
            chkPaid.Text = "Внесена плата за обучение";
            chkPaid.UseVisualStyleBackColor = true;
            // 
            // chkOriginal
            // 
            chkOriginal.AutoSize = true;
            chkOriginal.Location = new Point(6, 481);
            chkOriginal.Name = "chkOriginal";
            chkOriginal.Size = new Size(165, 19);
            chkOriginal.TabIndex = 9;
            chkOriginal.Text = "Оригинал в личном деле";
            chkOriginal.UseVisualStyleBackColor = true;
            // 
            // cmbSpec2
            // 
            cmbSpec2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpec2.FormattingEnabled = true;
            cmbSpec2.Items.AddRange(new object[] { "09.02.11 Разработка и управление программным обеспечением", "38.02.01 Экономика и бухгалтерский учёт (по отраслям)", "15.02.16 Технология машиностроения", "15.02.17 Монтаж, техническое обслуживание, эксплуатация и ремонт промышленного оборудования (по отраслям)" });
            cmbSpec2.Location = new Point(6, 432);
            cmbSpec2.Name = "cmbSpec2";
            cmbSpec2.Size = new Size(358, 23);
            cmbSpec2.TabIndex = 8;
            // 
            // cmbSpec1
            // 
            cmbSpec1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpec1.FormattingEnabled = true;
            cmbSpec1.Items.AddRange(new object[] { "09.02.11 Разработка и управление программным обеспечением", "38.02.01 Экономика и бухгалтерский учёт (по отраслям)", "15.02.16 Технология машиностроения", "15.02.17 Монтаж, техническое обслуживание, эксплуатация и ремонт промышленного оборудования (по отраслям)" });
            cmbSpec1.Location = new Point(6, 368);
            cmbSpec1.Name = "cmbSpec1";
            cmbSpec1.Size = new Size(358, 23);
            cmbSpec1.TabIndex = 7;
            // 
            // txtExtraEdu
            // 
            txtExtraEdu.Location = new Point(6, 304);
            txtExtraEdu.Name = "txtExtraEdu";
            txtExtraEdu.Size = new Size(358, 23);
            txtExtraEdu.TabIndex = 6;
            // 
            // txtBaseEdu
            // 
            txtBaseEdu.Location = new Point(6, 240);
            txtBaseEdu.Name = "txtBaseEdu";
            txtBaseEdu.Size = new Size(358, 23);
            txtBaseEdu.TabIndex = 5;
            txtBaseEdu.Text = "Основное общее (9 классов)";
            // 
            // cmbBasis
            // 
            cmbBasis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBasis.FormattingEnabled = true;
            cmbBasis.Items.AddRange(new object[] { "Бюджетное финансирование", "Коммерческое финансирование" });
            cmbBasis.Location = new Point(188, 176);
            cmbBasis.Name = "cmbBasis";
            cmbBasis.Size = new Size(176, 23);
            cmbBasis.TabIndex = 4;
            // 
            // cmbForm
            // 
            cmbForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbForm.FormattingEnabled = true;
            cmbForm.Items.AddRange(new object[] { "Очная форма обучения", "Заочная форма обучения" });
            cmbForm.Location = new Point(6, 176);
            cmbForm.Name = "cmbForm";
            cmbForm.Size = new Size(176, 23);
            cmbForm.TabIndex = 3;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(6, 112);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(358, 23);
            txtCategory.TabIndex = 2;
            // 
            // txtScore
            // 
            txtScore.Location = new Point(188, 48);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(176, 23);
            txtScore.TabIndex = 1;
            // 
            // mtxtSnils
            // 
            mtxtSnils.Location = new Point(6, 48);
            mtxtSnils.Mask = "000-000-000 00";
            mtxtSnils.Name = "mtxtSnils";
            mtxtSnils.Size = new Size(176, 23);
            mtxtSnils.TabIndex = 0;
            // 
            // grpTable
            // 
            grpTable.Controls.Add(dgvApplicants);
            grpTable.Controls.Add(lblFilterSpec);
            grpTable.Controls.Add(cmbFilter);
            grpTable.Controls.Add(btnSearch);
            grpTable.Controls.Add(lblSearch);
            grpTable.Controls.Add(txtSearch);
            grpTable.Dock = DockStyle.Fill;
            grpTable.Location = new Point(370, 24);
            grpTable.Name = "grpTable";
            grpTable.Size = new Size(814, 713);
            grpTable.TabIndex = 3;
            grpTable.TabStop = false;
            grpTable.Text = "Рейтинговый список абитуриентов";
            // 
            // dgvApplicants
            // 
            dgvApplicants.AllowUserToAddRows = false;
            dgvApplicants.AllowUserToDeleteRows = false;
            dgvApplicants.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvApplicants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvApplicants.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvApplicants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplicants.Columns.AddRange(new DataGridViewColumn[] { colNum, colCategory, colScore, colSnils, colForm, colBasis, colBaseEdu, colExtraEdu, colOriginal, colPaid, colSpec1, colSpec2 });
            dgvApplicants.EnableHeadersVisualStyles = false;
            dgvApplicants.Location = new Point(6, 77);
            dgvApplicants.MultiSelect = false;
            dgvApplicants.Name = "dgvApplicants";
            dgvApplicants.ReadOnly = true;
            dgvApplicants.RowHeadersVisible = false;
            dgvApplicants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplicants.Size = new Size(802, 630);
            dgvApplicants.TabIndex = 5;
            // 
            // colNum
            // 
            colNum.HeaderText = "№ п/п";
            colNum.Name = "colNum";
            colNum.ReadOnly = true;
            colNum.Width = 63;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Категория абитуриента";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 152;
            // 
            // colScore
            // 
            colScore.HeaderText = "Средний балл аттестата";
            colScore.Name = "colScore";
            colScore.ReadOnly = true;
            colScore.Width = 152;
            // 
            // colSnils
            // 
            colSnils.HeaderText = "СНИЛС абитуриента";
            colSnils.Name = "colSnils";
            colSnils.ReadOnly = true;
            colSnils.Width = 135;
            // 
            // colForm
            // 
            colForm.HeaderText = "Форма обучения";
            colForm.Name = "colForm";
            colForm.ReadOnly = true;
            colForm.Width = 119;
            // 
            // colBasis
            // 
            colBasis.HeaderText = "Основа обучения";
            colBasis.Name = "colBasis";
            colBasis.ReadOnly = true;
            colBasis.Width = 122;
            // 
            // colBaseEdu
            // 
            colBaseEdu.HeaderText = "Базовое образование";
            colBaseEdu.Name = "colBaseEdu";
            colBaseEdu.ReadOnly = true;
            colBaseEdu.Width = 144;
            // 
            // colExtraEdu
            // 
            colExtraEdu.HeaderText = "Дополнительное образование";
            colExtraEdu.Name = "colExtraEdu";
            colExtraEdu.ReadOnly = true;
            colExtraEdu.Width = 190;
            // 
            // colOriginal
            // 
            colOriginal.HeaderText = "Оригинал в личном деле";
            colOriginal.Name = "colOriginal";
            colOriginal.ReadOnly = true;
            colOriginal.Width = 137;
            // 
            // colPaid
            // 
            colPaid.HeaderText = "Внесена плата за обучение";
            colPaid.Name = "colPaid";
            colPaid.ReadOnly = true;
            colPaid.Width = 121;
            // 
            // colSpec1
            // 
            colSpec1.HeaderText = "Специальность №1 в заявлении";
            colSpec1.Name = "colSpec1";
            colSpec1.ReadOnly = true;
            colSpec1.Width = 144;
            // 
            // colSpec2
            // 
            colSpec2.HeaderText = "Специальность №2 в заявлении";
            colSpec2.Name = "colSpec2";
            colSpec2.ReadOnly = true;
            colSpec2.Width = 144;
            // 
            // lblFilterSpec
            // 
            lblFilterSpec.AutoSize = true;
            lblFilterSpec.Location = new Point(253, 30);
            lblFilterSpec.Name = "lblFilterSpec";
            lblFilterSpec.Size = new Size(163, 15);
            lblFilterSpec.TabIndex = 4;
            lblFilterSpec.Text = "Фильтр (по специальности):";
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Все специальности", "09.02.11 Разработка и управление программным обеспечением", "38.02.01 Экономика и бухгалтерский учёт (по отраслям)", "15.02.16 Технология машиностроения", "15.02.17 Монтаж, техническое обслуживание, эксплуатация и ремонт промышленного оборудования (по отраслям)" });
            cmbFilter.Location = new Point(253, 48);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(555, 23);
            cmbFilter.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(172, 48);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(6, 30);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(6, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(160, 23);
            txtSearch.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1184, 761);
            Controls.Add(grpTable);
            Controls.Add(grpCard);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(1200, 800);
            Name = "Form1";
            Text = "Учёт абитуриентов и приёмной кампании";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            grpCard.ResumeLayout(false);
            grpCard.PerformLayout();
            grpTable.ResumeLayout(false);
            grpTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApplicants).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuFileOpen;
        private ToolStripMenuItem menuFileSave;
        private ToolStripMenuItem menuFileSaveAs;
        private ToolStripSeparator menuFileSeparator;
        private ToolStripMenuItem menuFileExit;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuHelpGuide;
        private ToolStripSeparator menuHelpSeparator;
        private ToolStripMenuItem menuHelpAbout;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblFilePath;
        private ToolStripStatusLabel lblTotalCount;
        private ToolStripMenuItem menuLists;
        private ToolStripMenuItem menuListsGeneral;
        private ToolStripMenuItem menuListsRecommended;
        private GroupBox grpCard;
        private MaskedTextBox mtxtSnils;
        private TextBox txtScore;
        private TextBox txtCategory;
        private ComboBox cmbForm;
        private ComboBox cmbBasis;
        private TextBox txtBaseEdu;
        private TextBox txtExtraEdu;
        private ComboBox cmbSpec1;
        private ComboBox cmbSpec2;
        private CheckBox chkOriginal;
        private CheckBox chkPaid;
        private Label lblSnils;
        private Label lblScore;
        private Label lblCategory;
        private Label lblForm;
        private Label lblBasis;
        private Label lblBaseEdu;
        private Label lblExtraEdu;
        private Label lblSpec1;
        private Label lblSpec2;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private GroupBox grpTable;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnSearch;
        private ComboBox cmbFilter;
        private Label lblFilterSpec;
        private DataGridView dgvApplicants;
        private DataGridViewTextBoxColumn colNum;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colScore;
        private DataGridViewTextBoxColumn colSnils;
        private DataGridViewTextBoxColumn colForm;
        private DataGridViewTextBoxColumn colBasis;
        private DataGridViewTextBoxColumn colBaseEdu;
        private DataGridViewTextBoxColumn colExtraEdu;
        private DataGridViewTextBoxColumn colOriginal;
        private DataGridViewTextBoxColumn colPaid;
        private DataGridViewTextBoxColumn colSpec1;
        private DataGridViewTextBoxColumn colSpec2;
    }
}

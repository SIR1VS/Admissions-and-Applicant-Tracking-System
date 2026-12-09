namespace Admissions_and_Applicant_Tracking_System
{
    partial class RecommendedForm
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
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
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            statusStrip = new StatusStrip();
            lblFilePath = new ToolStripStatusLabel();
            lblTotalCount = new ToolStripStatusLabel();
            grpParams = new GroupBox();
            grpCommPlaces = new GroupBox();
            numPlaces_150217 = new NumericUpDown();
            numPlaces_150216 = new NumericUpDown();
            lblComm_150217 = new Label();
            lblComm_150216 = new Label();
            lblComm_380201 = new Label();
            numPlaces_380201 = new NumericUpDown();
            numPlaces_090211 = new NumericUpDown();
            lblComm_090211 = new Label();
            grpBudgetPlaces = new GroupBox();
            numBudgetPlaces = new NumericUpDown();
            lblBudget_090211 = new Label();
            lblMinScoreGeneral = new Label();
            lblMinScoreQuota = new Label();
            txtMinScoreGeneral = new TextBox();
            txtMinScoreQuota = new TextBox();
            btnClear = new Button();
            btnRemoveRow = new Button();
            btnGenerate = new Button();
            lblForm = new Label();
            lblSpecialty = new Label();
            lblBasis = new Label();
            cmbForm = new ComboBox();
            cmbSpecialty = new ComboBox();
            cmbBasis = new ComboBox();
            grpPreview = new GroupBox();
            dgvRecommended = new DataGridView();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            grpParams.SuspendLayout();
            grpCommPlaces.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPlaces_150217).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_150216).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_380201).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_090211).BeginInit();
            grpBudgetPlaces.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBudgetPlaces).BeginInit();
            grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecommended).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuLists });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1184, 24);
            menuStrip.TabIndex = 2;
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
            menuFileOpen.Click += menuFileOpen_Click;
            // 
            // menuFileSave
            // 
            menuFileSave.Name = "menuFileSave";
            menuFileSave.ShortcutKeys = Keys.Control | Keys.S;
            menuFileSave.Size = new Size(234, 22);
            menuFileSave.Text = "&Сохранить";
            menuFileSave.Click += menuFileSave_Click;
            // 
            // menuFileSaveAs
            // 
            menuFileSaveAs.Name = "menuFileSaveAs";
            menuFileSaveAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuFileSaveAs.Size = new Size(234, 22);
            menuFileSaveAs.Text = "Сохранить &как...";
            menuFileSaveAs.Click += menuFileSaveAs_Click;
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
            menuFileExit.Click += menuFileExit_Click;
            // 
            // menuLists
            // 
            menuLists.DropDownItems.AddRange(new ToolStripItem[] { menuListsGeneral, menuListsRecommended });
            menuLists.Name = "menuLists";
            menuLists.Size = new Size(60, 20);
            menuLists.Text = "&Списки";
            // 
            // menuListsGeneral
            // 
            menuListsGeneral.Name = "menuListsGeneral";
            menuListsGeneral.ShortcutKeys = Keys.Control | Keys.D1;
            menuListsGeneral.Size = new Size(305, 22);
            menuListsGeneral.Text = "&Общий рейтинговый список";
            menuListsGeneral.Click += menuListsGeneral_Click;
            // 
            // menuListsRecommended
            // 
            menuListsRecommended.Name = "menuListsRecommended";
            menuListsRecommended.ShortcutKeys = Keys.Control | Keys.D2;
            menuListsRecommended.Size = new Size(305, 22);
            menuListsRecommended.Text = "&Рекомендованные к зачислению...";
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Книги Excel (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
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
            statusStrip.TabIndex = 3;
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
            // grpParams
            // 
            grpParams.Controls.Add(grpCommPlaces);
            grpParams.Controls.Add(grpBudgetPlaces);
            grpParams.Controls.Add(lblMinScoreGeneral);
            grpParams.Controls.Add(lblMinScoreQuota);
            grpParams.Controls.Add(txtMinScoreGeneral);
            grpParams.Controls.Add(txtMinScoreQuota);
            grpParams.Controls.Add(btnClear);
            grpParams.Controls.Add(btnRemoveRow);
            grpParams.Controls.Add(btnGenerate);
            grpParams.Controls.Add(lblForm);
            grpParams.Controls.Add(lblSpecialty);
            grpParams.Controls.Add(lblBasis);
            grpParams.Controls.Add(cmbForm);
            grpParams.Controls.Add(cmbSpecialty);
            grpParams.Controls.Add(cmbBasis);
            grpParams.Dock = DockStyle.Left;
            grpParams.Location = new Point(0, 24);
            grpParams.Name = "grpParams";
            grpParams.Size = new Size(370, 713);
            grpParams.TabIndex = 4;
            grpParams.TabStop = false;
            grpParams.Text = "Параметры формирования списка";
            // 
            // grpCommPlaces
            // 
            grpCommPlaces.Controls.Add(numPlaces_150217);
            grpCommPlaces.Controls.Add(numPlaces_150216);
            grpCommPlaces.Controls.Add(lblComm_150217);
            grpCommPlaces.Controls.Add(lblComm_150216);
            grpCommPlaces.Controls.Add(lblComm_380201);
            grpCommPlaces.Controls.Add(numPlaces_380201);
            grpCommPlaces.Controls.Add(numPlaces_090211);
            grpCommPlaces.Controls.Add(lblComm_090211);
            grpCommPlaces.Location = new Point(6, 286);
            grpCommPlaces.Name = "grpCommPlaces";
            grpCommPlaces.Size = new Size(358, 141);
            grpCommPlaces.TabIndex = 30;
            grpCommPlaces.TabStop = false;
            grpCommPlaces.Text = "Количество платных мест:";
            grpCommPlaces.Visible = false;
            // 
            // numPlaces_150217
            // 
            numPlaces_150217.Location = new Point(182, 112);
            numPlaces_150217.Name = "numPlaces_150217";
            numPlaces_150217.Size = new Size(170, 23);
            numPlaces_150217.TabIndex = 7;
            // 
            // numPlaces_150216
            // 
            numPlaces_150216.Location = new Point(6, 112);
            numPlaces_150216.Name = "numPlaces_150216";
            numPlaces_150216.Size = new Size(170, 23);
            numPlaces_150216.TabIndex = 6;
            // 
            // lblComm_150217
            // 
            lblComm_150217.AutoSize = true;
            lblComm_150217.Location = new Point(182, 94);
            lblComm_150217.Name = "lblComm_150217";
            lblComm_150217.Size = new Size(52, 15);
            lblComm_150217.TabIndex = 5;
            lblComm_150217.Text = "15.02.17:";
            // 
            // lblComm_150216
            // 
            lblComm_150216.AutoSize = true;
            lblComm_150216.Location = new Point(6, 94);
            lblComm_150216.Name = "lblComm_150216";
            lblComm_150216.Size = new Size(52, 15);
            lblComm_150216.TabIndex = 4;
            lblComm_150216.Text = "15.02.16:";
            // 
            // lblComm_380201
            // 
            lblComm_380201.AutoSize = true;
            lblComm_380201.Location = new Point(182, 30);
            lblComm_380201.Name = "lblComm_380201";
            lblComm_380201.Size = new Size(52, 15);
            lblComm_380201.TabIndex = 3;
            lblComm_380201.Text = "38.02.01:";
            // 
            // numPlaces_380201
            // 
            numPlaces_380201.Location = new Point(182, 48);
            numPlaces_380201.Name = "numPlaces_380201";
            numPlaces_380201.Size = new Size(170, 23);
            numPlaces_380201.TabIndex = 2;
            // 
            // numPlaces_090211
            // 
            numPlaces_090211.Location = new Point(6, 48);
            numPlaces_090211.Name = "numPlaces_090211";
            numPlaces_090211.Size = new Size(170, 23);
            numPlaces_090211.TabIndex = 1;
            // 
            // lblComm_090211
            // 
            lblComm_090211.AutoSize = true;
            lblComm_090211.Location = new Point(6, 30);
            lblComm_090211.Name = "lblComm_090211";
            lblComm_090211.Size = new Size(52, 15);
            lblComm_090211.TabIndex = 0;
            lblComm_090211.Text = "09.02.11:";
            // 
            // grpBudgetPlaces
            // 
            grpBudgetPlaces.Controls.Add(numBudgetPlaces);
            grpBudgetPlaces.Controls.Add(lblBudget_090211);
            grpBudgetPlaces.Location = new Point(6, 286);
            grpBudgetPlaces.Name = "grpBudgetPlaces";
            grpBudgetPlaces.Size = new Size(358, 77);
            grpBudgetPlaces.TabIndex = 29;
            grpBudgetPlaces.TabStop = false;
            grpBudgetPlaces.Text = "Количество бюджетных мест";
            // 
            // numBudgetPlaces
            // 
            numBudgetPlaces.Location = new Point(6, 48);
            numBudgetPlaces.Name = "numBudgetPlaces";
            numBudgetPlaces.Size = new Size(170, 23);
            numBudgetPlaces.TabIndex = 1;
            // 
            // lblBudget_090211
            // 
            lblBudget_090211.AutoSize = true;
            lblBudget_090211.Location = new Point(6, 30);
            lblBudget_090211.Name = "lblBudget_090211";
            lblBudget_090211.Size = new Size(52, 15);
            lblBudget_090211.TabIndex = 0;
            lblBudget_090211.Text = "09.02.11:";
            // 
            // lblMinScoreGeneral
            // 
            lblMinScoreGeneral.AutoSize = true;
            lblMinScoreGeneral.Location = new Point(188, 222);
            lblMinScoreGeneral.Name = "lblMinScoreGeneral";
            lblMinScoreGeneral.Size = new Size(118, 15);
            lblMinScoreGeneral.TabIndex = 28;
            lblMinScoreGeneral.Text = "Мин. балл (общий):";
            // 
            // lblMinScoreQuota
            // 
            lblMinScoreQuota.AutoSize = true;
            lblMinScoreQuota.Location = new Point(6, 222);
            lblMinScoreQuota.Name = "lblMinScoreQuota";
            lblMinScoreQuota.Size = new Size(115, 15);
            lblMinScoreQuota.TabIndex = 27;
            lblMinScoreQuota.Text = "Мин. балл (льгота):";
            // 
            // txtMinScoreGeneral
            // 
            txtMinScoreGeneral.Location = new Point(188, 240);
            txtMinScoreGeneral.Name = "txtMinScoreGeneral";
            txtMinScoreGeneral.PlaceholderText = "Например: 4,6500";
            txtMinScoreGeneral.Size = new Size(176, 23);
            txtMinScoreGeneral.TabIndex = 26;
            txtMinScoreGeneral.KeyPress += txtMinScoreGeneral_KeyPress;
            // 
            // txtMinScoreQuota
            // 
            txtMinScoreQuota.Location = new Point(6, 240);
            txtMinScoreQuota.Name = "txtMinScoreQuota";
            txtMinScoreQuota.PlaceholderText = "Например: 3,5000";
            txtMinScoreQuota.Size = new Size(176, 23);
            txtMinScoreQuota.TabIndex = 25;
            txtMinScoreQuota.KeyPress += txtMinScoreQuota_KeyPress;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Enabled = false;
            btnClear.Location = new Point(188, 672);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(176, 35);
            btnClear.TabIndex = 24;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemoveRow.Enabled = false;
            btnRemoveRow.ForeColor = Color.Red;
            btnRemoveRow.Location = new Point(6, 672);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(176, 35);
            btnRemoveRow.TabIndex = 9;
            btnRemoveRow.Text = "Исключить строку";
            btnRemoveRow.UseVisualStyleBackColor = true;
            btnRemoveRow.Click += btnRemoveRow_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGenerate.Location = new Point(6, 631);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(358, 35);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Сформировать список";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblForm
            // 
            lblForm.AutoSize = true;
            lblForm.Location = new Point(6, 158);
            lblForm.Name = "lblForm";
            lblForm.Size = new Size(104, 15);
            lblForm.TabIndex = 7;
            lblForm.Text = "Форма обучения:";
            // 
            // lblSpecialty
            // 
            lblSpecialty.AutoSize = true;
            lblSpecialty.Location = new Point(6, 94);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(95, 15);
            lblSpecialty.TabIndex = 6;
            lblSpecialty.Text = "Специальность:";
            // 
            // lblBasis
            // 
            lblBasis.AutoSize = true;
            lblBasis.Location = new Point(6, 30);
            lblBasis.Name = "lblBasis";
            lblBasis.Size = new Size(107, 15);
            lblBasis.TabIndex = 5;
            lblBasis.Text = "Основа обучения:";
            // 
            // cmbForm
            // 
            cmbForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbForm.FormattingEnabled = true;
            cmbForm.Items.AddRange(new object[] { "Очная форма обучения", "Заочная форма обучения" });
            cmbForm.Location = new Point(6, 176);
            cmbForm.Name = "cmbForm";
            cmbForm.Size = new Size(358, 23);
            cmbForm.TabIndex = 2;
            // 
            // cmbSpecialty
            // 
            cmbSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecialty.FormattingEnabled = true;
            cmbSpecialty.Items.AddRange(new object[] { "09.02.11 Разработка и управление программным обеспечением", "38.02.01 Экономика и бухгалтерский учёт (по отраслям)", "15.02.16 Технология машиностроения", "15.02.17 Монтаж, техническое обслуживание, эксплуатация и ремонт промышленного оборудования (по отраслям)" });
            cmbSpecialty.Location = new Point(6, 112);
            cmbSpecialty.Name = "cmbSpecialty";
            cmbSpecialty.Size = new Size(358, 23);
            cmbSpecialty.TabIndex = 1;
            // 
            // cmbBasis
            // 
            cmbBasis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBasis.FormattingEnabled = true;
            cmbBasis.Items.AddRange(new object[] { "Бюджетное финансирование", "Коммерческое финансирование" });
            cmbBasis.Location = new Point(6, 48);
            cmbBasis.Name = "cmbBasis";
            cmbBasis.Size = new Size(358, 23);
            cmbBasis.TabIndex = 0;
            cmbBasis.SelectedIndexChanged += cmbBasis_SelectedIndexChanged;
            // 
            // grpPreview
            // 
            grpPreview.Controls.Add(dgvRecommended);
            grpPreview.Dock = DockStyle.Fill;
            grpPreview.Location = new Point(370, 24);
            grpPreview.Name = "grpPreview";
            grpPreview.Size = new Size(814, 713);
            grpPreview.TabIndex = 5;
            grpPreview.TabStop = false;
            grpPreview.Text = "Список рекомендованных к зачислению";
            // 
            // dgvRecommended
            // 
            dgvRecommended.AllowUserToAddRows = false;
            dgvRecommended.AllowUserToDeleteRows = false;
            dgvRecommended.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecommended.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Control;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvRecommended.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvRecommended.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecommended.EnableHeadersVisualStyles = false;
            dgvRecommended.Location = new Point(6, 22);
            dgvRecommended.MultiSelect = false;
            dgvRecommended.Name = "dgvRecommended";
            dgvRecommended.ReadOnly = true;
            dgvRecommended.RowHeadersVisible = false;
            dgvRecommended.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecommended.Size = new Size(802, 685);
            dgvRecommended.TabIndex = 0;
            dgvRecommended.SelectionChanged += dgvRecommended_SelectionChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(grpPreview);
            Controls.Add(grpParams);
            Controls.Add(menuStrip);
            Controls.Add(statusStrip);
            MinimumSize = new Size(1200, 800);
            Name = "Form2";
            Text = "Рекомендованные к зачислению";
            FormClosing += Form2_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            grpParams.ResumeLayout(false);
            grpParams.PerformLayout();
            grpCommPlaces.ResumeLayout(false);
            grpCommPlaces.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPlaces_150217).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_150216).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_380201).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPlaces_090211).EndInit();
            grpBudgetPlaces.ResumeLayout(false);
            grpBudgetPlaces.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBudgetPlaces).EndInit();
            grpPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecommended).EndInit();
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
        private ToolStripMenuItem menuLists;
        private ToolStripMenuItem menuListsGeneral;
        private ToolStripMenuItem menuListsRecommended;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblFilePath;
        private ToolStripStatusLabel lblTotalCount;
        private GroupBox grpParams;
        private ComboBox cmbBasis;
        private ComboBox cmbSpecialty;
        private ComboBox cmbForm;
        private Label lblBasis;
        private Label lblSpecialty;
        private Label lblForm;
        private Button btnGenerate;
        private Button btnRemoveRow;
        private Button btnClear;
        private TextBox txtMinScoreQuota;
        private TextBox txtMinScoreGeneral;
        private Label lblMinScoreQuota;
        private Label lblMinScoreGeneral;
        private GroupBox grpBudgetPlaces;
        private NumericUpDown numBudgetPlaces;
        private Label lblBudget_090211;
        private GroupBox grpCommPlaces;
        private Label lblComm_150216;
        private Label lblComm_380201;
        private NumericUpDown numPlaces_380201;
        private NumericUpDown numPlaces_090211;
        private Label lblComm_090211;
        private NumericUpDown numPlaces_150217;
        private NumericUpDown numPlaces_150216;
        private Label lblComm_150217;
        private GroupBox grpPreview;
        private DataGridView dgvRecommended;
    }
}
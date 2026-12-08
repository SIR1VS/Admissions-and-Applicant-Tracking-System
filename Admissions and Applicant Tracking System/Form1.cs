using Admissions_and_Applicant_Tracking_System.Models;
using Admissions_and_Applicant_Tracking_System.Services;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Admissions_and_Applicant_Tracking_System;

public partial class Form1 : Form
{
    private bool _dirty;
    private bool _loading;
    private Applicant? _selected;

    private static List<Applicant> Items => AppState.Applicants;

    public Form1()
    {
        InitializeComponent();
        cmbForm.Items.Insert(0, "Выберите из списка");
        cmbBasis.Items.Insert(0, "Выберите из списка");
        cmbSpec1.Items.Insert(0, "Выберите из списка");
        cmbSpec2.Items.Insert(0, "не выбрана");
        cmbForm.SelectedIndex = 0;
        cmbBasis.SelectedIndex = 0;
        cmbSpec1.SelectedIndex = 0;
        cmbSpec2.SelectedIndex = 0;
        cmbFilter.SelectedIndex = 0;
        txtScore.MaxLength = 6;
        WireEvents();
        RefreshGrid();
    }

    private void WireEvents()
    {
        btnAdd.Click += (_, _) => AddApplicant();
        btnEdit.Click += (_, _) => EditApplicant();
        btnDelete.Click += (_, _) => DeleteApplicant();
        btnClear.Click += (_, _) => ClearTable();
        btnSearch.Click += (_, _) => RefreshGrid();
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { RefreshGrid(); e.SuppressKeyPress = true; }
        };
        txtSearch.TextChanged += (_, _) => { if (txtSearch.Text.Length == 0) RefreshGrid(); };
        cmbFilter.SelectedIndexChanged += (_, _) => RefreshGrid();
        dgvApplicants.SelectionChanged += (_, _) => OnRowSelected();

        txtScore.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                e.Handled = true;
        };
        txtCategory.KeyPress += (_, e) =>
        {
            if (char.IsDigit(e.KeyChar)) e.Handled = true;
        };

        menuFileOpen.Click += (_, _) => OpenFile();
        menuFileSave.Click += (_, _) => Save();
        menuFileSaveAs.Click += (_, _) => SaveAs();
        menuFileExit.Click += (_, _) => Close();
        menuListsRecommended.Click += (_, _) => OpenRecommended();

        FormClosing += (_, e) =>
        {
            if (e.CloseReason == CloseReason.UserClosing && !ConfirmDiscard()) e.Cancel = true;
        };
    }

    private void OnRowSelected()
    {
        if (_loading) return;
        _selected = dgvApplicants.SelectedRows.Count > 0 ? dgvApplicants.SelectedRows[0].Tag as Applicant : null;
        if (_selected is not null) FillCard(_selected);
        UpdateButtons();
    }

    private void AddApplicant()
    {
        var a = ReadCard(null);
        if (a is null) return;
        Items.Add(a);
        Commit();
    }

    private void EditApplicant()
    {
        if (_selected is null) return;
        var a = ReadCard(_selected);
        if (a is null) return;
        var t = _selected;
        t.Category = a.Category; t.Score = a.Score; t.Snils = a.Snils;
        t.Form = a.Form; t.Basis = a.Basis;
        t.BaseEdu = a.BaseEdu; t.ExtraEdu = a.ExtraEdu;
        t.HasOriginal = a.HasOriginal; t.HasPaid = a.HasPaid;
        t.Spec1 = a.Spec1; t.Spec2 = a.Spec2;
        Commit();
    }

    private void DeleteApplicant()
    {
        if (_selected is null) return;
        var r = MessageBox.Show(this, $"Удалить абитуриента со СНИЛС {_selected.Snils} из списка?",
            "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;
        Items.Remove(_selected);
        Commit();
    }

    private void ClearTable()
    {
        if (Items.Count == 0) return;
        var r = MessageBox.Show(this, "Удалить всех абитуриентов из таблицы? Файл на диске не изменится, пока вы не сохраните.",
            "Очистка таблицы", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;
        Items.Clear();
        Commit();
    }

    private void OpenFile()
    {
        if (!ConfirmDiscard()) return;
        if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var (loaded, errors) = ExcelService.LoadApplicants(openFileDialog.FileName);
            Items.Clear();
            Items.AddRange(loaded);
            SortRating();
            AppState.CurrentFilePath = openFileDialog.FileName;
            _dirty = errors.Count > 0;
            RefreshGrid();
            ResetCard();

            if (errors.Count > 0)
            {
                var shown = string.Join(Environment.NewLine, errors.Take(10));
                var more = errors.Count > 10 ? $"{Environment.NewLine}…и ещё {errors.Count - 10}" : "";
                MessageBox.Show(this, $"Загружено записей: {loaded.Count}. Пропущено строк: {errors.Count}.{Environment.NewLine}{Environment.NewLine}{shown}{more}",
                    "Файл загружен с замечаниями", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (IOException)
        {
            ShowFileError("Не удалось открыть файл. Возможно, он открыт в другой программе (например, в Excel). Закройте его и повторите попытку.");
        }
        catch (Exception ex)
        {
            ShowFileError("Файл не удалось прочитать как книгу Excel (.xlsx).\n" + ex.Message);
        }
    }

    private bool Save() => AppState.CurrentFilePath is null ? SaveAs() : SaveTo(AppState.CurrentFilePath);

    private bool SaveAs()
    {
        saveFileDialog.FileName = "";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return false;
        return SaveTo(saveFileDialog.FileName);
    }

    private void OpenRecommended()
    {
        using var f2 = new Form2();
        var result = f2.ShowDialog(this);
        if (result == DialogResult.Abort) Close();
    }

    private Applicant? ReadCard(Applicant? editing)
    {
        if (!mtxtSnils.MaskCompleted)
            return Warn("Введите СНИЛС полностью (11 цифр).", mtxtSnils);
        var snils = Rules.NormalizeSnils(mtxtSnils.Text);
        if (snils is null)
            return Warn("СНИЛС введён некорректно.", mtxtSnils);

        var dup = Items.FirstOrDefault(a => a != editing && a.Snils == snils);
        if (dup is not null)
            return Warn($"Абитуриент с СНИЛС {snils} уже есть в списке (№ {Items.IndexOf(dup) + 1}).", mtxtSnils);

        if (!Rules.TryParseScore(txtScore.Text, out var score))
            return Warn("Средний балл — число от 3,0000 до 5,0000 (не более 4 знаков после запятой).", txtScore);

        var category = txtCategory.Text.Trim();
        if (!Rules.IsValidCategory(category))
            return Warn("Категория должна содержать только текст, например «Ветеран боевых действий» или «СВО».", txtCategory);

        if (cmbForm.SelectedIndex <= 0)
            return Warn("Выберите форму обучения.", cmbForm);
        if (cmbBasis.SelectedIndex <= 0)
            return Warn("Выберите основу обучения.", cmbBasis);
        if (cmbSpec1.SelectedIndex <= 0)
            return Warn("Выберите специальность №1.", cmbSpec1);
        var form = (string)cmbForm.SelectedItem!;
        var basis = (string)cmbBasis.SelectedItem!;
        var spec1 = (string)cmbSpec1.SelectedItem!;

        var spec2 = cmbSpec2.SelectedIndex > 0 ? (string)cmbSpec2.SelectedItem! : "";
        if (spec2 == spec1)
            return Warn("Специальность №2 не должна совпадать со специальностью №1.", cmbSpec2);

        return new Applicant
        {
            Category = category,
            Score = score,
            Snils = snils,
            Form = form,
            Basis = basis,
            BaseEdu = txtBaseEdu.Text.Trim(),
            ExtraEdu = txtExtraEdu.Text.Trim(),
            HasOriginal = chkOriginal.Checked,
            HasPaid = chkPaid.Checked,
            Spec1 = spec1,
            Spec2 = spec2
        };
    }

    private Applicant? Warn(string message, System.Windows.Forms.Control focus)
    {
        MessageBox.Show(this, message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        return null;
    }

    private void FillCard(Applicant a)
    {
        mtxtSnils.Text = a.Snils;
        txtScore.Text = Rules.FormatScore(a.Score);
        txtCategory.Text = a.Category;
        cmbForm.SelectedItem = a.Form;
        cmbBasis.SelectedItem = a.Basis;
        txtBaseEdu.Text = a.BaseEdu;
        txtExtraEdu.Text = a.ExtraEdu;
        cmbSpec1.SelectedItem = a.Spec1;
        cmbSpec2.SelectedIndex = string.IsNullOrEmpty(a.Spec2) ? 0 : cmbSpec2.Items.IndexOf(a.Spec2);
        chkOriginal.Checked = a.HasOriginal;
        chkPaid.Checked = a.HasPaid;
    }

    private void ResetCard()
    {
        _loading = true;
        mtxtSnils.Clear();
        txtScore.Clear();
        txtCategory.Clear();
        cmbForm.SelectedIndex = 0;
        cmbBasis.SelectedIndex = 0;
        txtBaseEdu.Text = "Основное общее (9 классов)";
        txtExtraEdu.Clear();
        cmbSpec1.SelectedIndex = 0;
        cmbSpec2.SelectedIndex = 0;
        chkOriginal.Checked = false;
        chkPaid.Checked = false;
        dgvApplicants.ClearSelection();
        _selected = null;
        _loading = false;
        UpdateButtons();
        mtxtSnils.Focus();
    }

    private void UpdateButtons()
    {
        btnEdit.Enabled = _selected is not null;
        btnDelete.Enabled = _selected is not null;
        btnClear.Enabled = Items.Count > 0;
    }

    private void Commit()
    {
        SortRating();
        _dirty = true;
        RefreshGrid();
        ResetCard();
    }

    private static void SortRating()
    {
        var sorted = Items
            .OrderBy(a => string.IsNullOrWhiteSpace(a.Category) ? 1 : 0)
            .ThenByDescending(a => a.Score)
            .ToList();
        Items.Clear();
        Items.AddRange(sorted);
    }

    private IEnumerable<Applicant> VisibleApplicants()
    {
        IEnumerable<Applicant> q = Items;

        if (cmbFilter.SelectedIndex > 0 && cmbFilter.SelectedItem is string spec)
            q = q.Where(a => a.Spec1 == spec || a.Spec2 == spec);

        var text = txtSearch.Text.Trim();
        if (text.Length > 0)
        {
            var digits = new string(text.Where(char.IsDigit).ToArray());
            q = q.Where(a =>
            {
                var hay = string.Join("\u0001", Items.IndexOf(a) + 1, a.Category, Rules.FormatScore(a.Score), a.Snils, a.Form,
                    a.Basis, a.BaseEdu, a.ExtraEdu, a.Spec1, a.Spec2);
                if (hay.Contains(text, StringComparison.CurrentCultureIgnoreCase)) return true;
                return digits.Length > 0 && a.Snils.Replace("-", "").Replace(" ", "").Contains(digits);
            });
        }
        return q;
    }

    private void RefreshGrid()
    {
        _loading = true;
        var keep = _selected;
        dgvApplicants.Rows.Clear();
        foreach (var a in VisibleApplicants())
        {
            int i = dgvApplicants.Rows.Add(Items.IndexOf(a) + 1, a.Category, Rules.FormatScore(a.Score), a.Snils, a.Form,
                a.Basis, a.BaseEdu, a.ExtraEdu, a.HasOriginal ? "Да" : "", a.HasPaid ? "Да" : "",
                a.Spec1, a.Spec2);
            dgvApplicants.Rows[i].Tag = a;
            if (a == keep) dgvApplicants.Rows[i].Selected = true;
        }
        if (keep is null || !dgvApplicants.Rows.Cast<DataGridViewRow>().Any(r => r.Tag == keep))
            dgvApplicants.ClearSelection();
        _loading = false;
        UpdateStatus();
        UpdateButtons();
    }

    private void UpdateStatus()
    {
        lblFilePath.Text = AppState.CurrentFilePath ?? "Файл не открыт";
        lblTotalCount.Text = $"Всего абитуриентов: {Items.Count}";
    }

    private bool ConfirmDiscard()
    {
        if (!_dirty) return true;
        var r = MessageBox.Show(this, "В списке есть несохранённые изменения. Сохранить их?", "Несохранённые данные",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return r switch
        {
            DialogResult.Yes => Save(),
            DialogResult.No => true,
            _ => false
        };
    }

    private bool SaveTo(string path)
    {
        try
        {
            ExcelService.SaveApplicants(path, Items);
            AppState.CurrentFilePath = path;
            _dirty = false;
            UpdateStatus();
            return true;
        }
        catch (IOException)
        {
            ShowFileError("Не удалось сохранить файл. Возможно, он открыт в Excel. Закройте его или выберите другое имя.");
        }
        catch (UnauthorizedAccessException)
        {
            ShowFileError("Нет доступа для записи в выбранное место. Выберите другую папку.");
        }
        catch (Exception ex)
        {
            ShowFileError("Ошибка при сохранении файла.\n" + ex.Message);
        }
        return false;
    }

    private void ShowFileError(string message) =>
        MessageBox.Show(this, message, "Работа с файлом", MessageBoxButtons.OK, MessageBoxIcon.Error);
}

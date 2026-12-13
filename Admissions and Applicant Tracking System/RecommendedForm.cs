using Admissions_and_Applicant_Tracking_System.Models;
using Admissions_and_Applicant_Tracking_System.Services;

namespace Admissions_and_Applicant_Tracking_System;

public partial class RecommendedForm : Form
{
    private readonly List<RecommendedRow> _rows = new();
    private string? _filePath;
    private bool _dirty;
    private bool _loading;
    private bool _shifted;
    private int _shiftDelta;
    private bool _listCommercial;

    public RecommendedForm()
    {
        InitializeComponent();
        cmbForm.SelectedIndex = 0;
        cmbBasis.SelectedIndex = 0;
        cmbSpecialty.SelectedIndex = 0;
        foreach (var n in CommercialPlaces.Append(numBudgetPlaces)) { n.Minimum = 0; n.Maximum = 1000; }
        UpdateBasisUi();
        BindGrid();
    }

    private bool IsCommercial => cmbBasis.SelectedIndex == 1;

    private NumericUpDown[] CommercialPlaces =>
        new[] { numPlaces_090211, numPlaces_380201, numPlaces_150216, numPlaces_150217 };

    private void SaveAs()
    {
        if (_rows.Count == 0)
        {
            MessageBox.Show(this,
                            "Список пуст — сохранять нечего. Сформируйте список или откройте файл.",
                            "Сохранение",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            return;
        }
        saveFileDialog.FileName = "";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            if (_listCommercial) ExcelService.SaveCommercial(saveFileDialog.FileName, _rows);
            else ExcelService.SaveBudget(saveFileDialog.FileName, _rows[0].Spec, _rows);
            _filePath = saveFileDialog.FileName;
            _dirty = false;
            UpdateButtons();
        }
        catch (Exception ex)
        {
            ShowFileError("Ошибка при сохранении файла.\n" + ex.Message);
        }
    }

    private void UpdateBasisUi()
    {
        bool comm = IsCommercial;
        grpCommPlaces.Visible = comm;
        grpBudgetPlaces.Visible = !comm;
        lblSpecialty.Visible = !comm;
        cmbSpecialty.Visible = !comm;
        if (comm == _shifted) return;
        if (comm) _shiftDelta = lblForm.Top - lblSpecialty.Top;
        int d = comm ? -_shiftDelta : _shiftDelta;
        foreach (var c in new Control[] { lblForm, cmbForm, lblMinScoreQuota, lblMinScoreGeneral, txtMinScoreQuota, txtMinScoreGeneral, grpCommPlaces, grpBudgetPlaces })
            c.Top += d;
        _shifted = comm;
    }

    private void UpdateButtons()
    {
        btnClear.Enabled = _rows.Count > 0;
        btnRemoveRow.Enabled = _rows.Count > 0 && dgvRecommended.SelectedRows.Count > 0;
        lblTotalCount.Text = $"Всего абитуриентов: {_rows.Count}";
        lblFilePath.Text = _filePath ?? "Файл не открыт";
    }

    private bool TryReadMin(TextBox box, out decimal value)
    {
        value = 3m;
        if (string.IsNullOrWhiteSpace(box.Text)) return true;
        if (Rules.TryParseScore(box.Text, out value)) return true;
        MessageBox.Show(this,
                        "Минимальный балл — число от 3,0000 до 5,0000 (не более 4 знаков после запятой).",
                        "Проверка данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
        box.Focus();
        return false;
    }

    private List<RecommendedRow> Build(string spec, string basis, string form, int places,
        decimal minGeneral, decimal minQuota, bool quotaFirst)
    {
        var q = AppState.Applicants.Where(a => a.Basis == basis && a.Form == form && (a.Spec1 == spec || a.Spec2 == spec)
                                   && a.Score >= (string.IsNullOrWhiteSpace(a.Category) ? minGeneral : minQuota));

        IOrderedEnumerable<Applicant> ordered = quotaFirst
            ? q.OrderBy(a => string.IsNullOrWhiteSpace(a.Category) ? 1 : 0).ThenByDescending(a => a.Score)
            : q.OrderByDescending(a => a.Score);

        var list = ordered
            .ThenByDescending(a => a.HasOriginal)
            .ThenBy(a => a.Spec1 == spec ? 0 : 1)
            .Take(places)
            .Select(a => new RecommendedRow
            {
                Spec = spec,
                Category = a.Category,
                Score = a.Score,
                Snils = a.Snils,
                Form = a.Form,
                Basis = a.Basis
            }).ToList();

        for (int i = 0; i < list.Count; i++) list[i].Number = i + 1;
        return list;
    }

    private void BindGrid()
    {
        dgvRecommended.SuspendLayout();
        dgvRecommended.Rows.Clear();
        dgvRecommended.Columns.Clear();

        bool comm = _listCommercial;
        if (comm)
        {
            AddCol("Специальность");
            AddCol("№ п/п");
            AddCol("СНИЛС");
            AddCol("Средний балл аттестата за 9 классов");
            AddCol("Основа обучения");
        }
        else
        {
            AddCol("№ п/п");
            AddCol("Категория");
            AddCol("Средний балл аттестата");
            AddCol("СНИЛС");
            AddCol("Форма обучения");
            AddCol("Основа обучения");
        }

        foreach (var x in _rows)
        {
            int i = comm
                ? dgvRecommended.Rows.Add(x.Spec, x.Number, x.Snils, Rules.FormatScore(x.Score), x.Basis)
                : dgvRecommended.Rows.Add(x.Number, x.Category, Rules.FormatScore(x.Score), x.Snils, x.Form, x.Basis);
            dgvRecommended.Rows[i].Tag = x;
        }
        dgvRecommended.ClearSelection();
        dgvRecommended.ResumeLayout();
        UpdateButtons();
    }

    private void AddCol(string header)
    {
        dgvRecommended.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header, SortMode = DataGridViewColumnSortMode.NotSortable });
    }

    private void ShowFileError(string message) =>
        MessageBox.Show(this,
                        message,
                        "Работа с файлом",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

    private void cmbBasis_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        UpdateBasisUi();
        if (_rows.Count == 0) { _listCommercial = IsCommercial; BindGrid(); }
    }

    private void btnGenerate_Click(object sender, EventArgs e)
    {
        if (cmbForm.SelectedItem is not string form)
        {
            MessageBox.Show(this,
                            "Выберите форму обучения.",
                            "Проверка данных",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
            cmbForm.Focus();
            return;
        }
        if (!TryReadMin(txtMinScoreQuota, out var minQuota)) return;
        if (!TryReadMin(txtMinScoreGeneral, out var minGeneral)) return;

        if (AppState.Applicants.Count == 0)
        {
            MessageBox.Show(this,
                            "Общий рейтинговый список пуст — формировать список не из чего. Вернитесь к рейтинговому списку и добавьте абитуриентов.",
                            "Нет данных",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            return;
        }

        var result = new List<RecommendedRow>();
        if (IsCommercial)
        {
            if (CommercialPlaces.All(n => n.Value == 0))
            {
                MessageBox.Show(this,
                                "Укажите количество мест хотя бы по одной специальности.",
                                "Проверка данных",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            for (int i = 0; i < AppState.Specialties.Length; i++)
                result.AddRange(Build(AppState.Specialties[i], Rules.Commercial, form, (int)CommercialPlaces[i].Value, minGeneral, minQuota, false));
        }
        else
        {
            if (cmbSpecialty.SelectedItem is not string spec)
            {
                MessageBox.Show(this,
                                "Выберите специальность.",
                                "Проверка данных",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                cmbSpecialty.Focus();
                return;
            }
            if (numBudgetPlaces.Value == 0)
            {
                MessageBox.Show(this,
                                "Укажите количество бюджетных мест.",
                                "Проверка данных",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                numBudgetPlaces.Focus();
                return;
            }
            result.AddRange(Build(spec, Rules.Budget, form, (int)numBudgetPlaces.Value, minGeneral, minQuota, true));
        }

        if (_rows.Count > 0 && _dirty)
        {
            var r = MessageBox.Show(this,
                                    "Текущий несохранённый список будет заменён новым. Продолжить?",
                                    "Формирование списка",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
        }

        _rows.Clear();
        _rows.AddRange(result);
        _listCommercial = IsCommercial;
        _filePath = null;
        _dirty = _rows.Count > 0;
        BindGrid();

        if (_rows.Count == 0)
            MessageBox.Show(this,
                            "Подходящих абитуриентов не найдено. Проверьте форму обучения, специальность и минимальные баллы.",
                            "Список пуст",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
    }

    private void btnRemoveRow_Click(object sender, EventArgs e)
    {
        if (dgvRecommended.SelectedRows.Count == 0 || dgvRecommended.SelectedRows[0].Tag is not RecommendedRow row) return;
        var r = MessageBox.Show(this,
                                $"Исключить абитуриента со СНИЛС {row.Snils} из списка?",
                                "Исключение из списка",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;
        _rows.Remove(row);
        foreach (var g in _rows.GroupBy(x => x.Spec))
        {
            int n = 1;
            foreach (var x in g) x.Number = n++;
        }
        _dirty = true;
        BindGrid();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        if (_rows.Count == 0) return;
        var r = MessageBox.Show(this,
                                "Очистить таблицу списка рекомендованных?",
                                "Очистка таблицы",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;
        _rows.Clear();
        _dirty = false;
        BindGrid();
    }

    private void dgvRecommended_SelectionChanged(object sender, EventArgs e)
    {
        UpdateButtons();
    }

    private void txtMinScoreGeneral_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            e.Handled = true;
    }

    private void txtMinScoreQuota_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            e.Handled = true;
    }

    private void menuFileOpen_Click(object sender, EventArgs e)
    {
        if (_rows.Count > 0 && _dirty)
        {
            var q = MessageBox.Show(this,
                                    "Текущий несохранённый список будет заменён содержимым файла. Продолжить?",
                                    "Открытие файла",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
            if (q != DialogResult.Yes) return;
        }
        if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;

        var (rows, isBudget, _) = ExcelService.LoadRecommended(openFileDialog.FileName);
        _loading = true;
        cmbBasis.SelectedIndex = isBudget ? 0 : 1;
        _loading = false;
        UpdateBasisUi();

        _rows.Clear();
        _rows.AddRange(rows);
        _listCommercial = !isBudget;
        if (isBudget && rows.Count > 0)
        {
            int si = Array.IndexOf(AppState.Specialties, rows[0].Spec);
            if (si >= 0) cmbSpecialty.SelectedIndex = si;
            int fi = Array.IndexOf(AppState.StudyForms, rows[0].Form);
            if (fi >= 0) cmbForm.SelectedIndex = fi;
        }
        _filePath = openFileDialog.FileName;
        _dirty = false;
        BindGrid();
    }

    private void menuFileSave_Click(object sender, EventArgs e)
    {
        SaveAs();
    }

    private void menuFileSaveAs_Click(object sender, EventArgs e)
    {
        SaveAs();
    }

    private void menuFileExit_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Abort;
        Close();
    }

    private void menuListsGeneral_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Form2_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && _dirty && _rows.Count > 0)
        {
            var r = MessageBox.Show(this,
                                    "Сформированный список не сохранён в файл. Закрыть окно без сохранения?",
                                    "Несохранённый список",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
            if (r != DialogResult.Yes) { e.Cancel = true; DialogResult = DialogResult.None; }
        }
    }
}

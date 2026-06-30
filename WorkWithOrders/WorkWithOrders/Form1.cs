using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WorkWithOrders
{
    public partial class Form1 : Form
    {
        // Полная таблица заказов (оригинал, не меняется)
        private DataTable _allOrders;
        // Текущий вид (после фильтрации)
        private DataTable _currentView;

        public Form1()
        {
            InitializeComponent();
        }

        // ──────────────────────────────────────────────────────────────────────
        // Загрузка формы
        // ──────────────────────────────────────────────────────────────────────
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _allOrders = DatabaseHelper.GetOrders();
                _currentView = _allOrders.Copy();

                // Заполняем ComboBox клиентов
                cmbClient.Items.Clear();
                cmbClient.Items.Add("(все)");
                foreach (DataRow row in _allOrders.Rows)
                {
                    string client = row["Заказчик"].ToString();
                    if (!cmbClient.Items.Contains(client))
                        cmbClient.Items.Add(client);
                }
                cmbClient.SelectedIndex = 0;

                // Заполняем ComboBox полей сортировки
                cmbSortField.Items.Clear();
                cmbSortField.Items.Add("Заказчик");
                cmbSortField.Items.Add("Дата заказа");
                cmbSortField.Items.Add("Сумма заказа");
                cmbSortField.SelectedIndex = 0;

                // Показываем данные
                BindGrid(_currentView);
                UpdateFooter(_currentView);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Привязка DataTable к DataGridView
        // ──────────────────────────────────────────────────────────────────────
        private void BindGrid(DataTable table)
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = table;

            // Форматирование столбца даты
            if (dgvOrders.Columns.Contains("Дата заказа"))
                dgvOrders.Columns["Дата заказа"].DefaultCellStyle.Format = "dd.MM.yyyy";

            // Форматирование суммы
            if (dgvOrders.Columns.Contains("Сумма заказа"))
                dgvOrders.Columns["Сумма заказа"].DefaultCellStyle.Format = "N2";

            // Сбрасываем подсветку при перепривязке
            ResetHighlight();
        }

        // ──────────────────────────────────────────────────────────────────────
        // Обновление нижней строки статистики
        // ──────────────────────────────────────────────────────────────────────
        private void UpdateFooter(DataTable table)
        {
            int count = table.Rows.Count;
            decimal total = 0;
            foreach (DataRow row in table.Rows)
                total += Convert.ToDecimal(row["Сумма заказа"]);

            lblTotal.Text = $"Всего заказов: {count}";
            lblSum.Text   = $"Общая сумма: {total:N2}";
        }

        // ──────────────────────────────────────────────────────────────────────
        // Кнопка «Фильтровать»
        // ──────────────────────────────────────────────────────────────────────
        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                string selected = cmbClient.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selected) || selected == "(все)")
                {
                    _currentView = _allOrders.Copy();
                }
                else
                {
                    DataRow[] filtered = _allOrders.Select(
                        $"Заказчик = '{selected.Replace("'", "''")}'");
                    _currentView = _allOrders.Clone();
                    foreach (DataRow r in filtered)
                        _currentView.ImportRow(r);
                }
                BindGrid(_currentView);
                UpdateFooter(_currentView);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Кнопка «Показать все» — снять фильтр
        // ──────────────────────────────────────────────────────────────────────
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                cmbClient.SelectedIndex = 0;
                _currentView = _allOrders.Copy();
                BindGrid(_currentView);
                UpdateFooter(_currentView);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Сортировка — срабатывает при изменении радиокнопки ИЛИ поля сортировки
        // ──────────────────────────────────────────────────────────────────────
        private void SortChanged(object sender, EventArgs e)
        {
            try
            {
                if (_currentView == null || cmbSortField.SelectedItem == null) return;

                string field = cmbSortField.SelectedItem.ToString();
                string direction = rbAscending.Checked ? "ASC" : "DESC";

                DataView dv = _currentView.DefaultView;
                dv.Sort = $"[{field}] {direction}";

                DataTable sorted = dv.ToTable();
                dgvOrders.DataSource = null;
                dgvOrders.DataSource = sorted;

                if (dgvOrders.Columns.Contains("Дата заказа"))
                    dgvOrders.Columns["Дата заказа"].DefaultCellStyle.Format = "dd.MM.yyyy";
                if (dgvOrders.Columns.Contains("Сумма заказа"))
                    dgvOrders.Columns["Сумма заказа"].DefaultCellStyle.Format = "N2";

                ResetHighlight();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сортировки:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Кнопка «Найти» — подсвечивает ячейки, содержащие строку поиска
        // ──────────────────────────────────────────────────────────────────────
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text.Trim();
                ResetHighlight();

                if (string.IsNullOrEmpty(search)) return;

                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        string cellValue = cell.Value?.ToString() ?? "";
                        if (cellValue.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            cell.Style.BackColor = Color.Yellow;
                            cell.Style.ForeColor = Color.Black;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Сброс подсветки поиска
        // ──────────────────────────────────────────────────────────────────────
        private void ResetHighlight()
        {
            foreach (DataGridViewRow row in dgvOrders.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.Empty;
                    cell.Style.ForeColor = Color.Empty;
                }
        }

        // Нажатие Enter в поле поиска = клик «Найти»
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnFind_Click(sender, e);
        }
    }
}

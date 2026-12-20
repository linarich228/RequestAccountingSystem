using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RequestAccountingSystem.Core;
using RequestAccountingSystem.RequestManagement;
using RequestAccountingSystem.Search;
using RequestAccountingSystem.UI;

namespace RequestAccountingSystem
{
    public partial class Form1 : Form, IRequestView
    {
        private readonly List<Request> items = new List<Request>();
        private readonly RequestService service;
        private readonly SearchService search;
        private readonly TextBox query = new TextBox { Width = 310 };
        private readonly ComboBox filter = StatusBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();
        private readonly string[] statuses = { "Новая", "В работе", "Завершена" };
        private int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            service = new RequestService(items);
            search = new SearchService(items);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = "Система учёта заявок";
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(850, 480);
            ClientSize = new Size(1050, 590);
            CenterToScreen();
            BackColor = Color.FromArgb(242, 246, 250);
            ForeColor = Color.FromArgb(28, 48, 73);
            Padding = new Padding(20);

            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++)
                page.RowStyles.Add(i == 2 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            Controls.Add(page);
            var heading = Caption("Журнал заявок");
            heading.Font = new Font(Font.FontFamily, 19, FontStyle.Bold);
            page.Controls.Add(heading, 0, 0);

            filter.Items.Add("Все статусы");
            filter.Items.AddRange(statuses);
            filter.SelectedIndex = 0;
            page.Controls.Add(Bar(Caption("Поиск"), query, Caption("Статус"), filter,
                ActionButton("Сбросить", ResetFilters)), 0, 1);

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = grid.AllowUserToResizeRows = false;
            grid.MultiSelect = grid.RowHeadersVisible = grid.EnableHeadersVisualStyles = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BackColor;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ForeColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 44;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 4, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = ForeColor;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            grid.Columns.Add("Id", "№");
            grid.Columns.Add("Title", "Заявка");
            grid.Columns.Add("Description", "Описание");
            grid.Columns.Add("Status", "Статус");
            grid.Columns[0].Width = 72;
            grid.Columns[3].Width = 155;
            grid.Columns[1].AutoSizeMode = grid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[1].FillWeight = 40;
            grid.Columns[2].FillWeight = 60;
            grid.CellDoubleClick += (s, a) => { if (a.RowIndex >= 0) EditSelected(); };
            page.Controls.Add(grid, 0, 2);
            summary.AutoSize = true;
            summary.Margin = new Padding(4, 10, 4, 6);
            page.Controls.Add(summary, 0, 3);
            page.Controls.Add(Bar(ActionButton("+ Добавить", OpenRequestForm, true),
                ActionButton("Изменить", EditSelected), ActionButton("Удалить", RemoveSelected)), 0, 4);

            query.TextChanged += (s, a) => RefreshList();
            filter.SelectedIndexChanged += (s, a) => RefreshList();
            // Учебные данные существуют только в памяти текущего сеанса.
            Add("Настройка принтера", "Подключить принтер в кабинете 204", RequestStatus.New);
            Add("Доступ к общей папке", "Проверить права отдела продаж", RequestStatus.InProgress);
            Add("Замена клавиатуры", "Рабочее место 12", RequestStatus.Completed);
            Add("Нет подключения к сети", "Проверить кабель в кабинете 310", RequestStatus.InProgress);
            Add("Установка программы", "Установить редактор PDF", RequestStatus.New);
            RefreshList();
        }

        private static ComboBox StatusBox()
        {
            return new ComboBox { Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
        }

        private static Label Caption(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(3, 7, 6, 7) };
        }

        private static FlowLayoutPanel Bar(params Control[] controls)
        {
            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 3, 0, 5) };
            panel.Controls.AddRange(controls);
            return panel;
        }

        private static Button ActionButton(string text, Action action, bool primary = false)
        {
            var button = new Button { Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat,
                Padding = new Padding(10, 3, 10, 3), Cursor = Cursors.Hand,
                BackColor = primary ? Color.FromArgb(29, 86, 185) : Color.White,
                ForeColor = primary ? Color.White : Color.FromArgb(28, 48, 73) };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => action();
            return button;
        }

        private void Add(string title, string description, RequestStatus status)
        {
            service.CreateRequest(new Request { Id = nextId++, Title = title, Description = description, Status = status });
        }

        private void ResetFilters()
        {
            query.Clear();
            filter.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            var result = search.SearchRequests(query.Text);
            if (filter.SelectedIndex > 0)
                result = result.Intersect(search.FilterByStatus((RequestStatus)(filter.SelectedIndex - 1))).ToList();
            ShowRequests(result);
        }

        public void ShowRequests(List<Request> requests)
        {
            grid.Rows.Clear();
            foreach (var r in requests)
            {
                int row = grid.Rows.Add(r.Id, r.Title, r.Description, statuses[(int)r.Status]);
                grid.Rows[row].Tag = r;
                grid.Rows[row].Cells[3].Style.ForeColor = r.Status == RequestStatus.Completed ?
                    Color.SeaGreen : r.Status == RequestStatus.InProgress ? Color.DarkGoldenrod : Color.RoyalBlue;
            }
            summary.Text = (requests.Count == 0 ? "Заявки не найдены" : "Показано " + requests.Count + " из " + items.Count)
                + "     •     Учебные данные сохраняются только до закрытия окна";
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void OpenRequestForm() { Edit(null); }

        private Request SelectedRequest()
        {
            var item = grid.CurrentRow?.Tag as Request;
            if (item == null) ShowMessage("Выберите заявку в таблице.");
            return item;
        }

        private void EditSelected()
        {
            var item = SelectedRequest();
            if (item != null) Edit(item);
        }

        private void RemoveSelected()
        {
            var item = SelectedRequest();
            if (item == null) return;
            if (MessageBox.Show(this, "Удалить заявку «" + item.Title + "»?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            service.DeleteRequest(item.Id);
            RefreshList();
        }

        private void Edit(Request item)
        {
            using (var dialog = new Form { Text = item == null ? "Новая заявка" : "Заявка № " + item.Id,
                Font = this.Font, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false, MaximizeBox = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(14), BackColor = BackColor })
            {
                var layout = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.TopDown, WrapContents = false };
                var title = new TextBox { Width = 440, Text = item?.Title ?? "", MaxLength = 150 };
                var description = new TextBox { Width = 440, Height = 110, Multiline = true,
                    ScrollBars = ScrollBars.Vertical, Text = item?.Description ?? "" };
                var status = StatusBox();
                status.Items.AddRange(statuses);
                status.SelectedIndex = (int)(item?.Status ?? RequestStatus.New);
                var save = ActionButton("Сохранить", () =>
                {
                    if (string.IsNullOrWhiteSpace(title.Text))
                    {
                        MessageBox.Show(dialog, "Введите название заявки.");
                        title.Focus();
                        return;
                    }
                    var state = (RequestStatus)status.SelectedIndex;
                    if (item == null) Add(title.Text.Trim(), description.Text.Trim(), state);
                    else service.UpdateRequest(new Request { Id = item.Id, Title = title.Text.Trim(),
                        Description = description.Text.Trim(), Status = state });
                    dialog.DialogResult = DialogResult.OK;
                }, true);
                var cancel = ActionButton("Отмена", () => dialog.DialogResult = DialogResult.Cancel);
                var buttons = Bar(save, cancel);
                buttons.Dock = DockStyle.None;
                buttons.WrapContents = false;
                layout.Controls.AddRange(new Control[] { Caption("Название"), title, Caption("Описание"), description,
                    Caption("Статус"), status, buttons });
                dialog.Controls.Add(layout);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                ResetFilters();
                RefreshList();
                int id = item == null ? nextId - 1 : item.Id;
                foreach (DataGridViewRow row in grid.Rows)
                    if (((Request)row.Tag).Id == id) grid.CurrentCell = row.Cells[1];
            }
        }
    }
}

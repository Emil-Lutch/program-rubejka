using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rubejka_proga
{
    public partial class Rubejka : Form
    {
        private List<Train> _trains = new List<Train>();

        public MainForm()
        {
            InitializeComponent();

            // Привязка событий (элементы уже созданы в дизайнере)
            dgvTrains.SelectionChanged += DgvTrains_SelectionChanged;
            btnLoad.Click += BtnLoad_Click;
            btnSave.Click += BtnSave_Click;
            btnAddTrain.Click += BtnAddTrain_Click;
            btnAddCarriage.Click += BtnAddCarriage_Click;
            btnUpgrade.Click += BtnUpgrade_Click;
            btnDeleteCarriage.Click += BtnDeleteCarriage_Click;
            btnQuery1.Click += BtnQuery1_Click;
            btnQuery2.Click += BtnQuery2_Click;
            btnQuery3.Click += BtnQuery3_Click;

            LoadData();
            RefreshTrainsGrid();
        }

        // ---------- Работа с данными ----------

        private void LoadData()
        {
            try
            {
                _trains = DataStorage.Load();
                lblStatus.Text = $"Загружено поездов: {_trains.Count} из {DataStorage.GetFilePath()}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _trains = new List<Train>();
                lblStatus.Text = "Ошибка загрузки данных";
            }
        }

        private void SaveData()
        {
            try
            {
                DataStorage.Save(_trains);
                lblStatus.Text = $"Сохранено: {_trains.Count} поездов → {DataStorage.GetFilePath()}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка сохранения данных";
            }
        }

        private void RefreshTrainsGrid()
        {
            dgvTrains.Rows.Clear();
            foreach (var t in _trains)
            {
                dgvTrains.Rows.Add(t.TrainNumber, t.Name, t.Carriages.Count, t.TotalSeats);
            }
            if (dgvTrains.Rows.Count > 0)
                dgvTrains.Rows[0].Selected = true;
            else
                dgvCarriages.Rows.Clear();

            RefreshCarriagesGrid();
        }

        private void RefreshCarriagesGrid()
        {
            dgvCarriages.Rows.Clear();
            var train = GetSelectedTrain();
            if (train == null) return;

            foreach (var c in train.Carriages)
            {
                dgvCarriages.Rows.Add(c.Type, c.SeatCount, c.CarriageNumber, c.Class);
            }
        }

        private Train GetSelectedTrain()
        {
            if (dgvTrains.CurrentRow == null) return null;
            int idx = dgvTrains.CurrentRow.Index;
            if (idx < 0 || idx >= _trains.Count) return null;
            return _trains[idx];
        }

        private Carriage GetSelectedCarriage()
        {
            var train = GetSelectedTrain();
            if (train == null || dgvCarriages.CurrentRow == null) return null;
            int idx = dgvCarriages.CurrentRow.Index;
            if (idx < 0 || idx >= train.Carriages.Count) return null;
            return train.Carriages[idx];
        }

        // ---------- Обработчики кнопок ----------

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
            RefreshTrainsGrid();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void BtnAddTrain_Click(object sender, EventArgs e)
        {
            using (var dlg = new TrainDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _trains.Add(new Train(dlg.TrainNumber, dlg.TrainName));
                    RefreshTrainsGrid();
                }
            }
        }

        private void BtnAddCarriage_Click(object sender, EventArgs e)
        {
            var train = GetSelectedTrain();
            if (train == null)
            {
                MessageBox.Show(this, "Выберите поезд.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new CarriageDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    train.AddCarriage(dlg.Carriage);
                    RefreshTrainsGrid();
                }
            }
        }

        private void BtnUpgrade_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCarriage();
            if (c == null)
            {
                MessageBox.Show(this, "Выберите вагон.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            c.Upgrade();
            RefreshCarriagesGrid();
        }

        private void BtnDeleteCarriage_Click(object sender, EventArgs e)
        {
            var train = GetSelectedTrain();
            var c = GetSelectedCarriage();
            if (train == null || c == null)
            {
                MessageBox.Show(this, "Выберите вагон.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            train.Carriages.Remove(c);
            RefreshTrainsGrid();
        }

        private void DgvTrains_SelectionChanged(object sender, EventArgs e)
        {
            RefreshCarriagesGrid();
        }

        // ---------- Запросы LINQ ----------

        // 6.1 Список вагонов с указанным количеством мест
        private void BtnQuery1_Click(object sender, EventArgs e)
        {
            string input = Prompt.Show("Введите количество мест:", "Запрос 1", "54");
            if (input == null) return;

            int seats;
            if (!int.TryParse(input, out seats))
            {
                MessageBox.Show(this, "Некорректное число.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _trains
                .SelectMany(t => t.Carriages.Select(c => new { Train = t, Carriage = c }))
                .Where(x => x.Carriage.SeatCount == seats)
                .Select(x => $"Поезд №{x.Train.TrainNumber}: {x.Carriage}")
                .ToList();

            ShowResult($"Вагоны с {seats} мест (найдено: {result.Count})",
                result.Count > 0 ? string.Join(Environment.NewLine, result) : "Не найдено.");
        }

        // 6.2 Список поездов, отсортированных по общему количеству мест
        private void BtnQuery2_Click(object sender, EventArgs e)
        {
            var result = _trains
                .OrderByDescending(t => t.TotalSeats)
                .Select(t => $"Поезд №{t.TrainNumber} \"{t.Name}\" — всего мест: {t.TotalSeats}")
                .ToList();

            ShowResult("Поезда по общему количеству мест (по убыванию)",
                result.Count > 0 ? string.Join(Environment.NewLine, result) : "Нет поездов.");
        }

        // 6.3 Количество вагонов в поезде, сгруппированное по классам обслуживания
        private void BtnQuery3_Click(object sender, EventArgs e)
        {
            var train = GetSelectedTrain();
            if (train == null)
            {
                MessageBox.Show(this, "Выберите поезд.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var groups = train.Carriages
                .GroupBy(c => c.Class)
                .OrderBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()} ваг.");

            ShowResult($"Поезд №{train.TrainNumber} — вагоны по классам",
                string.Join(Environment.NewLine, groups));
        }

        private void ShowResult(string title, string text)
        {
            using (var f = new Form())
            {
                f.Text = title;
                f.Width = 600;
                f.Height = 400;
                f.StartPosition = FormStartPosition.CenterParent;

                var tb = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new System.Drawing.Font("Consolas", 10),
                    Text = text
                };
                f.Controls.Add(tb);
                f.ShowDialog(this);
            }
        }
    }
}

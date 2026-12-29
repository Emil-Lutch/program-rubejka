using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace rubejka_proga
{
    internal class CarriageDialog : Rubejka
    {
        public Carriage Carriage { get; private set; }

        private ComboBox cbType, cbClass;
        private NumericUpDown nudSeats, nudNumber;

        public CarriageDialog()
        {
            Text = "Новый вагон";
            Width = 360;
            Height = 260;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = MaximizeBox = false;

            int y = 15;

            var lbl1 = new Label { Text = "Тип:", Left = 10, Top = y, Width = 90 };
            cbType = new ComboBox
            {
                Left = 110,
                Top = y - 3,
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbType.Items.AddRange(Enum.GetNames(typeof(CarriageType)));
            cbType.SelectedIndex = 0;
            y += 35;

            var lbl2 = new Label { Text = "Мест:", Left = 10, Top = y, Width = 90 };
            nudSeats = new NumericUpDown { Left = 110, Top = y - 3, Width = 220, Minimum = 1, Maximum = 200, Value = 54 };
            y += 35;

            var lbl3 = new Label { Text = "Номер:", Left = 10, Top = y, Width = 90 };
            nudNumber = new NumericUpDown { Left = 110, Top = y - 3, Width = 220, Minimum = 1, Maximum = 999, Value = 1 };
            y += 35;

            var lbl4 = new Label { Text = "Класс:", Left = 10, Top = y, Width = 90 };
            cbClass = new ComboBox
            {
                Left = 110,
                Top = y - 3,
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbClass.Items.AddRange(Enum.GetNames(typeof(ServiceClass)));
            cbClass.SelectedIndex = 0;
            y += 45;

            var btnOk = new Button { Text = "OK", Left = 110, Top = y, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Отмена", Left = 215, Top = y, DialogResult = DialogResult.Cancel };

            Controls.AddRange(new Control[]
            {
                lbl1, cbType, lbl2, nudSeats, lbl3, nudNumber, lbl4, cbClass, btnOk, btnCancel
            });
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            btnOk.Click += (s, e) =>
            {
                Carriage = new Carriage(
                    (CarriageType)Enum.Parse(typeof(CarriageType), cbType.SelectedItem.ToString()),
                    (int)nudSeats.Value,
                    (int)nudNumber.Value,
                    (ServiceClass)Enum.Parse(typeof(ServiceClass), cbClass.SelectedItem.ToString())
                );
            };
        }
    }
}

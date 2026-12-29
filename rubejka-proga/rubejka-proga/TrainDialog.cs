using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rubejka_proga
{
    internal class TrainDialog : Rubejka
    {
        public int TrainNumber { get; private set; }
        public string TrainName { get; private set; }

        private NumericUpDown nudNumber;
        private TextBox tbName;

        public TrainDialog()
        {
            Text = "Новый поезд";
            Width = 320;
            Height = 160;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = MaximizeBox = false;

            var lbl1 = new Label { Text = "Номер:", Left = 10, Top = 15, Width = 80 };
            nudNumber = new NumericUpDown { Left = 100, Top = 12, Width = 180, Minimum = 1, Maximum = 9999, Value = 123 };

            var lbl2 = new Label { Text = "Название:", Left = 10, Top = 45, Width = 80 };
            tbName = new TextBox { Left = 100, Top = 42, Width = 180, Text = "Стрела" };

            var btnOk = new Button { Text = "OK", Left = 100, Top = 80, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Отмена", Left = 205, Top = 80, DialogResult = DialogResult.Cancel };

            Controls.AddRange(new Control[] { lbl1, nudNumber, lbl2, tbName, btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            btnOk.Click += (s, e) =>
            {
                TrainNumber = (int)nudNumber.Value;
                TrainName = tbName.Text.Trim();
            };
        }
    }
}

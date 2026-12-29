namespace rubejka_proga
{
    partial class Rubejka
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnQuery2 = new System.Windows.Forms.Button();
            this.btnDeleteCarriage = new System.Windows.Forms.Button();
            this.btnAddTrain = new System.Windows.Forms.Button();
            this.btnAddCarriage = new System.Windows.Forms.Button();
            this.btnQuery3 = new System.Windows.Forms.Button();
            this.btnQuery1 = new System.Windows.Forms.Button();
            this.btnUpgrade = new System.Windows.Forms.Button();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(136, 367);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(55, 367);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnQuery2
            // 
            this.btnQuery2.Location = new System.Drawing.Point(486, 328);
            this.btnQuery2.Name = "btnQuery2";
            this.btnQuery2.Size = new System.Drawing.Size(193, 23);
            this.btnQuery2.TabIndex = 2;
            this.btnQuery2.Text = "Запрос 2: Поезда по общему числу мест";
            this.btnQuery2.UseVisualStyleBackColor = true;
            // 
            // btnDeleteCarriage
            // 
            this.btnDeleteCarriage.Location = new System.Drawing.Point(35, 140);
            this.btnDeleteCarriage.Name = "btnDeleteCarriage";
            this.btnDeleteCarriage.Size = new System.Drawing.Size(110, 23);
            this.btnDeleteCarriage.TabIndex = 3;
            this.btnDeleteCarriage.Text = "Удалить вагон";
            this.btnDeleteCarriage.UseVisualStyleBackColor = true;
            // 
            // btnAddTrain
            // 
            this.btnAddTrain.Location = new System.Drawing.Point(35, 12);
            this.btnAddTrain.Name = "btnAddTrain";
            this.btnAddTrain.Size = new System.Drawing.Size(110, 23);
            this.btnAddTrain.TabIndex = 4;
            this.btnAddTrain.Text = "Добавить поезд";
            this.btnAddTrain.UseVisualStyleBackColor = true;
            // 
            // btnAddCarriage
            // 
            this.btnAddCarriage.Location = new System.Drawing.Point(35, 55);
            this.btnAddCarriage.Name = "btnAddCarriage";
            this.btnAddCarriage.Size = new System.Drawing.Size(110, 23);
            this.btnAddCarriage.TabIndex = 5;
            this.btnAddCarriage.Text = "Добавить вагон";
            this.btnAddCarriage.UseVisualStyleBackColor = true;
            // 
            // btnQuery3
            // 
            this.btnQuery3.Location = new System.Drawing.Point(486, 367);
            this.btnQuery3.Name = "btnQuery3";
            this.btnQuery3.Size = new System.Drawing.Size(193, 23);
            this.btnQuery3.TabIndex = 6;
            this.btnQuery3.Text = "Запрос 3: Вагоны по классам";
            this.btnQuery3.UseVisualStyleBackColor = true;
            // 
            // btnQuery1
            // 
            this.btnQuery1.Location = new System.Drawing.Point(486, 289);
            this.btnQuery1.Name = "btnQuery1";
            this.btnQuery1.Size = new System.Drawing.Size(193, 23);
            this.btnQuery1.TabIndex = 7;
            this.btnQuery1.Text = "Запрос 1: Вагоны с заданным числом мест";
            this.btnQuery1.UseVisualStyleBackColor = true;
            // 
            // btnUpgrade
            // 
            this.btnUpgrade.Location = new System.Drawing.Point(35, 100);
            this.btnUpgrade.Name = "btnUpgrade";
            this.btnUpgrade.Size = new System.Drawing.Size(110, 23);
            this.btnUpgrade.TabIndex = 8;
            this.btnUpgrade.Text = "Улучшить вагон";
            this.btnUpgrade.UseVisualStyleBackColor = true;
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer.Size = new System.Drawing.Size(800, 450);
            this.splitContainer.SplitterDistance = 421;
            this.splitContainer.TabIndex = 9;
            // 
            // Rubejka
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.btnUpgrade);
            this.Controls.Add(this.btnQuery1);
            this.Controls.Add(this.btnQuery3);
            this.Controls.Add(this.btnAddCarriage);
            this.Controls.Add(this.btnAddTrain);
            this.Controls.Add(this.btnDeleteCarriage);
            this.Controls.Add(this.btnQuery2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Name = "Rubejka";
            this.Text = "Rubejka";
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnQuery2;
        private System.Windows.Forms.Button btnDeleteCarriage;
        private System.Windows.Forms.Button btnAddTrain;
        private System.Windows.Forms.Button btnAddCarriage;
        private System.Windows.Forms.Button btnQuery3;
        private System.Windows.Forms.Button btnQuery1;
        private System.Windows.Forms.Button btnUpgrade;
        private System.Windows.Forms.SplitContainer splitContainer;
    }
}


namespace Azs.Client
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
            dataGridViewSales = new DataGridView();
            txtPumpId = new TextBox();
            txtCardId = new TextBox();
            txtLiters = new TextBox();
            txtAmount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtFilterPump = new TextBox();
            txtFilterCard = new TextBox();
            label5 = new Label();
            label6 = new Label();
            btnFilter = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSales).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewSales
            // 
            dataGridViewSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSales.Location = new Point(30, 233);
            dataGridViewSales.Name = "dataGridViewSales";
            dataGridViewSales.Size = new Size(755, 262);
            dataGridViewSales.TabIndex = 0;
            // 
            // txtPumpId
            // 
            txtPumpId.Location = new Point(66, 177);
            txtPumpId.Name = "txtPumpId";
            txtPumpId.Size = new Size(100, 23);
            txtPumpId.TabIndex = 1;
            // 
            // txtCardId
            // 
            txtCardId.Location = new Point(197, 177);
            txtCardId.Name = "txtCardId";
            txtCardId.Size = new Size(100, 23);
            txtCardId.TabIndex = 2;
            // 
            // txtLiters
            // 
            txtLiters.Location = new Point(313, 177);
            txtLiters.Name = "txtLiters";
            txtLiters.Size = new Size(100, 23);
            txtLiters.TabIndex = 3;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(429, 177);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 149);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 5;
            label1.Text = "Номер колонки";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(207, 149);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 6;
            label2.Text = "Карта АЗС";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(321, 151);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 7;
            label3.Text = "Литры";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(456, 149);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 8;
            label4.Text = "Сумма";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(555, 120);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(555, 151);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Изменить";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(555, 180);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtFilterPump
            // 
            txtFilterPump.Location = new Point(76, 86);
            txtFilterPump.Name = "txtFilterPump";
            txtFilterPump.Size = new Size(100, 23);
            txtFilterPump.TabIndex = 12;
            // 
            // txtFilterCard
            // 
            txtFilterCard.Location = new Point(245, 86);
            txtFilterCard.Name = "txtFilterCard";
            txtFilterCard.Size = new Size(100, 23);
            txtFilterCard.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(77, 56);
            label5.Name = "label5";
            label5.Size = new Size(89, 15);
            label5.TabIndex = 14;
            label5.Text = "Фильтр по ТРК";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(245, 56);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 15;
            label6.Text = "Фильтр по карте";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(391, 86);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 16;
            btnFilter.Text = "Поиск";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 525);
            Controls.Add(btnFilter);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtFilterCard);
            Controls.Add(txtFilterPump);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAmount);
            Controls.Add(txtLiters);
            Controls.Add(txtCardId);
            Controls.Add(txtPumpId);
            Controls.Add(dataGridViewSales);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewSales;
        private TextBox txtPumpId;
        private TextBox txtCardId;
        private TextBox txtLiters;
        private TextBox txtAmount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAdd;
        private Button btnDelete;
        private TextBox txtFilterPump;
        private TextBox txtFilterCard;
        private Label label5;
        private Label label6;
        private Button btnFilter;
        public Button btnUpdate;
    }
}

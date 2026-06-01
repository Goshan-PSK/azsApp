using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows.Forms;
using Azs.Shared;

namespace Azs.Client
{
    public partial class Form1 : Form
    {
        private readonly NetworkClient _client = new NetworkClient();
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public WorkShift CurrentShift { get; set; }


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                Application.Exit();
                return;
            }
            CurrentShift = loginForm.AuthenticatedShift;
            this.Text = $"АЗС Оператор: {CurrentShift.EmployeeName} (Смена #{CurrentShift.Id})";
            RefreshGrid(null, null);
        }

        private void RefreshGrid(int? pumpId, int? cardId)
        {
            var filterArgs = new Dictionary<string, int?>();
            if (pumpId.HasValue) filterArgs["PumpId"] = pumpId;
            if (cardId.HasValue) filterArgs["CardId"] = cardId;

            var response = _client.Send("GET_SALES_FILTER", filterArgs);
            if (response.Command == "RESPONSE_SUCCESS")
            {
                var sales = JsonSerializer.Deserialize<List<Sale>>(response.Payload);
                dataGridViewSales.DataSource = sales;
            }
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewSales.CurrentRow == null) return;
            var selectedSale = (Sale)dataGridViewSales.CurrentRow.DataBoundItem;

            selectedSale.PumpId = int.Parse(txtPumpId.Text);
            selectedSale.CardId = string.IsNullOrWhiteSpace(txtCardId.Text) ? null : int.Parse(txtCardId.Text);
            selectedSale.LitersSold = decimal.Parse(txtLiters.Text);
            selectedSale.TotalAmount = decimal.Parse(txtAmount.Text);

            var res = _client.Send("UPDATE_SALE", selectedSale);
            MessageBox.Show(res.Payload);
            RefreshGrid(null, null);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSales.CurrentRow == null) return;
            var selectedSale = (Sale)dataGridViewSales.CurrentRow.DataBoundItem;

            var res = _client.Send("DELETE_SALE", selectedSale.Id);
            MessageBox.Show(res.Payload);
            RefreshGrid(null, null);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            int? pump = string.IsNullOrWhiteSpace(txtFilterPump.Text) ? null : int.Parse(txtFilterPump.Text);
            int? card = string.IsNullOrWhiteSpace(txtFilterCard.Text) ? null : int.Parse(txtFilterCard.Text);
            RefreshGrid(pump, card);
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            // Защита: проверяем, что обязательные поля заполнены
            if (string.IsNullOrWhiteSpace(txtPumpId.Text) ||
                string.IsNullOrWhiteSpace(txtLiters.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля: Номер колонки, Литры и Сумма!",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sale = new Sale
                {
                    PumpId = int.Parse(txtPumpId.Text),
                    ShiftId = CurrentShift.Id,
                    CardId = string.IsNullOrWhiteSpace(txtCardId.Text) ? null : int.Parse(txtCardId.Text),
                    LitersSold = decimal.Parse(txtLiters.Text),
                    TotalAmount = decimal.Parse(txtAmount.Text),
                    SaleDate = DateTime.Now
                };

                var res = _client.Send("ADD_SALE", sale);
                MessageBox.Show(res.Payload, "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка ввода числовых данных: {ex.Message}. Проверьте, что в полях ввода указаны только цифры!",
                                "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

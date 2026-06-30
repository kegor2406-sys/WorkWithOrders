namespace WorkWithOrders
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpFilter       = new System.Windows.Forms.GroupBox();
            this.lblClient       = new System.Windows.Forms.Label();
            this.cmbClient       = new System.Windows.Forms.ComboBox();
            this.btnFilter       = new System.Windows.Forms.Button();
            this.btnShowAll      = new System.Windows.Forms.Button();
            this.lblSearch       = new System.Windows.Forms.Label();
            this.txtSearch       = new System.Windows.Forms.TextBox();
            this.btnFind         = new System.Windows.Forms.Button();
            this.grpSort         = new System.Windows.Forms.GroupBox();
            this.lblSortField    = new System.Windows.Forms.Label();
            this.cmbSortField    = new System.Windows.Forms.ComboBox();
            this.rbAscending     = new System.Windows.Forms.RadioButton();
            this.rbDescending    = new System.Windows.Forms.RadioButton();
            this.dgvOrders       = new System.Windows.Forms.DataGridView();
            this.lblTotal        = new System.Windows.Forms.Label();
            this.lblSum          = new System.Windows.Forms.Label();
            this.grpFilter.SuspendLayout();
            this.grpSort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // ── grpFilter ─────────────────────────────────────────────────────
            this.grpFilter.Controls.Add(this.lblClient);
            this.grpFilter.Controls.Add(this.cmbClient);
            this.grpFilter.Controls.Add(this.btnFilter);
            this.grpFilter.Controls.Add(this.btnShowAll);
            this.grpFilter.Controls.Add(this.lblSearch);
            this.grpFilter.Controls.Add(this.txtSearch);
            this.grpFilter.Controls.Add(this.btnFind);
            this.grpFilter.Location  = new System.Drawing.Point(12, 12);
            this.grpFilter.Name      = "grpFilter";
            this.grpFilter.Size      = new System.Drawing.Size(530, 80);
            this.grpFilter.TabIndex  = 0;
            this.grpFilter.TabStop   = false;
            this.grpFilter.Text      = "Работа с заказами";

            // lblClient
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(8, 22);
            this.lblClient.Text     = "Выберите заказчика:";

            // cmbClient
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Location      = new System.Drawing.Point(130, 19);
            this.cmbClient.Size          = new System.Drawing.Size(150, 21);
            this.cmbClient.Name          = "cmbClient";

            // btnFilter
            this.btnFilter.Location  = new System.Drawing.Point(285, 18);
            this.btnFilter.Size      = new System.Drawing.Size(90, 23);
            this.btnFilter.Text      = "Фильтровать";
            this.btnFilter.Name      = "btnFilter";
            this.btnFilter.Click    += new System.EventHandler(this.btnFilter_Click);

            // btnShowAll
            this.btnShowAll.Location  = new System.Drawing.Point(380, 18);
            this.btnShowAll.Size      = new System.Drawing.Size(90, 23);
            this.btnShowAll.Text      = "Показать все";
            this.btnShowAll.Name      = "btnShowAll";
            this.btnShowAll.Click    += new System.EventHandler(this.btnShowAll_Click);

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(8, 50);
            this.lblSearch.Text     = "Введите строку поиска:";

            // txtSearch
            this.txtSearch.Location  = new System.Drawing.Point(130, 47);
            this.txtSearch.Size      = new System.Drawing.Size(150, 20);
            this.txtSearch.Name      = "txtSearch";
            this.txtSearch.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

            // btnFind
            this.btnFind.Location  = new System.Drawing.Point(285, 46);
            this.btnFind.Size      = new System.Drawing.Size(90, 23);
            this.btnFind.Text      = "Найти";
            this.btnFind.Name      = "btnFind";
            this.btnFind.Click    += new System.EventHandler(this.btnFind_Click);

            // ── grpSort ───────────────────────────────────────────────────────
            this.grpSort.Controls.Add(this.lblSortField);
            this.grpSort.Controls.Add(this.cmbSortField);
            this.grpSort.Controls.Add(this.rbAscending);
            this.grpSort.Controls.Add(this.rbDescending);
            this.grpSort.Location  = new System.Drawing.Point(548, 12);
            this.grpSort.Name      = "grpSort";
            this.grpSort.Size      = new System.Drawing.Size(224, 80);
            this.grpSort.TabIndex  = 1;
            this.grpSort.TabStop   = false;
            this.grpSort.Text      = "Выберите поле для сортировки";

            // lblSortField
            this.lblSortField.AutoSize = true;
            this.lblSortField.Location = new System.Drawing.Point(6, 22);
            this.lblSortField.Text     = "Заказчик:";

            // cmbSortField
            this.cmbSortField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortField.Location      = new System.Drawing.Point(6, 38);
            this.cmbSortField.Size          = new System.Drawing.Size(110, 21);
            this.cmbSortField.Name          = "cmbSortField";
            this.cmbSortField.SelectedIndexChanged += new System.EventHandler(this.SortChanged);

            // rbAscending
            this.rbAscending.AutoSize = true;
            this.rbAscending.Checked  = true;
            this.rbAscending.Location = new System.Drawing.Point(120, 20);
            this.rbAscending.Name     = "rbAscending";
            this.rbAscending.Text     = "По возрастанию";
            this.rbAscending.CheckedChanged += new System.EventHandler(this.SortChanged);

            // rbDescending
            this.rbDescending.AutoSize = true;
            this.rbDescending.Location = new System.Drawing.Point(120, 46);
            this.rbDescending.Name     = "rbDescending";
            this.rbDescending.Text     = "По убыванию";

            // ── dgvOrders ─────────────────────────────────────────────────────
            this.dgvOrders.AllowUserToAddRows    = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.ReadOnly              = true;
            this.dgvOrders.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location              = new System.Drawing.Point(12, 100);
            this.dgvOrders.Name                  = "dgvOrders";
            this.dgvOrders.Size                  = new System.Drawing.Size(760, 300);
            this.dgvOrders.TabIndex              = 2;
            this.dgvOrders.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.BorderStyle           = System.Windows.Forms.BorderStyle.Fixed3D;

            // ── Footer labels ─────────────────────────────────────────────────
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(12, 408);
            this.lblTotal.Name     = "lblTotal";
            this.lblTotal.Text     = "Всего заказов: 0";
            this.lblTotal.Font     = new System.Drawing.Font("Microsoft Sans Serif", 9f,
                                        System.Drawing.FontStyle.Bold);

            this.lblSum.AutoSize = true;
            this.lblSum.Location = new System.Drawing.Point(12, 428);
            this.lblSum.Name     = "lblSum";
            this.lblSum.Text     = "Общая сумма: 0,00";
            this.lblSum.Font     = new System.Drawing.Font("Microsoft Sans Serif", 9f,
                                        System.Drawing.FontStyle.Bold);

            // ── Form1 ─────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpSort);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblSum);
            this.Name          = "Form1";
            this.Text          = "Работа с заказами";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load         += new System.EventHandler(this.Form1_Load);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpSort.ResumeLayout(false);
            this.grpSort.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox  grpFilter;
        private System.Windows.Forms.Label     lblClient;
        private System.Windows.Forms.ComboBox  cmbClient;
        private System.Windows.Forms.Button    btnFilter;
        private System.Windows.Forms.Button    btnShowAll;
        private System.Windows.Forms.Label     lblSearch;
        private System.Windows.Forms.TextBox   txtSearch;
        private System.Windows.Forms.Button    btnFind;
        private System.Windows.Forms.GroupBox  grpSort;
        private System.Windows.Forms.Label     lblSortField;
        private System.Windows.Forms.ComboBox  cmbSortField;
        private System.Windows.Forms.RadioButton rbAscending;
        private System.Windows.Forms.RadioButton rbDescending;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Label     lblTotal;
        private System.Windows.Forms.Label     lblSum;
    }
}

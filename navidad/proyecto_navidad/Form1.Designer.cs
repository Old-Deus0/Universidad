namespace proyecto_navidad
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.navidadDBDataSet1 = new proyecto_navidad.NavidadDBDataSet();
            this.navidadDBDataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panelCompra = new System.Windows.Forms.Panel();
            this.dtfecha = new System.Windows.Forms.DateTimePicker();
            this.lbtotal = new System.Windows.Forms.TextBox();
            this.txtcantidad = new System.Windows.Forms.TextBox();
            this.txtcosto = new System.Windows.Forms.TextBox();
            this.fechaLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.cantidadLabel = new System.Windows.Forms.Label();
            this.costoLabel = new System.Windows.Forms.Label();
            this.articuloLabel = new System.Windows.Forms.Label();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.compraBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.compraTableAdapter = new proyecto_navidad.NavidadDBDataSetTableAdapters.compraTableAdapter();
            this.cbarticulo = new System.Windows.Forms.ComboBox();
            this.fechaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.articuloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Save = new System.Windows.Forms.Button();
            this.btnmodificar = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.navidadDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.navidadDBDataSet1BindingSource)).BeginInit();
            this.panelCompra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compraBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // navidadDBDataSet1
            // 
            this.navidadDBDataSet1.DataSetName = "NavidadDBDataSet";
            this.navidadDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // navidadDBDataSet1BindingSource
            // 
            this.navidadDBDataSet1BindingSource.DataSource = this.navidadDBDataSet1;
            this.navidadDBDataSet1BindingSource.Position = 0;
            // 
            // panelCompra
            // 
            this.panelCompra.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.panelCompra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCompra.Controls.Add(this.btnexit);
            this.panelCompra.Controls.Add(this.btnBuscar);
            this.panelCompra.Controls.Add(this.btnDelete);
            this.panelCompra.Controls.Add(this.btnmodificar);
            this.panelCompra.Controls.Add(this.Save);
            this.panelCompra.Controls.Add(this.cbarticulo);
            this.panelCompra.Controls.Add(this.dtfecha);
            this.panelCompra.Controls.Add(this.lbtotal);
            this.panelCompra.Controls.Add(this.txtcantidad);
            this.panelCompra.Controls.Add(this.txtcosto);
            this.panelCompra.Controls.Add(this.fechaLabel);
            this.panelCompra.Controls.Add(this.totalLabel);
            this.panelCompra.Controls.Add(this.cantidadLabel);
            this.panelCompra.Controls.Add(this.costoLabel);
            this.panelCompra.Controls.Add(this.articuloLabel);
            this.panelCompra.Controls.Add(this.tituloLabel);
            this.panelCompra.Location = new System.Drawing.Point(12, 12);
            this.panelCompra.Name = "panelCompra";
            this.panelCompra.Size = new System.Drawing.Size(760, 205);
            this.panelCompra.TabIndex = 1;
            // 
            // dtfecha
            // 
            this.dtfecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfecha.Location = new System.Drawing.Point(130, 170);
            this.dtfecha.Name = "dtfecha";
            this.dtfecha.Size = new System.Drawing.Size(180, 22);
            this.dtfecha.TabIndex = 0;
            // 
            // lbtotal
            // 
            this.lbtotal.Location = new System.Drawing.Point(130, 140);
            this.lbtotal.Name = "lbtotal";
            this.lbtotal.ReadOnly = true;
            this.lbtotal.Size = new System.Drawing.Size(180, 22);
            this.lbtotal.TabIndex = 1;
            // 
            // txtcantidad
            // 
            this.txtcantidad.Location = new System.Drawing.Point(130, 110);
            this.txtcantidad.Name = "txtcantidad";
            this.txtcantidad.Size = new System.Drawing.Size(180, 22);
            this.txtcantidad.TabIndex = 2;
            // 
            // txtcosto
            // 
            this.txtcosto.Location = new System.Drawing.Point(130, 80);
            this.txtcosto.Name = "txtcosto";
            this.txtcosto.Size = new System.Drawing.Size(180, 22);
            this.txtcosto.TabIndex = 3;
            // 
            // fechaLabel
            // 
            this.fechaLabel.AutoSize = true;
            this.fechaLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.fechaLabel.ForeColor = System.Drawing.Color.White;
            this.fechaLabel.Location = new System.Drawing.Point(20, 172);
            this.fechaLabel.Name = "fechaLabel";
            this.fechaLabel.Size = new System.Drawing.Size(64, 24);
            this.fechaLabel.TabIndex = 5;
            this.fechaLabel.Text = "Fecha";
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.totalLabel.ForeColor = System.Drawing.Color.White;
            this.totalLabel.Location = new System.Drawing.Point(20, 142);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(51, 24);
            this.totalLabel.TabIndex = 6;
            this.totalLabel.Text = "Total";
            // 
            // cantidadLabel
            // 
            this.cantidadLabel.AutoSize = true;
            this.cantidadLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.cantidadLabel.ForeColor = System.Drawing.Color.White;
            this.cantidadLabel.Location = new System.Drawing.Point(20, 112);
            this.cantidadLabel.Name = "cantidadLabel";
            this.cantidadLabel.Size = new System.Drawing.Size(84, 24);
            this.cantidadLabel.TabIndex = 7;
            this.cantidadLabel.Text = "Cantidad";
            // 
            // costoLabel
            // 
            this.costoLabel.AutoSize = true;
            this.costoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.costoLabel.ForeColor = System.Drawing.Color.White;
            this.costoLabel.Location = new System.Drawing.Point(20, 82);
            this.costoLabel.Name = "costoLabel";
            this.costoLabel.Size = new System.Drawing.Size(58, 24);
            this.costoLabel.TabIndex = 8;
            this.costoLabel.Text = "Costo";
            // 
            // articuloLabel
            // 
            this.articuloLabel.AutoSize = true;
            this.articuloLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.articuloLabel.ForeColor = System.Drawing.Color.White;
            this.articuloLabel.Location = new System.Drawing.Point(20, 52);
            this.articuloLabel.Name = "articuloLabel";
            this.articuloLabel.Size = new System.Drawing.Size(82, 24);
            this.articuloLabel.TabIndex = 9;
            this.articuloLabel.Text = "Artículos";
            // 
            // tituloLabel
            // 
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.tituloLabel.ForeColor = System.Drawing.Color.White;
            this.tituloLabel.Location = new System.Drawing.Point(18, 12);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.Size = new System.Drawing.Size(268, 31);
            this.tituloLabel.TabIndex = 10;
            this.tituloLabel.Text = "Registro de compra";
            // 
            // compraBindingSource
            // 
            this.compraBindingSource.DataMember = "compra";
            this.compraBindingSource.DataSource = this.navidadDBDataSet1BindingSource;
            // 
            // compraTableAdapter
            // 
            this.compraTableAdapter.ClearBeforeFill = true;
            // 
            // cbarticulo
            // 
            this.cbarticulo.FormattingEnabled = true;
            this.cbarticulo.Location = new System.Drawing.Point(130, 52);
            this.cbarticulo.Name = "cbarticulo";
            this.cbarticulo.Size = new System.Drawing.Size(121, 24);
            this.cbarticulo.TabIndex = 11;
            // 
            // fechaDataGridViewTextBoxColumn
            // 
            this.fechaDataGridViewTextBoxColumn.DataPropertyName = "fecha";
            this.fechaDataGridViewTextBoxColumn.HeaderText = "fecha";
            this.fechaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fechaDataGridViewTextBoxColumn.Name = "fechaDataGridViewTextBoxColumn";
            this.fechaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            this.totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            this.totalDataGridViewTextBoxColumn.HeaderText = "Total";
            this.totalDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            this.totalDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cantidadDataGridViewTextBoxColumn
            // 
            this.cantidadDataGridViewTextBoxColumn.DataPropertyName = "Cantidad";
            this.cantidadDataGridViewTextBoxColumn.HeaderText = "Cantidad";
            this.cantidadDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cantidadDataGridViewTextBoxColumn.Name = "cantidadDataGridViewTextBoxColumn";
            this.cantidadDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // costoDataGridViewTextBoxColumn
            // 
            this.costoDataGridViewTextBoxColumn.DataPropertyName = "Costo";
            this.costoDataGridViewTextBoxColumn.HeaderText = "Costo";
            this.costoDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.costoDataGridViewTextBoxColumn.Name = "costoDataGridViewTextBoxColumn";
            this.costoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // articuloDataGridViewTextBoxColumn
            // 
            this.articuloDataGridViewTextBoxColumn.DataPropertyName = "Articulo";
            this.articuloDataGridViewTextBoxColumn.HeaderText = "Articulo";
            this.articuloDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.articuloDataGridViewTextBoxColumn.Name = "articuloDataGridViewTextBoxColumn";
            this.articuloDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.articuloDataGridViewTextBoxColumn,
            this.costoDataGridViewTextBoxColumn,
            this.cantidadDataGridViewTextBoxColumn,
            this.totalDataGridViewTextBoxColumn,
            this.fechaDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.compraBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 223);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(760, 195);
            this.dataGridView1.TabIndex = 0;
            // 
            // Save
            // 
            this.Save.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.Save.Location = new System.Drawing.Point(643, 53);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(75, 23);
            this.Save.TabIndex = 12;
            this.Save.Text = "save";
            this.Save.UseVisualStyleBackColor = false;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // btnmodificar
            // 
            this.btnmodificar.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnmodificar.Location = new System.Drawing.Point(643, 84);
            this.btnmodificar.Name = "btnmodificar";
            this.btnmodificar.Size = new System.Drawing.Size(75, 23);
            this.btnmodificar.TabIndex = 13;
            this.btnmodificar.Text = "Modificar";
            this.btnmodificar.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnDelete.Location = new System.Drawing.Point(643, 114);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnBuscar.Location = new System.Drawing.Point(643, 143);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 15;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnexit
            // 
            this.btnexit.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnexit.Location = new System.Drawing.Point(643, 170);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(75, 23);
            this.btnexit.TabIndex = 16;
            this.btnexit.Text = "exit";
            this.btnexit.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelCompra);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.navidadDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.navidadDBDataSet1BindingSource)).EndInit();
            this.panelCompra.ResumeLayout(false);
            this.panelCompra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compraBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private NavidadDBDataSet navidadDBDataSet1;
        private System.Windows.Forms.BindingSource navidadDBDataSet1BindingSource;
        private System.Windows.Forms.Panel panelCompra;
        private System.Windows.Forms.Label tituloLabel;
        private System.Windows.Forms.Label articuloLabel;
        private System.Windows.Forms.Label costoLabel;
        private System.Windows.Forms.Label cantidadLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label fechaLabel;
        private System.Windows.Forms.TextBox txtcosto;
        private System.Windows.Forms.TextBox txtcantidad;
        private System.Windows.Forms.TextBox lbtotal;
        private System.Windows.Forms.DateTimePicker dtfecha;
        private System.Windows.Forms.BindingSource compraBindingSource;
        private NavidadDBDataSetTableAdapters.compraTableAdapter compraTableAdapter;
        private System.Windows.Forms.ComboBox cbarticulo;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn costoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn articuloDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnmodificar;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnBuscar;
    }
}


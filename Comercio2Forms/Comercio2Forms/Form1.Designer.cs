namespace Comercio2Forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gbAutenticacion = new System.Windows.Forms.GroupBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.lblToken = new System.Windows.Forms.Label();
            
            this.gbTransaccion = new System.Windows.Forms.GroupBox();
            this.lblCuentaOrigen = new System.Windows.Forms.Label();
            this.txtCuentaOrigen = new System.Windows.Forms.TextBox();
            this.lblCuentaDestino = new System.Windows.Forms.Label();
            this.txtCuentaDestino = new System.Windows.Forms.TextBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.btnTransferir = new System.Windows.Forms.Button();

            this.gbSoap = new System.Windows.Forms.GroupBox();
            this.lblCuentaSoap = new System.Windows.Forms.Label();
            this.txtCuentaSoap = new System.Windows.Forms.TextBox();
            this.btnConsultarSoap = new System.Windows.Forms.Button();
            this.lblSaldoTitulo = new System.Windows.Forms.Label();
            this.lblSaldoSoap = new System.Windows.Forms.Label();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();

            this.gbAutenticacion.SuspendLayout();
            this.gbTransaccion.SuspendLayout();
            this.gbSoap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            this.SuspendLayout();

            // 
            // gbAutenticacion
            // 
            this.gbAutenticacion.Controls.Add(this.lblToken);
            this.gbAutenticacion.Controls.Add(this.txtToken);
            this.gbAutenticacion.Controls.Add(this.btnLogin);
            this.gbAutenticacion.Controls.Add(this.txtPassword);
            this.gbAutenticacion.Controls.Add(this.lblPassword);
            this.gbAutenticacion.Controls.Add(this.txtEmail);
            this.gbAutenticacion.Controls.Add(this.lblEmail);
            this.gbAutenticacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAutenticacion.Location = new System.Drawing.Point(12, 12);
            this.gbAutenticacion.Name = "gbAutenticacion";
            this.gbAutenticacion.Size = new System.Drawing.Size(370, 240);
            this.gbAutenticacion.TabIndex = 0;
            this.gbAutenticacion.TabStop = false;
            this.gbAutenticacion.Text = "1. Autenticación de Comercio (REST Laravel)";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(15, 30);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(120, 15);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "Correo del Comercio:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(15, 48);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(340, 23);
            this.txtEmail.TabIndex = 1;
            this.txtEmail.Text = "comercio@pasarela.com";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new System.Drawing.Point(15, 80);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(70, 15);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Contraseña:";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(15, 98);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.Text = "password";
            // 
            // btnLogin
            // 
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(230, 95);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(125, 28);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Autenticar JWT";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtToken
            // 
            this.txtToken.BackColor = System.Drawing.SystemColors.Info;
            this.txtToken.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToken.Location = new System.Drawing.Point(15, 155);
            this.txtToken.Multiline = true;
            this.txtToken.Name = "txtToken";
            this.txtToken.ReadOnly = true;
            this.txtToken.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtToken.Size = new System.Drawing.Size(340, 70);
            this.txtToken.TabIndex = 5;
            this.txtToken.Text = "Ningún token JWT activo.";
            // 
            // lblToken
            // 
            this.lblToken.AutoSize = true;
            this.lblToken.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToken.Location = new System.Drawing.Point(15, 137);
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(95, 15);
            this.lblToken.TabIndex = 6;
            this.lblToken.Text = "Token JWT Activo:";
            // 
            // gbTransaccion
            // 
            this.gbTransaccion.Controls.Add(this.btnTransferir);
            this.gbTransaccion.Controls.Add(this.txtMonto);
            this.gbTransaccion.Controls.Add(this.lblMonto);
            this.gbTransaccion.Controls.Add(this.txtCuentaDestino);
            this.gbTransaccion.Controls.Add(this.lblCuentaDestino);
            this.gbTransaccion.Controls.Add(this.txtCuentaOrigen);
            this.gbTransaccion.Controls.Add(this.lblCuentaOrigen);
            this.gbTransaccion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTransaccion.Location = new System.Drawing.Point(12, 265);
            this.gbTransaccion.Name = "gbTransaccion";
            this.gbTransaccion.Size = new System.Drawing.Size(370, 240);
            this.gbTransaccion.TabIndex = 1;
            this.gbTransaccion.TabStop = false;
            this.gbTransaccion.Text = "2. Pasarela de Pagos (REST Laravel)";
            // 
            // lblCuentaOrigen
            // 
            this.lblCuentaOrigen.AutoSize = true;
            this.lblCuentaOrigen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuentaOrigen.Location = new System.Drawing.Point(15, 30);
            this.lblCuentaOrigen.Name = "lblCuentaOrigen";
            this.lblCuentaOrigen.Size = new System.Drawing.Size(147, 15);
            this.lblCuentaOrigen.TabIndex = 0;
            this.lblCuentaOrigen.Text = "Cuenta de Origen (Cliente):";
            // 
            // txtCuentaOrigen
            // 
            this.txtCuentaOrigen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCuentaOrigen.Location = new System.Drawing.Point(15, 48);
            this.txtCuentaOrigen.Name = "txtCuentaOrigen";
            this.txtCuentaOrigen.Size = new System.Drawing.Size(340, 23);
            this.txtCuentaOrigen.TabIndex = 1;
            this.txtCuentaOrigen.Text = "101-1111";
            // 
            // lblCuentaDestino
            // 
            this.lblCuentaDestino.AutoSize = true;
            this.lblCuentaDestino.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuentaDestino.Location = new System.Drawing.Point(15, 80);
            this.lblCuentaDestino.Name = "lblCuentaDestino";
            this.lblCuentaDestino.Size = new System.Drawing.Size(161, 15);
            this.lblCuentaDestino.TabIndex = 2;
            this.lblCuentaDestino.Text = "Cuenta de Destino (Comercio):";
            // 
            // txtCuentaDestino
            // 
            this.txtCuentaDestino.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCuentaDestino.Location = new System.Drawing.Point(15, 98);
            this.txtCuentaDestino.Name = "txtCuentaDestino";
            this.txtCuentaDestino.Size = new System.Drawing.Size(340, 23);
            this.txtCuentaDestino.TabIndex = 3;
            this.txtCuentaDestino.Text = "201-3333";
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonto.Location = new System.Drawing.Point(15, 135);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(73, 15);
            this.lblMonto.TabIndex = 4;
            this.lblMonto.Text = "Monto (Bs):";
            // 
            // txtMonto
            // 
            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMonto.Location = new System.Drawing.Point(15, 153);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(150, 23);
            this.txtMonto.TabIndex = 5;
            this.txtMonto.Text = "150.00";
            // 
            // btnTransferir
            // 
            this.btnTransferir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransferir.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnTransferir.ForeColor = System.Drawing.Color.White;
            this.btnTransferir.Location = new System.Drawing.Point(180, 145);
            this.btnTransferir.Name = "btnTransferir";
            this.btnTransferir.Size = new System.Drawing.Size(175, 38);
            this.btnTransferir.TabIndex = 6;
            this.btnTransferir.Text = "Confirmar Pago REST";
            this.btnTransferir.UseVisualStyleBackColor = false;
            this.btnTransferir.Click += new System.EventHandler(this.btnTransferir_Click);
            // 
            // gbSoap
            // 
            this.gbSoap.Controls.Add(this.dgvMovimientos);
            this.gbSoap.Controls.Add(this.lblSaldoSoap);
            this.gbSoap.Controls.Add(this.lblSaldoTitulo);
            this.gbSoap.Controls.Add(this.btnConsultarSoap);
            this.gbSoap.Controls.Add(this.txtCuentaSoap);
            this.gbSoap.Controls.Add(this.lblCuentaSoap);
            this.gbSoap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSoap.Location = new System.Drawing.Point(400, 12);
            this.gbSoap.Name = "gbSoap";
            this.gbSoap.Size = new System.Drawing.Size(430, 493);
            this.gbSoap.TabIndex = 2;
            this.gbSoap.TabStop = false;
            this.gbSoap.Text = "Consulta de Saldo e Historial (SOAP Banco Económico)";
            // 
            // lblCuentaSoap
            // 
            this.lblCuentaSoap.AutoSize = true;
            this.lblCuentaSoap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuentaSoap.Location = new System.Drawing.Point(20, 30);
            this.lblCuentaSoap.Name = "lblCuentaSoap";
            this.lblCuentaSoap.Size = new System.Drawing.Size(161, 15);
            this.lblCuentaSoap.TabIndex = 0;
            this.lblCuentaSoap.Text = "Cuenta de Banco Económico:";
            // 
            // txtCuentaSoap
            // 
            this.txtCuentaSoap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCuentaSoap.Location = new System.Drawing.Point(20, 48);
            this.txtCuentaSoap.Name = "txtCuentaSoap";
            this.txtCuentaSoap.Size = new System.Drawing.Size(220, 23);
            this.txtCuentaSoap.TabIndex = 1;
            this.txtCuentaSoap.Text = "201-1111";
            // 
            // btnConsultarSoap
            // 
            this.btnConsultarSoap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarSoap.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnConsultarSoap.ForeColor = System.Drawing.Color.White;
            this.btnConsultarSoap.Location = new System.Drawing.Point(260, 45);
            this.btnConsultarSoap.Name = "btnConsultarSoap";
            this.btnConsultarSoap.Size = new System.Drawing.Size(150, 28);
            this.btnConsultarSoap.TabIndex = 2;
            this.btnConsultarSoap.Text = "Consultar SOAP";
            this.btnConsultarSoap.UseVisualStyleBackColor = false;
            this.btnConsultarSoap.Click += new System.EventHandler(this.btnConsultarSoap_Click);
            // 
            // lblSaldoTitulo
            // 
            this.lblSaldoTitulo.AutoSize = true;
            this.lblSaldoTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoTitulo.Location = new System.Drawing.Point(20, 95);
            this.lblSaldoTitulo.Name = "lblSaldoTitulo";
            this.lblSaldoTitulo.Size = new System.Drawing.Size(97, 20);
            this.lblSaldoTitulo.TabIndex = 3;
            this.lblSaldoTitulo.Text = "Saldo Actual:";
            // 
            // lblSaldoSoap
            // 
            this.lblSaldoSoap.AutoSize = true;
            this.lblSaldoSoap.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoSoap.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblSaldoSoap.Location = new System.Drawing.Point(125, 90);
            this.lblSaldoSoap.Name = "lblSaldoSoap";
            this.lblSaldoSoap.Size = new System.Drawing.Size(78, 30);
            this.lblSaldoSoap.TabIndex = 4;
            this.lblSaldoSoap.Text = "Bs 0.00";
            // 
            // dgvMovimientos
            // 
            this.dgvMovimientos.AllowUserToAddRows = false;
            this.dgvMovimientos.AllowUserToDeleteRows = false;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimientos.Location = new System.Drawing.Point(20, 140);
            this.dgvMovimientos.Name = "dgvMovimientos";
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.RowHeadersVisible = false;
            this.dgvMovimientos.Size = new System.Drawing.Size(390, 335);
            this.dgvMovimientos.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 520);
            this.Controls.Add(this.gbSoap);
            this.Controls.Add(this.gbTransaccion);
            this.Controls.Add(this.gbAutenticacion);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PaySphere - Comercio Escritorio 2 (C# Forms Client)";
            this.gbAutenticacion.ResumeLayout(false);
            this.gbAutenticacion.PerformLayout();
            this.gbTransaccion.ResumeLayout(false);
            this.gbTransaccion.PerformLayout();
            this.gbSoap.ResumeLayout(false);
            this.gbSoap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAutenticacion;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.TextBox txtToken;

        private System.Windows.Forms.GroupBox gbTransaccion;
        private System.Windows.Forms.Label lblCuentaOrigen;
        private System.Windows.Forms.TextBox txtCuentaOrigen;
        private System.Windows.Forms.Label lblCuentaDestino;
        private System.Windows.Forms.TextBox txtCuentaDestino;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Button btnTransferir;

        private System.Windows.Forms.GroupBox gbSoap;
        private System.Windows.Forms.Label lblCuentaSoap;
        private System.Windows.Forms.TextBox txtCuentaSoap;
        private System.Windows.Forms.Button btnConsultarSoap;
        private System.Windows.Forms.Label lblSaldoTitulo;
        private System.Windows.Forms.Label lblSaldoSoap;
        private System.Windows.Forms.DataGridView dgvMovimientos;
    }
}

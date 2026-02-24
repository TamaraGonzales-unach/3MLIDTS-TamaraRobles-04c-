namespace _3MLIDTS_TamaraRobles_04c_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.Label lblTelefono;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtEstatura;
        private System.Windows.Forms.TextBox txtTelefono;

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.RadioButton rbNoDefinido;

        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnBorrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();

            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtEstatura = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();

            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.rbNoDefinido = new System.Windows.Forms.RadioButton();

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();

            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // FORM
            this.BackColor = System.Drawing.Color.FromArgb(244, 182, 194);
            this.ClientSize = new System.Drawing.Size(562, 701);
            this.Text = "Actividad 04 - Formulario de Registro Vr. 001";

            // LABELS
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(20, 20);

            this.lblApellidos.Text = "Apellidos:";
            this.lblApellidos.Location = new System.Drawing.Point(20, 80);

            this.lblEdad.Text = "Edad:";
            this.lblEdad.Location = new System.Drawing.Point(20, 140);

            this.lblEstatura.Text = "Estatura:";
            this.lblEstatura.Location = new System.Drawing.Point(20, 200);

            this.lblTelefono.Text = "Telefono:";
            this.lblTelefono.Location = new System.Drawing.Point(20, 260);

            // TEXTBOX
            this.txtNombre.Location = new System.Drawing.Point(20, 40);
            this.txtNombre.Size = new System.Drawing.Size(300, 38);

            this.txtApellidos.Location = new System.Drawing.Point(20, 100);
            this.txtApellidos.Size = new System.Drawing.Size(300, 38);

            this.txtEdad.Location = new System.Drawing.Point(20, 160);
            this.txtEdad.Size = new System.Drawing.Size(300, 38);

            this.txtEstatura.Location = new System.Drawing.Point(20, 220);
            this.txtEstatura.Size = new System.Drawing.Size(300, 38);

            this.txtTelefono.Location = new System.Drawing.Point(20, 280);
            this.txtTelefono.Size = new System.Drawing.Size(300, 38);

            // GROUPBOX
            this.groupBox1.Text = "Seleccione Genero";
            this.groupBox1.Location = new System.Drawing.Point(20, 330);
            this.groupBox1.Size = new System.Drawing.Size(300, 80);
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(244, 182, 194);

            // RADIOBUTTONS
            this.rbMasculino.Text = "Masculino";
            this.rbMasculino.Location = new System.Drawing.Point(10, 30);
            this.rbMasculino.BackColor = System.Drawing.Color.FromArgb(244, 182, 194);

            this.rbFemenino.Text = "Femenino";
            this.rbFemenino.Location = new System.Drawing.Point(100, 30);
            this.rbFemenino.BackColor = System.Drawing.Color.FromArgb(244, 182, 194);

            this.rbNoDefinido.Text = "No definido";
            this.rbNoDefinido.Location = new System.Drawing.Point(190, 30);
            this.rbNoDefinido.BackColor = System.Drawing.Color.FromArgb(244, 182, 194);

            this.groupBox1.Controls.Add(this.rbMasculino);
            this.groupBox1.Controls.Add(this.rbFemenino);
            this.groupBox1.Controls.Add(this.rbNoDefinido);

            // BOTONES
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(26, 460);
            this.btnGuardar.Size = new System.Drawing.Size(136, 47);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(126, 217, 87);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.Location = new System.Drawing.Point(210, 460);
            this.btnBorrar.Size = new System.Drawing.Size(116, 47);
            this.btnBorrar.BackColor = System.Drawing.Color.FromArgb(255, 111, 97);
            this.btnBorrar.ForeColor = System.Drawing.Color.White;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);

            // CONTROLES
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellidos);
            this.Controls.Add(this.txtApellidos);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.lblEstatura);
            this.Controls.Add(this.txtEstatura);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnBorrar);

            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

namespace JuegoRpgIdkMan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblJugador = new Label();
            lblVidaJugador = new Label();
            lblVidaEnemigo1 = new Label();
            cmbPersonaje = new ComboBox();
            btnSeleccionarPJ = new Button();
            btnAtacar = new Button();
            btnEspecial = new Button();
            pbrVidaJugador = new ProgressBar();
            pbrVidaEnemigo1 = new ProgressBar();
            txtLog = new TextBox();
            pbJugador = new PictureBox();
            pbEnemigo1 = new PictureBox();
            textoPV = new Label();
            textoPV2 = new Label();
            btnBloquear = new Button();
            lblEnemigo1 = new Label();
            textoSeleccionarP = new Label();
            btnAvanzarEtapa = new Button();
            label1 = new Label();
            btnCurar = new Button();
            label2 = new Label();
            lblNumPocionesHP = new Label();
            pbEnemigo2 = new PictureBox();
            pbEnemigo3 = new PictureBox();
            pbrVidaEnemigo2 = new ProgressBar();
            pbrVidaEnemigo3 = new ProgressBar();
            textoPV3 = new Label();
            lblVidaEnemigo2 = new Label();
            textoPV4 = new Label();
            lblVidaEnemigo3 = new Label();
            lblEnemigo2 = new Label();
            lblEnemigo3 = new Label();
            cmbEnemigoObjetivo = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pbJugador).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo3).BeginInit();
            SuspendLayout();
            // 
            // lblJugador
            // 
            lblJugador.AutoSize = true;
            lblJugador.Location = new Point(124, 242);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(0, 15);
            lblJugador.TabIndex = 0;
            // 
            // lblVidaJugador
            // 
            lblVidaJugador.AutoSize = true;
            lblVidaJugador.BackColor = Color.Transparent;
            lblVidaJugador.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVidaJugador.ForeColor = SystemColors.ControlLightLight;
            lblVidaJugador.Location = new Point(171, 458);
            lblVidaJugador.Name = "lblVidaJugador";
            lblVidaJugador.Size = new Size(17, 11);
            lblVidaJugador.TabIndex = 1;
            lblVidaJugador.Text = "0";
            // 
            // lblVidaEnemigo1
            // 
            lblVidaEnemigo1.AutoSize = true;
            lblVidaEnemigo1.BackColor = Color.Transparent;
            lblVidaEnemigo1.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            lblVidaEnemigo1.ForeColor = SystemColors.ControlLightLight;
            lblVidaEnemigo1.Location = new Point(407, 418);
            lblVidaEnemigo1.Name = "lblVidaEnemigo1";
            lblVidaEnemigo1.Size = new Size(17, 11);
            lblVidaEnemigo1.TabIndex = 2;
            lblVidaEnemigo1.Text = "0";
            // 
            // cmbPersonaje
            // 
            cmbPersonaje.FormattingEnabled = true;
            cmbPersonaje.Items.AddRange(new object[] { "Guerrero", "Mago", "Arquero" });
            cmbPersonaje.Location = new Point(18, 44);
            cmbPersonaje.Name = "cmbPersonaje";
            cmbPersonaje.Size = new Size(135, 23);
            cmbPersonaje.TabIndex = 3;
            // 
            // btnSeleccionarPJ
            // 
            btnSeleccionarPJ.Location = new Point(18, 73);
            btnSeleccionarPJ.Name = "btnSeleccionarPJ";
            btnSeleccionarPJ.Size = new Size(77, 26);
            btnSeleccionarPJ.TabIndex = 4;
            btnSeleccionarPJ.Text = "Seleccionar";
            btnSeleccionarPJ.UseVisualStyleBackColor = true;
            btnSeleccionarPJ.Click += btnSeleccionarPJ_Click;
            // 
            // btnAtacar
            // 
            btnAtacar.Location = new Point(14, 260);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(87, 36);
            btnAtacar.TabIndex = 5;
            btnAtacar.Text = "Atacar";
            btnAtacar.UseVisualStyleBackColor = true;
            btnAtacar.Click += btnAtacar_Click;
            // 
            // btnEspecial
            // 
            btnEspecial.Location = new Point(14, 302);
            btnEspecial.Name = "btnEspecial";
            btnEspecial.Size = new Size(87, 36);
            btnEspecial.TabIndex = 6;
            btnEspecial.Text = " Especial";
            btnEspecial.UseVisualStyleBackColor = true;
            btnEspecial.Click += btnEspecial_Click;
            // 
            // pbrVidaJugador
            // 
            pbrVidaJugador.Location = new Point(124, 428);
            pbrVidaJugador.Name = "pbrVidaJugador";
            pbrVidaJugador.Size = new Size(100, 23);
            pbrVidaJugador.TabIndex = 7;
            // 
            // pbrVidaEnemigo1
            // 
            pbrVidaEnemigo1.Location = new Point(360, 386);
            pbrVidaEnemigo1.Name = "pbrVidaEnemigo1";
            pbrVidaEnemigo1.Size = new Size(100, 23);
            pbrVidaEnemigo1.TabIndex = 8;
            // 
            // txtLog
            // 
            txtLog.Font = new Font("Press Start 2P", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLog.Location = new Point(14, 105);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(280, 149);
            txtLog.TabIndex = 9;
            // 
            // pbJugador
            // 
            pbJugador.BackColor = Color.Transparent;
            pbJugador.BorderStyle = BorderStyle.Fixed3D;
            pbJugador.Location = new Point(124, 260);
            pbJugador.Name = "pbJugador";
            pbJugador.Size = new Size(170, 162);
            pbJugador.SizeMode = PictureBoxSizeMode.StretchImage;
            pbJugador.TabIndex = 10;
            pbJugador.TabStop = false;
            // 
            // pbEnemigo1
            // 
            pbEnemigo1.BackColor = Color.Transparent;
            pbEnemigo1.BorderStyle = BorderStyle.Fixed3D;
            pbEnemigo1.Location = new Point(360, 233);
            pbEnemigo1.Name = "pbEnemigo1";
            pbEnemigo1.Size = new Size(158, 147);
            pbEnemigo1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemigo1.TabIndex = 11;
            pbEnemigo1.TabStop = false;
            // 
            // textoPV
            // 
            textoPV.AutoSize = true;
            textoPV.BackColor = Color.Transparent;
            textoPV.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoPV.ForeColor = SystemColors.ControlLightLight;
            textoPV.Location = new Point(124, 458);
            textoPV.Name = "textoPV";
            textoPV.Size = new Size(41, 11);
            textoPV.TabIndex = 12;
            textoPV.Text = "PV:";
            // 
            // textoPV2
            // 
            textoPV2.AutoSize = true;
            textoPV2.BackColor = Color.Transparent;
            textoPV2.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            textoPV2.ForeColor = SystemColors.ControlLightLight;
            textoPV2.Location = new Point(360, 418);
            textoPV2.Name = "textoPV2";
            textoPV2.Size = new Size(41, 11);
            textoPV2.TabIndex = 13;
            textoPV2.Text = "PV:";
            // 
            // btnBloquear
            // 
            btnBloquear.Location = new Point(14, 344);
            btnBloquear.Name = "btnBloquear";
            btnBloquear.Size = new Size(87, 36);
            btnBloquear.TabIndex = 14;
            btnBloquear.Text = "Bloquear";
            btnBloquear.UseVisualStyleBackColor = true;
            btnBloquear.Click += btnBloquear_Click;
            // 
            // lblEnemigo1
            // 
            lblEnemigo1.AutoSize = true;
            lblEnemigo1.Location = new Point(354, 215);
            lblEnemigo1.Name = "lblEnemigo1";
            lblEnemigo1.Size = new Size(0, 15);
            lblEnemigo1.TabIndex = 15;
            // 
            // textoSeleccionarP
            // 
            textoSeleccionarP.AutoSize = true;
            textoSeleccionarP.Location = new Point(18, 9);
            textoSeleccionarP.Name = "textoSeleccionarP";
            textoSeleccionarP.Size = new Size(0, 15);
            textoSeleccionarP.TabIndex = 16;
            // 
            // btnAvanzarEtapa
            // 
            btnAvanzarEtapa.Enabled = false;
            btnAvanzarEtapa.FlatStyle = FlatStyle.Popup;
            btnAvanzarEtapa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAvanzarEtapa.ForeColor = SystemColors.ActiveCaptionText;
            btnAvanzarEtapa.Location = new Point(557, 100);
            btnAvanzarEtapa.Name = "btnAvanzarEtapa";
            btnAvanzarEtapa.Size = new Size(87, 36);
            btnAvanzarEtapa.TabIndex = 17;
            btnAvanzarEtapa.Text = "Iniciar";
            btnAvanzarEtapa.UseVisualStyleBackColor = true;
            btnAvanzarEtapa.Click += btnAvanzarEtapa_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Press Start 2P", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(18, 24);
            label1.Name = "label1";
            label1.Size = new Size(278, 12);
            label1.TabIndex = 18;
            label1.Text = "Seleccionar Personaje";
            // 
            // btnCurar
            // 
            btnCurar.Location = new Point(14, 386);
            btnCurar.Name = "btnCurar";
            btnCurar.Size = new Size(87, 36);
            btnCurar.TabIndex = 19;
            btnCurar.Text = "Curar";
            btnCurar.UseVisualStyleBackColor = true;
            btnCurar.Click += btnCurar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(6, 440);
            label2.Name = "label2";
            label2.Size = new Size(89, 11);
            label2.TabIndex = 20;
            label2.Text = "Pocion:";
            // 
            // lblNumPocionesHP
            // 
            lblNumPocionesHP.AutoSize = true;
            lblNumPocionesHP.BackColor = Color.Transparent;
            lblNumPocionesHP.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            lblNumPocionesHP.ForeColor = SystemColors.ControlLightLight;
            lblNumPocionesHP.Location = new Point(101, 440);
            lblNumPocionesHP.Name = "lblNumPocionesHP";
            lblNumPocionesHP.Size = new Size(17, 11);
            lblNumPocionesHP.TabIndex = 21;
            lblNumPocionesHP.Text = "5";
            // 
            // pbEnemigo2
            // 
            pbEnemigo2.BackColor = Color.Transparent;
            pbEnemigo2.BorderStyle = BorderStyle.Fixed3D;
            pbEnemigo2.Location = new Point(524, 233);
            pbEnemigo2.Name = "pbEnemigo2";
            pbEnemigo2.Size = new Size(158, 147);
            pbEnemigo2.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemigo2.TabIndex = 22;
            pbEnemigo2.TabStop = false;
            // 
            // pbEnemigo3
            // 
            pbEnemigo3.BackColor = Color.Transparent;
            pbEnemigo3.BorderStyle = BorderStyle.Fixed3D;
            pbEnemigo3.Location = new Point(688, 233);
            pbEnemigo3.Name = "pbEnemigo3";
            pbEnemigo3.Size = new Size(158, 147);
            pbEnemigo3.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemigo3.TabIndex = 23;
            pbEnemigo3.TabStop = false;
            // 
            // pbrVidaEnemigo2
            // 
            pbrVidaEnemigo2.Location = new Point(524, 386);
            pbrVidaEnemigo2.Name = "pbrVidaEnemigo2";
            pbrVidaEnemigo2.Size = new Size(100, 23);
            pbrVidaEnemigo2.TabIndex = 24;
            // 
            // pbrVidaEnemigo3
            // 
            pbrVidaEnemigo3.Location = new Point(688, 386);
            pbrVidaEnemigo3.Name = "pbrVidaEnemigo3";
            pbrVidaEnemigo3.Size = new Size(100, 23);
            pbrVidaEnemigo3.TabIndex = 25;
            // 
            // textoPV3
            // 
            textoPV3.AutoSize = true;
            textoPV3.BackColor = Color.Transparent;
            textoPV3.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            textoPV3.ForeColor = SystemColors.ControlLightLight;
            textoPV3.Location = new Point(524, 418);
            textoPV3.Name = "textoPV3";
            textoPV3.Size = new Size(41, 11);
            textoPV3.TabIndex = 27;
            textoPV3.Text = "PV:";
            // 
            // lblVidaEnemigo2
            // 
            lblVidaEnemigo2.AutoSize = true;
            lblVidaEnemigo2.BackColor = Color.Transparent;
            lblVidaEnemigo2.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            lblVidaEnemigo2.ForeColor = SystemColors.ControlLightLight;
            lblVidaEnemigo2.Location = new Point(571, 418);
            lblVidaEnemigo2.Name = "lblVidaEnemigo2";
            lblVidaEnemigo2.Size = new Size(17, 11);
            lblVidaEnemigo2.TabIndex = 26;
            lblVidaEnemigo2.Text = "0";
            // 
            // textoPV4
            // 
            textoPV4.AutoSize = true;
            textoPV4.BackColor = Color.Transparent;
            textoPV4.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            textoPV4.ForeColor = SystemColors.ControlLightLight;
            textoPV4.Location = new Point(688, 418);
            textoPV4.Name = "textoPV4";
            textoPV4.Size = new Size(41, 11);
            textoPV4.TabIndex = 29;
            textoPV4.Text = "PV:";
            // 
            // lblVidaEnemigo3
            // 
            lblVidaEnemigo3.AutoSize = true;
            lblVidaEnemigo3.BackColor = Color.Transparent;
            lblVidaEnemigo3.Font = new Font("Press Start 2P", 8.25F, FontStyle.Bold);
            lblVidaEnemigo3.ForeColor = SystemColors.ControlLightLight;
            lblVidaEnemigo3.Location = new Point(735, 418);
            lblVidaEnemigo3.Name = "lblVidaEnemigo3";
            lblVidaEnemigo3.Size = new Size(17, 11);
            lblVidaEnemigo3.TabIndex = 28;
            lblVidaEnemigo3.Text = "0";
            // 
            // lblEnemigo2
            // 
            lblEnemigo2.AutoSize = true;
            lblEnemigo2.Location = new Point(518, 215);
            lblEnemigo2.Name = "lblEnemigo2";
            lblEnemigo2.Size = new Size(0, 15);
            lblEnemigo2.TabIndex = 30;
            // 
            // lblEnemigo3
            // 
            lblEnemigo3.AutoSize = true;
            lblEnemigo3.Location = new Point(682, 215);
            lblEnemigo3.Name = "lblEnemigo3";
            lblEnemigo3.Size = new Size(0, 15);
            lblEnemigo3.TabIndex = 31;
            // 
            // cmbEnemigoObjetivo
            // 
            cmbEnemigoObjetivo.FormattingEnabled = true;
            cmbEnemigoObjetivo.Location = new Point(538, 142);
            cmbEnemigoObjetivo.Name = "cmbEnemigoObjetivo";
            cmbEnemigoObjetivo.Size = new Size(121, 23);
            cmbEnemigoObjetivo.TabIndex = 32;
            cmbEnemigoObjetivo.SelectedIndexChanged += cmbEnemigoObjetivo_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(874, 482);
            Controls.Add(cmbEnemigoObjetivo);
            Controls.Add(lblEnemigo3);
            Controls.Add(lblEnemigo2);
            Controls.Add(textoPV4);
            Controls.Add(lblVidaEnemigo3);
            Controls.Add(textoPV3);
            Controls.Add(lblVidaEnemigo2);
            Controls.Add(pbrVidaEnemigo3);
            Controls.Add(pbrVidaEnemigo2);
            Controls.Add(pbEnemigo3);
            Controls.Add(pbEnemigo2);
            Controls.Add(lblNumPocionesHP);
            Controls.Add(label2);
            Controls.Add(btnCurar);
            Controls.Add(label1);
            Controls.Add(btnAvanzarEtapa);
            Controls.Add(textoSeleccionarP);
            Controls.Add(lblEnemigo1);
            Controls.Add(btnBloquear);
            Controls.Add(textoPV2);
            Controls.Add(textoPV);
            Controls.Add(pbEnemigo1);
            Controls.Add(pbJugador);
            Controls.Add(txtLog);
            Controls.Add(pbrVidaEnemigo1);
            Controls.Add(pbrVidaJugador);
            Controls.Add(btnEspecial);
            Controls.Add(btnAtacar);
            Controls.Add(btnSeleccionarPJ);
            Controls.Add(cmbPersonaje);
            Controls.Add(lblVidaEnemigo1);
            Controls.Add(lblVidaJugador);
            Controls.Add(lblJugador);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pbJugador).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJugador;
        private Label lblVidaJugador;
        private Label lblVidaEnemigo1;
        private ComboBox cmbPersonaje;
        private Button btnSeleccionarPJ;
        private Button btnAtacar;
        private Button btnEspecial;
        private ProgressBar pbrVidaJugador;
        private ProgressBar pbrVidaEnemigo1;
        private TextBox txtLog;
        private PictureBox pbJugador;
        private PictureBox pbEnemigo1;
        private Label textoPV;
        private Label textoPV2;
        private Button btnBloquear;
        private Label lblEnemigo1;
        private Label textoSeleccionarP;
        private Button btnAvanzarEtapa;
        private Label label1;
        private Button btnCurar;
        private Label label2;
        private Label lblNumPocionesHP;
        private PictureBox pbEnemigo2;
        private PictureBox pbEnemigo3;
        private ProgressBar pbrVidaEnemigo2;
        private ProgressBar pbrVidaEnemigo3;
        private Label textoPV3;
        private Label lblVidaEnemigo2;
        private Label textoPV4;
        private Label lblVidaEnemigo3;
        private Label lblEnemigo2;
        private Label lblEnemigo3;
        private ComboBox cmbEnemigoObjetivo;
    }
}

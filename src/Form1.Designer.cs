namespace PlcLedControl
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
            labelIp = new Label();
            textBoxIp = new TextBox();
            labelPort = new Label();
            numericPort = new NumericUpDown();
            buttonLed = new Button();
            labelDurum = new Label();
            ((System.ComponentModel.ISupportInitialize)numericPort).BeginInit();
            SuspendLayout();
            //
            // labelIp
            //
            labelIp.AutoSize = true;
            labelIp.Location = new Point(24, 24);
            labelIp.Name = "labelIp";
            labelIp.Size = new Size(71, 20);
            labelIp.Text = "PLC IP:";
            //
            // textBoxIp
            //
            textBoxIp.Location = new Point(110, 21);
            textBoxIp.Name = "textBoxIp";
            textBoxIp.Size = new Size(180, 27);
            textBoxIp.TabIndex = 0;
            //
            // labelPort
            //
            labelPort.AutoSize = true;
            labelPort.Location = new Point(310, 24);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(38, 20);
            labelPort.Text = "Port:";
            //
            // numericPort
            //
            numericPort.Location = new Point(360, 21);
            numericPort.Maximum = 65535;
            numericPort.Minimum = 1;
            numericPort.Name = "numericPort";
            numericPort.Size = new Size(100, 27);
            numericPort.TabIndex = 1;
            numericPort.Value = 5000;
            //
            // buttonLed
            //
            buttonLed.BackColor = SystemColors.ActiveCaption;
            buttonLed.Font = new Font("Segoe UI", 14F);
            buttonLed.Location = new Point(24, 70);
            buttonLed.Name = "buttonLed";
            buttonLed.Size = new Size(436, 160);
            buttonLed.TabIndex = 2;
            buttonLed.Text = "LED Aç";
            buttonLed.UseVisualStyleBackColor = false;
            buttonLed.Click += buttonLed_Click;
            //
            // labelDurum
            //
            labelDurum.AutoSize = true;
            labelDurum.Location = new Point(24, 245);
            labelDurum.Name = "labelDurum";
            labelDurum.Size = new Size(120, 20);
            labelDurum.Text = "LED durumu: KAPALI";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 285);
            Controls.Add(labelIp);
            Controls.Add(textBoxIp);
            Controls.Add(labelPort);
            Controls.Add(numericPort);
            Controls.Add(buttonLed);
            Controls.Add(labelDurum);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "PLC LED Kontrol";
            ((System.ComponentModel.ISupportInitialize)numericPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelIp;
        private TextBox textBoxIp;
        private Label labelPort;
        private NumericUpDown numericPort;
        private Button buttonLed;
        private Label labelDurum;
    }
}

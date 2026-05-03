namespace SocketClient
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
            txtServerMessage = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            btnSend = new Button();
            txtClientMessage = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtServerMessage
            // 
            txtServerMessage.BorderStyle = BorderStyle.FixedSingle;
            txtServerMessage.Font = new Font("Viner Hand ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtServerMessage.Location = new Point(228, 54);
            txtServerMessage.Multiline = true;
            txtServerMessage.Name = "txtServerMessage";
            txtServerMessage.ReadOnly = true;
            txtServerMessage.Size = new Size(243, 88);
            txtServerMessage.TabIndex = 0;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.Transparent;
            btnConnect.BackgroundImage = Client.Properties.Resources.white_gradient_background_modern_design_343694_4004;
            btnConnect.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConnect.Location = new Point(75, 43);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(120, 29);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.Transparent;
            btnDisconnect.BackgroundImage = Client.Properties.Resources.white_gradient_background_modern_design_343694_4004;
            btnDisconnect.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDisconnect.Location = new Point(75, 148);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(120, 29);
            btnDisconnect.TabIndex = 2;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.Transparent;
            btnSend.BackgroundImage = Client.Properties.Resources.white_gradient_background_modern_design_343694_4004;
            btnSend.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(75, 78);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(120, 29);
            btnSend.TabIndex = 3;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // txtClientMessage
            // 
            txtClientMessage.BorderStyle = BorderStyle.FixedSingle;
            txtClientMessage.Font = new Font("Viner Hand ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientMessage.ForeColor = Color.Black;
            txtClientMessage.Location = new Point(228, 180);
            txtClientMessage.Multiline = true;
            txtClientMessage.Name = "txtClientMessage";
            txtClientMessage.Size = new Size(243, 96);
            txtClientMessage.TabIndex = 4;
            txtClientMessage.Text = "Enter...";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Viner Hand ITC", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(227, 148);
            label1.Name = "label1";
            label1.Size = new Size(135, 29);
            label1.TabIndex = 5;
            label1.Text = "Client Message";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Viner Hand ITC", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(227, 22);
            label2.Name = "label2";
            label2.Size = new Size(134, 29);
            label2.TabIndex = 6;
            label2.Text = "Server Message";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.BackgroundImage = Client.Properties.Resources.white_gradient_background_modern_design_343694_4004;
            btnClear.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(75, 113);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Client.Properties.Resources.white_gradient_background_modern_design_343694_4004;
            ClientSize = new Size(600, 316);
            Controls.Add(btnClear);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtClientMessage);
            Controls.Add(btnSend);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(txtServerMessage);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtServerMessage;
        private Button btnConnect;
        private Button btnDisconnect;
        private Button btnSend;
        private TextBox txtClientMessage;
        private Label label1;
        private Label label2;
        private Button btnClear;
    }
}

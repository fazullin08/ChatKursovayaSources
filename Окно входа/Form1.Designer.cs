namespace Окно_входа
{
    partial class FormRegister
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
            this.panelBrand = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.panelRegister = new System.Windows.Forms.Panel();
            this.lblRegisterSubtitle = new System.Windows.Forms.Label();
            this.lblRegisterTitle = new System.Windows.Forms.Label();
            this.btnGoToLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.panelLogin = new System.Windows.Forms.Panel();
            this.btnGoToRegister = new System.Windows.Forms.Button();
            this.lblNoAccount = new System.Windows.Forms.Label();
            this.btnLoginAuth = new System.Windows.Forms.Button();
            this.txtLoginAuth = new System.Windows.Forms.TextBox();
            this.txtPasswordAuth = new System.Windows.Forms.TextBox();
            this.lblPasswordAuth = new System.Windows.Forms.Label();
            this.lblloginAuth = new System.Windows.Forms.Label();
            this.lblLoginSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelRegister.SuspendLayout();
            this.panelLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBrand
            // 
            this.panelBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.panelBrand.Controls.Add(this.lblSlogan);
            this.panelBrand.Controls.Add(this.lblAppName);
            this.panelBrand.Controls.Add(this.picLogo);
            this.panelBrand.Location = new System.Drawing.Point(0, 0);
            this.panelBrand.Margin = new System.Windows.Forms.Padding(4);
            this.panelBrand.Name = "panelBrand";
            this.panelBrand.Size = new System.Drawing.Size(440, 681);
            this.panelBrand.TabIndex = 0;
            this.panelBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblSlogan
            // 
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(185)))), ((int)(((byte)(216)))));
            this.lblSlogan.Location = new System.Drawing.Point(40, 460);
            this.lblSlogan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(360, 40);
            this.lblSlogan.TabIndex = 3;
            this.lblSlogan.Text = "Общайся. Будь на связи";
            this.lblSlogan.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblAppName
            // 
            this.lblAppName.BackColor = System.Drawing.Color.Transparent;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblAppName.Location = new System.Drawing.Point(40, 385);
            this.lblAppName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(360, 75);
            this.lblAppName.TabIndex = 2;
            this.lblAppName.Text = "FoLInChat";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAppName.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::Окно_входа.Properties.Resources._112;
            this.picLogo.Location = new System.Drawing.Point(125, 180);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(190, 190);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // panelRegister
            // 
            this.panelRegister.Controls.Add(this.lblRegisterSubtitle);
            this.panelRegister.Controls.Add(this.lblRegisterTitle);
            this.panelRegister.Controls.Add(this.btnGoToLogin);
            this.panelRegister.Controls.Add(this.btnRegister);
            this.panelRegister.Controls.Add(this.txtConfirmPassword);
            this.panelRegister.Controls.Add(this.lblConfirmPassword);
            this.panelRegister.Controls.Add(this.txtPassword);
            this.panelRegister.Controls.Add(this.lblPassword);
            this.panelRegister.Controls.Add(this.txtLogin);
            this.panelRegister.Controls.Add(this.lblLogin);
            this.panelRegister.Location = new System.Drawing.Point(440, 0);
            this.panelRegister.Name = "panelRegister";
            this.panelRegister.Size = new System.Drawing.Size(644, 681);
            this.panelRegister.TabIndex = 1;
            this.panelRegister.Visible = false;
            // 
            // lblRegisterSubtitle
            // 
            this.lblRegisterSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRegisterSubtitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegisterSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.lblRegisterSubtitle.Location = new System.Drawing.Point(70, 120);
            this.lblRegisterSubtitle.Name = "lblRegisterSubtitle";
            this.lblRegisterSubtitle.Size = new System.Drawing.Size(520, 30);
            this.lblRegisterSubtitle.TabIndex = 9;
            this.lblRegisterSubtitle.Text = "Создайте аккаунт, чтобы начать общение";
            this.lblRegisterSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRegisterTitle
            // 
            this.lblRegisterTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRegisterTitle.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegisterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblRegisterTitle.Location = new System.Drawing.Point(70, 70);
            this.lblRegisterTitle.Name = "lblRegisterTitle";
            this.lblRegisterTitle.Size = new System.Drawing.Size(520, 45);
            this.lblRegisterTitle.TabIndex = 8;
            this.lblRegisterTitle.Text = "Создать аккаунт";
            this.lblRegisterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGoToLogin
            // 
            this.btnGoToLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnGoToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToLogin.FlatAppearance.BorderSize = 0;
            this.btnGoToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToLogin.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGoToLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(109)))), ((int)(((byte)(245)))));
            this.btnGoToLogin.Location = new System.Drawing.Point(200, 535);
            this.btnGoToLogin.Name = "btnGoToLogin";
            this.btnGoToLogin.Size = new System.Drawing.Size(250, 30);
            this.btnGoToLogin.TabIndex = 7;
            this.btnGoToLogin.Text = "Уже есть аккаунт? Войти";
            this.btnGoToLogin.UseVisualStyleBackColor = false;
            this.btnGoToLogin.Click += new System.EventHandler(this.btnGoToLogin_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(109)))), ((int)(((byte)(245)))));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(70, 470);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(520, 45);
            this.btnRegister.TabIndex = 6;
            this.btnRegister.Text = "Зарегестрироваться ";
            this.btnRegister.UseVisualStyleBackColor = false;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.Location = new System.Drawing.Point(70, 400);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.Size = new System.Drawing.Size(520, 29);
            this.txtConfirmPassword.TabIndex = 5;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(70, 370);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(520, 25);
            this.lblConfirmPassword.TabIndex = 4;
            this.lblConfirmPassword.Text = "Повторите пароль";
            this.lblConfirmPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(70, 310);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(520, 29);
            this.txtPassword.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblPassword.Location = new System.Drawing.Point(70, 280);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(520, 25);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Пароль";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLogin
            // 
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtLogin.ForeColor = System.Drawing.Color.White;
            this.txtLogin.Location = new System.Drawing.Point(70, 220);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(520, 29);
            this.txtLogin.TabIndex = 1;
            // 
            // lblLogin
            // 
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblLogin.Location = new System.Drawing.Point(70, 190);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(520, 25);
            this.lblLogin.TabIndex = 0;
            this.lblLogin.Text = "Логин";
            // 
            // panelLogin
            // 
            this.panelLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.panelLogin.Controls.Add(this.btnGoToRegister);
            this.panelLogin.Controls.Add(this.lblNoAccount);
            this.panelLogin.Controls.Add(this.btnLoginAuth);
            this.panelLogin.Controls.Add(this.txtLoginAuth);
            this.panelLogin.Controls.Add(this.txtPasswordAuth);
            this.panelLogin.Controls.Add(this.lblPasswordAuth);
            this.panelLogin.Controls.Add(this.lblloginAuth);
            this.panelLogin.Controls.Add(this.lblLoginSubtitle);
            this.panelLogin.Controls.Add(this.lblWelcome);
            this.panelLogin.Location = new System.Drawing.Point(440, 0);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(644, 678);
            this.panelLogin.TabIndex = 4;
            // 
            // btnGoToRegister
            // 
            this.btnGoToRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnGoToRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToRegister.FlatAppearance.BorderSize = 0;
            this.btnGoToRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToRegister.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGoToRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(109)))), ((int)(((byte)(245)))));
            this.btnGoToRegister.Location = new System.Drawing.Point(305, 495);
            this.btnGoToRegister.Name = "btnGoToRegister";
            this.btnGoToRegister.Size = new System.Drawing.Size(180, 25);
            this.btnGoToRegister.TabIndex = 10;
            this.btnGoToRegister.Text = "Зарегестрироваться";
            this.btnGoToRegister.UseVisualStyleBackColor = false;
            this.btnGoToRegister.Click += new System.EventHandler(this.btnGoToRegister_Click);
            // 
            // lblNoAccount
            // 
            this.lblNoAccount.BackColor = System.Drawing.Color.Transparent;
            this.lblNoAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.lblNoAccount.Location = new System.Drawing.Point(150, 495);
            this.lblNoAccount.Name = "lblNoAccount";
            this.lblNoAccount.Size = new System.Drawing.Size(150, 25);
            this.lblNoAccount.TabIndex = 9;
            this.lblNoAccount.Text = "Нет аккаунта?";
            this.lblNoAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnLoginAuth
            // 
            this.btnLoginAuth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(109)))), ((int)(((byte)(245)))));
            this.btnLoginAuth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoginAuth.FlatAppearance.BorderSize = 0;
            this.btnLoginAuth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginAuth.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLoginAuth.ForeColor = System.Drawing.Color.White;
            this.btnLoginAuth.Location = new System.Drawing.Point(70, 420);
            this.btnLoginAuth.Name = "btnLoginAuth";
            this.btnLoginAuth.Size = new System.Drawing.Size(520, 45);
            this.btnLoginAuth.TabIndex = 8;
            this.btnLoginAuth.Text = "Войти";
            this.btnLoginAuth.UseVisualStyleBackColor = false;
            // 
            // txtLoginAuth
            // 
            this.txtLoginAuth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.txtLoginAuth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoginAuth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtLoginAuth.ForeColor = System.Drawing.Color.White;
            this.txtLoginAuth.Location = new System.Drawing.Point(70, 240);
            this.txtLoginAuth.Name = "txtLoginAuth";
            this.txtLoginAuth.Size = new System.Drawing.Size(520, 29);
            this.txtLoginAuth.TabIndex = 7;
            // 
            // txtPasswordAuth
            // 
            this.txtPasswordAuth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.txtPasswordAuth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPasswordAuth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPasswordAuth.ForeColor = System.Drawing.Color.White;
            this.txtPasswordAuth.Location = new System.Drawing.Point(70, 340);
            this.txtPasswordAuth.Name = "txtPasswordAuth";
            this.txtPasswordAuth.PasswordChar = '●';
            this.txtPasswordAuth.Size = new System.Drawing.Size(520, 29);
            this.txtPasswordAuth.TabIndex = 6;
            // 
            // lblPasswordAuth
            // 
            this.lblPasswordAuth.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordAuth.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPasswordAuth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblPasswordAuth.Location = new System.Drawing.Point(70, 310);
            this.lblPasswordAuth.Name = "lblPasswordAuth";
            this.lblPasswordAuth.Size = new System.Drawing.Size(520, 25);
            this.lblPasswordAuth.TabIndex = 3;
            this.lblPasswordAuth.Text = "Пароль";
            this.lblPasswordAuth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblloginAuth
            // 
            this.lblloginAuth.BackColor = System.Drawing.Color.Transparent;
            this.lblloginAuth.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblloginAuth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblloginAuth.Location = new System.Drawing.Point(70, 210);
            this.lblloginAuth.Name = "lblloginAuth";
            this.lblloginAuth.Size = new System.Drawing.Size(520, 25);
            this.lblloginAuth.TabIndex = 2;
            this.lblloginAuth.Text = "Логин";
            this.lblloginAuth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLoginSubtitle
            // 
            this.lblLoginSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginSubtitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLoginSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.lblLoginSubtitle.Location = new System.Drawing.Point(70, 120);
            this.lblLoginSubtitle.Name = "lblLoginSubtitle";
            this.lblLoginSubtitle.Size = new System.Drawing.Size(520, 30);
            this.lblLoginSubtitle.TabIndex = 1;
            this.lblLoginSubtitle.Text = "Войдите в свой аккаунт";
            this.lblLoginSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.lblWelcome.Location = new System.Drawing.Point(70, 70);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(520, 45);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Добро пожаловать";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1084, 681);
            this.Controls.Add(this.panelLogin);
            this.Controls.Add(this.panelRegister);
            this.Controls.Add(this.panelBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FoLInChat — Регистрация";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.panelRegister.ResumeLayout(false);
            this.panelRegister.PerformLayout();
            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBrand;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Panel panelRegister;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label lblLoginSubtitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblPasswordAuth;
        private System.Windows.Forms.Label lblloginAuth;
        private System.Windows.Forms.TextBox txtLoginAuth;
        private System.Windows.Forms.TextBox txtPasswordAuth;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnLoginAuth;
        private System.Windows.Forms.Button btnGoToRegister;
        private System.Windows.Forms.Button btnGoToLogin;
        private System.Windows.Forms.Label lblRegisterTitle;
        private System.Windows.Forms.Label lblRegisterSubtitle;
    }
}


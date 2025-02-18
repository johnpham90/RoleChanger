
namespace RoleChanger
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGrant = new System.Windows.Forms.Button();
            this.cmbRoles = new System.Windows.Forms.ComboBox();
            this.cmbBusinessUnit = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbUser = new System.Windows.Forms.ComboBox();
            this.User = new System.Windows.Forms.Label();
            this.cmbEnvironment = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnLoadEnvironment = new System.Windows.Forms.Button();
            this.lblProgressLoadEnv = new System.Windows.Forms.Label();
            this.lblProgressGrant = new System.Windows.Forms.Label();
            this.lstTeam = new System.Windows.Forms.ListBox();
            this.btnAssignTeam = new System.Windows.Forms.Button();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.chkKeepExistingRole = new System.Windows.Forms.CheckBox();
            this.btnUnassignTeam = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGrant
            // 
            this.btnGrant.Location = new System.Drawing.Point(96, 718);
            this.btnGrant.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.btnGrant.Name = "btnGrant";
            this.btnGrant.Size = new System.Drawing.Size(174, 109);
            this.btnGrant.TabIndex = 0;
            this.btnGrant.Text = "Grant Role";
            this.btnGrant.UseVisualStyleBackColor = true;
            this.btnGrant.Click += new System.EventHandler(this.btnGrant_Click);
            // 
            // cmbRoles
            // 
            this.cmbRoles.FormattingEnabled = true;
            this.cmbRoles.Location = new System.Drawing.Point(275, 509);
            this.cmbRoles.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.cmbRoles.Name = "cmbRoles";
            this.cmbRoles.Size = new System.Drawing.Size(1362, 37);
            this.cmbRoles.TabIndex = 1;
            // 
            // cmbBusinessUnit
            // 
            this.cmbBusinessUnit.FormattingEnabled = true;
            this.cmbBusinessUnit.Location = new System.Drawing.Point(275, 374);
            this.cmbBusinessUnit.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.cmbBusinessUnit.Name = "cmbBusinessUnit";
            this.cmbBusinessUnit.Size = new System.Drawing.Size(981, 37);
            this.cmbBusinessUnit.TabIndex = 1;
            this.cmbBusinessUnit.SelectedIndexChanged += new System.EventHandler(this.cmbBusinessUnit_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(65, 381);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Business Unit:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(89, 526);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "Role:";
            // 
            // cmbUser
            // 
            this.cmbUser.FormattingEnabled = true;
            this.cmbUser.Location = new System.Drawing.Point(275, 229);
            this.cmbUser.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.cmbUser.Name = "cmbUser";
            this.cmbUser.Size = new System.Drawing.Size(981, 37);
            this.cmbUser.TabIndex = 1;
            this.cmbUser.SelectedIndexChanged += new System.EventHandler(this.cmbUser_SelectedIndexChanged);
            // 
            // User
            // 
            this.User.AutoSize = true;
            this.User.Location = new System.Drawing.Point(89, 236);
            this.User.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.User.Name = "User";
            this.User.Size = new System.Drawing.Size(70, 29);
            this.User.TabIndex = 2;
            this.User.Text = "User:";
            // 
            // cmbEnvironment
            // 
            this.cmbEnvironment.FormattingEnabled = true;
            this.cmbEnvironment.Location = new System.Drawing.Point(275, 70);
            this.cmbEnvironment.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.cmbEnvironment.Name = "cmbEnvironment";
            this.cmbEnvironment.Size = new System.Drawing.Size(225, 37);
            this.cmbEnvironment.TabIndex = 1;
            this.cmbEnvironment.SelectedIndexChanged += new System.EventHandler(this.cmbBusinessUnit_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(65, 70);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Environment:";
            // 
            // btnLoadEnvironment
            // 
            this.btnLoadEnvironment.Location = new System.Drawing.Point(574, 65);
            this.btnLoadEnvironment.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.btnLoadEnvironment.Name = "btnLoadEnvironment";
            this.btnLoadEnvironment.Size = new System.Drawing.Size(352, 51);
            this.btnLoadEnvironment.TabIndex = 0;
            this.btnLoadEnvironment.Text = "Load Environment:";
            this.btnLoadEnvironment.UseVisualStyleBackColor = true;
            this.btnLoadEnvironment.Click += new System.EventHandler(this.btnLoadEnvironment_Click);
            // 
            // lblProgressLoadEnv
            // 
            this.lblProgressLoadEnv.AutoSize = true;
            this.lblProgressLoadEnv.Location = new System.Drawing.Point(989, 87);
            this.lblProgressLoadEnv.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblProgressLoadEnv.Name = "lblProgressLoadEnv";
            this.lblProgressLoadEnv.Size = new System.Drawing.Size(258, 29);
            this.lblProgressLoadEnv.TabIndex = 4;
            this.lblProgressLoadEnv.Text = "Loading.. Please Wait..";
            this.lblProgressLoadEnv.Visible = false;
            // 
            // lblProgressGrant
            // 
            this.lblProgressGrant.AutoSize = true;
            this.lblProgressGrant.Location = new System.Drawing.Point(714, 651);
            this.lblProgressGrant.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblProgressGrant.Name = "lblProgressGrant";
            this.lblProgressGrant.Size = new System.Drawing.Size(311, 29);
            this.lblProgressGrant.TabIndex = 4;
            this.lblProgressGrant.Text = "Working on it.. Please Wait..";
            this.lblProgressGrant.Visible = false;
            // 
            // lstTeam
            // 
            this.lstTeam.FormattingEnabled = true;
            this.lstTeam.ItemHeight = 29;
            this.lstTeam.Location = new System.Drawing.Point(1759, 84);
            this.lstTeam.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.lstTeam.Name = "lstTeam";
            this.lstTeam.Size = new System.Drawing.Size(1031, 1425);
            this.lstTeam.TabIndex = 5;
            this.lstTeam.SelectedIndexChanged += new System.EventHandler(this.lstTeam_SelectedIndexChanged);
            // 
            // btnAssignTeam
            // 
            this.btnAssignTeam.Location = new System.Drawing.Point(1518, 718);
            this.btnAssignTeam.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.btnAssignTeam.Name = "btnAssignTeam";
            this.btnAssignTeam.Size = new System.Drawing.Size(174, 99);
            this.btnAssignTeam.TabIndex = 6;
            this.btnAssignTeam.Text = "Assign Team";
            this.btnAssignTeam.UseVisualStyleBackColor = true;
            this.btnAssignTeam.Click += new System.EventHandler(this.btnAssignTeam_Click);
            // 
            // txtInfo
            // 
            this.txtInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfo.Location = new System.Drawing.Point(96, 973);
            this.txtInfo.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.txtInfo.Multiline = true;
            this.txtInfo.Name = "txtInfo";
            this.txtInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInfo.Size = new System.Drawing.Size(1614, 596);
            this.txtInfo.TabIndex = 7;
            this.txtInfo.TextChanged += new System.EventHandler(this.txtInfo_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1752, 20);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 29);
            this.label4.TabIndex = 2;
            this.label4.Text = "Teams:";
            // 
            // chkKeepExistingRole
            // 
            this.chkKeepExistingRole.AutoSize = true;
            this.chkKeepExistingRole.Checked = true;
            this.chkKeepExistingRole.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkKeepExistingRole.Location = new System.Drawing.Point(545, 757);
            this.chkKeepExistingRole.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.chkKeepExistingRole.Name = "chkKeepExistingRole";
            this.chkKeepExistingRole.Size = new System.Drawing.Size(262, 33);
            this.chkKeepExistingRole.TabIndex = 8;
            this.chkKeepExistingRole.Text = "Keep Existing Roles";
            this.chkKeepExistingRole.UseVisualStyleBackColor = true;
            // 
            // btnUnassignTeam
            // 
            this.btnUnassignTeam.Location = new System.Drawing.Point(1314, 718);
            this.btnUnassignTeam.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.btnUnassignTeam.Name = "btnUnassignTeam";
            this.btnUnassignTeam.Size = new System.Drawing.Size(174, 99);
            this.btnUnassignTeam.TabIndex = 9;
            this.btnUnassignTeam.Text = "UnAssign Team";
            this.btnUnassignTeam.UseVisualStyleBackColor = true;
            this.btnUnassignTeam.Click += new System.EventHandler(this.btnUnassignTeam_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(300, 718);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(180, 109);
            this.btnRemove.TabIndex = 10;
            this.btnRemove.Text = "Remove Role";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1314, 827);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(396, 136);
            this.button1.TabIndex = 11;
            this.button1.Text = "Release 1.0.0.0.2.0 Role Assignment tool";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2859, 1610);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnUnassignTeam);
            this.Controls.Add(this.chkKeepExistingRole);
            this.Controls.Add(this.txtInfo);
            this.Controls.Add(this.btnAssignTeam);
            this.Controls.Add(this.lstTeam);
            this.Controls.Add(this.lblProgressGrant);
            this.Controls.Add(this.lblProgressLoadEnv);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.User);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbEnvironment);
            this.Controls.Add(this.cmbUser);
            this.Controls.Add(this.cmbBusinessUnit);
            this.Controls.Add(this.cmbRoles);
            this.Controls.Add(this.btnLoadEnvironment);
            this.Controls.Add(this.btnGrant);
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "Dashboard";
            this.Text = "Role Changer Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGrant;
        private System.Windows.Forms.ComboBox cmbRoles;
        private System.Windows.Forms.ComboBox cmbBusinessUnit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbUser;
        private System.Windows.Forms.Label User;
        private System.Windows.Forms.ComboBox cmbEnvironment;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLoadEnvironment;
        private System.Windows.Forms.Label lblProgressLoadEnv;
        private System.Windows.Forms.Label lblProgressGrant;
        private System.Windows.Forms.ListBox lstTeam;
        private System.Windows.Forms.Button btnAssignTeam;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkKeepExistingRole;
        private System.Windows.Forms.Button btnUnassignTeam;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button button1;
    }
}
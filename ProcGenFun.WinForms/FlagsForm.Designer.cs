namespace ProcGenFun.WinForms
{
    partial class FlagsForm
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
            createFlagsButton = new System.Windows.Forms.Button();
            saveFlagButton = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // createFlagsButton
            // 
            createFlagsButton.Location = new System.Drawing.Point(12, 12);
            createFlagsButton.Name = "createFlagsButton";
            createFlagsButton.Size = new System.Drawing.Size(124, 54);
            createFlagsButton.TabIndex = 0;
            createFlagsButton.Text = "Create Flags";
            createFlagsButton.UseVisualStyleBackColor = true;
            createFlagsButton.Click += CreateFlagsButton_Click;
            // 
            // saveFlagButton
            // 
            saveFlagButton.Location = new System.Drawing.Point(142, 12);
            saveFlagButton.Name = "saveFlagButton";
            saveFlagButton.Size = new System.Drawing.Size(124, 54);
            saveFlagButton.TabIndex = 1;
            saveFlagButton.Text = "Save Flag";
            saveFlagButton.UseVisualStyleBackColor = true;
            saveFlagButton.Click += SaveFlagButton_Click;
            // 
            // FlagsForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 645);
            Controls.Add(saveFlagButton);
            Controls.Add(createFlagsButton);
            Text = "Flags";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button saveFlagButton;

        #endregion

        private Button createFlagsButton;
    }
}
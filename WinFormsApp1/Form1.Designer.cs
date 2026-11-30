namespace WinFormsApp1
{
    partial class FormGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGame));
            buttonPlus = new Button();
            buttonMulti = new Button();
            labelTarget = new Label();
            labelCurrent = new Label();
            labelCountSteps = new Label();
            buttonRandom = new Button();
            textBoxInput = new TextBox();
            buttonSetNum = new Button();
            buttonReset = new Button();
            SuspendLayout();
            // 
            // buttonPlus
            // 
            buttonPlus.AutoSize = true;
            buttonPlus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonPlus.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonPlus.Image = (Image)resources.GetObject("buttonPlus.Image");
            buttonPlus.ImageAlign = ContentAlignment.TopCenter;
            buttonPlus.Location = new Point(74, 33);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(153, 141);
            buttonPlus.TabIndex = 0;
            buttonPlus.UseVisualStyleBackColor = true;
            buttonPlus.Click += buttonPlus_Click;
            // 
            // buttonMulti
            // 
            buttonMulti.AutoSize = true;
            buttonMulti.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonMulti.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonMulti.Image = (Image)resources.GetObject("buttonMulti.Image");
            buttonMulti.Location = new Point(489, 33);
            buttonMulti.Name = "buttonMulti";
            buttonMulti.Size = new Size(156, 137);
            buttonMulti.TabIndex = 1;
            buttonMulti.UseVisualStyleBackColor = true;
            buttonMulti.Click += buttonMulti_Click;
            // 
            // labelTarget
            // 
            labelTarget.AutoSize = true;
            labelTarget.BackColor = Color.Red;
            labelTarget.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTarget.Location = new Point(320, 29);
            labelTarget.Name = "labelTarget";
            labelTarget.Size = new Size(49, 40);
            labelTarget.TabIndex = 2;
            labelTarget.Text = "15";
            // 
            // labelCurrent
            // 
            labelCurrent.AutoSize = true;
            labelCurrent.BackColor = Color.MistyRose;
            labelCurrent.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelCurrent.Location = new Point(320, 79);
            labelCurrent.Name = "labelCurrent";
            labelCurrent.Size = new Size(33, 40);
            labelCurrent.TabIndex = 3;
            labelCurrent.Text = "1";
            // 
            // labelCountSteps
            // 
            labelCountSteps.AutoSize = true;
            labelCountSteps.BackColor = Color.Gold;
            labelCountSteps.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelCountSteps.Location = new Point(12, 396);
            labelCountSteps.Name = "labelCountSteps";
            labelCountSteps.Size = new Size(191, 45);
            labelCountSteps.TabIndex = 4;
            labelCountSteps.Text = "Steps: None";
            // 
            // buttonRandom
            // 
            buttonRandom.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRandom.Location = new Point(74, 293);
            buttonRandom.Name = "buttonRandom";
            buttonRandom.Size = new Size(167, 85);
            buttonRandom.TabIndex = 5;
            buttonRandom.Text = "Single Number";
            buttonRandom.UseVisualStyleBackColor = true;
            buttonRandom.Click += buttonRandom_Click;
            // 
            // textBoxInput
            // 
            textBoxInput.Location = new Point(281, 273);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(183, 23);
            textBoxInput.TabIndex = 7;
            // 
            // buttonSetNum
            // 
            buttonSetNum.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSetNum.Location = new Point(281, 322);
            buttonSetNum.Name = "buttonSetNum";
            buttonSetNum.Size = new Size(183, 56);
            buttonSetNum.TabIndex = 8;
            buttonSetNum.Text = "Set Number";
            buttonSetNum.UseVisualStyleBackColor = true;
            buttonSetNum.Click += buttonSetNum_Click;
            // 
            // buttonReset
            // 
            buttonReset.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonReset.Location = new Point(540, 313);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(181, 65);
            buttonReset.TabIndex = 9;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormGame
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonReset);
            Controls.Add(buttonSetNum);
            Controls.Add(textBoxInput);
            Controls.Add(buttonRandom);
            Controls.Add(labelCountSteps);
            Controls.Add(labelCurrent);
            Controls.Add(labelTarget);
            Controls.Add(buttonMulti);
            Controls.Add(buttonPlus);
            Name = "FormGame";
            Text = "Plusik";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonPlus;
        private Button buttonMulti;
        private Label labelTarget;
        private Label labelCurrent;
        private Label labelCountSteps;
        private EventHandler labelTarget_Click;
        private Button buttonRandom;
        private Button buttonReset;
        private TextBox textBoxInput;
        private Button buttonSetNum;
    }
}

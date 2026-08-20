namespace drawing_Csharp_Project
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
            btnRectangle = new Button();
            SuspendLayout();
            // 
            // btnRectangle
            // 
            btnRectangle.Location = new Point(633, 38);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(129, 44);
            btnRectangle.TabIndex = 0;
            btnRectangle.Text = "Draw Rectangle";
            btnRectangle.UseVisualStyleBackColor = true;
            btnRectangle.Click += btnRectangle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRectangle);
            Name = "Form1";
            Text = "Drawing Demo";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRectangle;
    }
}

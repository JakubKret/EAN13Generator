namespace GeneratorKodow;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnGenEan = new System.Windows.Forms.Button();
        txtInput = new System.Windows.Forms.TextBox();
        pictureBoxBarcode = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)pictureBoxBarcode).BeginInit();
        SuspendLayout();
        // 
        // btnGenEan
        // 
        btnGenEan.Location = new System.Drawing.Point(46, 224);
        btnGenEan.Name = "btnGenEan";
        btnGenEan.Size = new System.Drawing.Size(136, 25);
        btnGenEan.TabIndex = 0;
        btnGenEan.Text = "Generuj EAN-13";
        btnGenEan.UseVisualStyleBackColor = true;
        btnGenEan.Click += btnGenEan_Click;
        // 
        // txtInput
        // 
        txtInput.Location = new System.Drawing.Point(37, 149);
        txtInput.Name = "txtInput";
        txtInput.Size = new System.Drawing.Size(155, 23);
        txtInput.TabIndex = 1;
        // 
        // pictureBoxBarcode
        // 
        pictureBoxBarcode.Location = new System.Drawing.Point(333, 41);
        pictureBoxBarcode.Name = "pictureBoxBarcode";
        pictureBoxBarcode.Size = new System.Drawing.Size(342, 284);
        pictureBoxBarcode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBoxBarcode.TabIndex = 2;
        pictureBoxBarcode.TabStop = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(pictureBoxBarcode);
        Controls.Add(txtInput);
        Controls.Add(btnGenEan);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)pictureBoxBarcode).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button btnGenEan;
    private System.Windows.Forms.TextBox txtInput;
    private System.Windows.Forms.PictureBox pictureBoxBarcode;

    #endregion
}

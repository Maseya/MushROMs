namespace MushROMs.Win.Dialogs.BaseForms;

partial class SelectAreaForm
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
        btnOk = new Button();
        btnCancel = new Button();
        trvSelectArea = new TreeView();
        SuspendLayout();
        // 
        // btnOk
        // 
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOk.DialogResult = DialogResult.OK;
        btnOk.Enabled = false;
        btnOk.Location = new Point(159, 567);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(75, 23);
        btnOk.TabIndex = 1;
        btnOk.Text = "&OK";
        btnOk.UseVisualStyleBackColor = true;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(240, 567);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(75, 23);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "&Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // trvSelectArea
        // 
        trvSelectArea.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        trvSelectArea.Location = new Point(12, 12);
        trvSelectArea.Name = "trvSelectArea";
        trvSelectArea.Size = new Size(303, 549);
        trvSelectArea.TabIndex = 0;
        trvSelectArea.AfterSelect += SelectArea_AfterSelect;
        trvSelectArea.MouseDoubleClick += SelectArea_MouseDoubleClick;
        // 
        // SelectAreaForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(327, 602);
        Controls.Add(trvSelectArea);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SelectAreaForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        SizeGripStyle = SizeGripStyle.Hide;
        Text = "Select Level";
        ResumeLayout(false);
    }

    #endregion

    private Button btnOk;
    private Button btnCancel;
    private TreeView trvSelectArea;
}
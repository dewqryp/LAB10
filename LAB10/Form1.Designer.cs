using System.Drawing;
using System.Windows.Forms;

namespace LAB10;

public partial class Form1
{
    private System.ComponentModel.IContainer? components;
    private TabControl tabControlMain = null!;
    private TabPage tabPageBasics = null!;
    private TabPage tabPageControls = null!;
    private TabPage tabPageQuestionnaire = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabControlMain = new TabControl();
        tabPageBasics = new TabPage();
        tabPageControls = new TabPage();
        tabPageQuestionnaire = new TabPage();
        tabControlMain.SuspendLayout();
        SuspendLayout();
        //
        // tabControlMain
        //
        tabControlMain.Controls.Add(tabPageBasics);
        tabControlMain.Controls.Add(tabPageControls);
        tabControlMain.Controls.Add(tabPageQuestionnaire);
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.Name = "tabControlMain";
        tabControlMain.SelectedIndex = 0;
        tabControlMain.TabIndex = 0;
        //
        // tabPageBasics
        //
        tabPageBasics.Name = "tabPageBasics";
        tabPageBasics.Padding = new Padding(3);
        tabPageBasics.TabIndex = 0;
        tabPageBasics.Text = "Основы";
        tabPageBasics.UseVisualStyleBackColor = true;
        //
        // tabPageControls
        //
        tabPageControls.Name = "tabPageControls";
        tabPageControls.Padding = new Padding(3);
        tabPageControls.TabIndex = 1;
        tabPageControls.Text = "Элементы управления";
        tabPageControls.UseVisualStyleBackColor = true;
        //
        // tabPageQuestionnaire
        //
        tabPageQuestionnaire.Name = "tabPageQuestionnaire";
        tabPageQuestionnaire.Padding = new Padding(3);
        tabPageQuestionnaire.TabIndex = 2;
        tabPageQuestionnaire.Text = "Анкета участника";
        tabPageQuestionnaire.UseVisualStyleBackColor = true;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 760);
        Controls.Add(tabControlMain);
        MinimumSize = new Size(760, 600);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "LAB10 — Windows Forms";
        tabControlMain.ResumeLayout(false);
        ResumeLayout(false);
    }
}

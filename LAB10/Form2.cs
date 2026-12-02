using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using System.Windows.Forms;

namespace LAB10
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        

        private void button_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            int.TryParse(textBox1.Text, out int num1);
            int.TryParse(textBox2.Text, out int num2);
            int res = 0;
            switch (clicked.Name)
            {
                case "buttonPlus":
                    int sum = num1 + num2;
                    res = sum;
                    break;
                case "button2":
                    int min = num1 - num2;
                    res = min;
                    break;
                default:
                    break;
            }
            label1.Text = "Результат: " + res.ToString();
        }
    }
}

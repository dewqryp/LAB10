namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBoxEvent.Items.Add("Викторина 'ДЖЕМ'");
            comboBoxEvent.Items.Add("Турнир 'Золотая кегля'");
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            if (name.Length == 0)
            {
                MessageBox.Show(
                    "Введите имя.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxAge.Text, out int age))
            {
                MessageBox.Show(
                    "Введите возраст целым числом.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (age < 0 || age > 120)
            {
                MessageBox.Show(
                    "Возраст должен быть от 0 до 120.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxEvent.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите мероприятие.",
                    "Ошибка выбора",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string format = "";
            if (radioInperson.Checked)
            {
                format = "Очно";
            }
            else if (radioOnline.Checked)
            {
                format = "Онлайн";
            }
            else
            {
                MessageBox.Show(
                    "Выберите формат участия.",
                    "Ошибка выбора",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            string notifications = "";
            if (checkBoxNotifications.Checked)
            {
                notifications = "Да";
            }
            else
            {
                notifications = "Нет";
            }

            labelResult.Text = "Участник: " + textBoxName.Text + "\n" +
                       "Возраст: " + age.ToString() + "\n" +
                       "Мероприятие: " + comboBoxEvent.SelectedItem.ToString() + "\n" +
                       "Формат: " + format + "\n" +
                       "Включить уведомления: " + notifications;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Text = "";
            textBoxAge.Text = "";
            comboBoxEvent.SelectedItem = null;
            radioInperson.Checked = false;
            radioOnline.Checked = false;
            checkBoxNotifications.Checked = false;
            labelResult.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace LAB10;

public partial class Form1 : Form
{
    private readonly TextBox textBoxName = new() { Name = "textBoxName" };
    private readonly TextBox textBoxCity = new() { Name = "textBoxCity" };
    private readonly TextBox textBoxAge = new() { Name = "textBoxAge" };
    private readonly ComboBox comboBoxSubject = new() { Name = "comboBoxSubject" };
    private readonly CheckBox checkBoxNotifications = new() { Name = "checkBoxNotifications" };
    private readonly CheckBox checkBoxSound = new() { Name = "checkBoxSound" };
    private readonly CheckBox checkBoxDarkTheme = new() { Name = "checkBoxDarkTheme" };
    private readonly RadioButton radioButtonDelivery = new() { Name = "radioButtonDelivery" };
    private readonly RadioButton radioButtonPickup = new() { Name = "radioButtonPickup" };
    private readonly RadioButton radioButtonInPerson = new() { Name = "radioButtonInPerson" };
    private readonly RadioButton radioButtonOnline = new() { Name = "radioButtonOnline" };
    private readonly Label labelMessage = new() { Name = "labelMessage" };
    private readonly Label labelCity = new() { Name = "labelCity" };
    private readonly Label labelCount = new() { Name = "labelCount" };
    private readonly Label labelDate = new() { Name = "labelDate" };
    private readonly Label labelSettings = new() { Name = "labelSettings" };
    private readonly Label labelMethod = new() { Name = "labelMethod" };
    private readonly Label labelSubject = new() { Name = "labelSubject" };
    private readonly Label labelAge = new() { Name = "labelAge" };
    private readonly Label labelQuestionnaireResult = new() { Name = "labelQuestionnaireResult" };
    private int clickCount;

    public Form1()
    {
        InitializeComponent();
        BuildBasicsPage();
        BuildControlsPage();
        BuildQuestionnairePage();
    }

    private void BuildBasicsPage()
    {
        var content = CreatePageContent(tabPageBasics);

        var greetingSection = CreateSection("TextBox, Label и Button — приветствие", 150);
        var greetingRows = CreateRows(greetingSection, 3);
        AddEntry(greetingRows, 0, "Ваше имя:", textBoxName);
        AddFullRow(greetingRows, 1, CreateActionRow(
            CreateButton("buttonShow", "Показать приветствие", buttonShow_Click)));
        ConfigureOutput(labelMessage, "Здесь появится приветствие.");
        AddFullRow(greetingRows, 2, labelMessage);
        content.Controls.Add(greetingSection);

        var citySection = CreateSection("TextBox — ввод и проверка города", 135);
        var cityRows = CreateRows(citySection, 3);
        AddEntry(cityRows, 0, "Ваш город:", textBoxCity);
        AddFullRow(cityRows, 1, CreateActionRow(
            CreateButton("buttonCity", "Показать город", buttonCity_Click)));
        ConfigureOutput(labelCity, "Введите город и нажмите кнопку.");
        AddFullRow(cityRows, 2, labelCity);
        content.Controls.Add(citySection);

        var counterSection = CreateSection("Button — обработчик Click и счётчик", 120);
        var counterRows = CreateRows(counterSection, 2);
        AddFullRow(counterRows, 0, CreateActionRow(
            CreateButton("buttonCount", "Увеличить счётчик", buttonCount_Click)));
        ConfigureOutput(labelCount, "Нажатий: 0");
        AddFullRow(counterRows, 1, labelCount);
        content.Controls.Add(counterSection);

        var dateSection = CreateSection("Label — отображение текущей даты и времени", 120);
        var dateRows = CreateRows(dateSection, 2);
        AddFullRow(dateRows, 0, CreateActionRow(
            CreateButton("buttonDate", "Показать дату и время", buttonDate_Click)));
        ConfigureOutput(labelDate, string.Empty);
        labelDate.Visible = false;
        AddFullRow(dateRows, 1, labelDate);
        content.Controls.Add(dateSection);
    }

    private void BuildControlsPage()
    {
        var content = CreatePageContent(tabPageControls);

        var settingsSection = CreateSection("CheckBox — настройки уведомлений", 175);
        var settingsRows = CreateRows(settingsSection, 3);
        checkBoxNotifications.Name = "checkBoxNotifications";
        checkBoxNotifications.Text = "Получать уведомления";
        checkBoxSound.Name = "checkBoxSound";
        checkBoxSound.Text = "Включить звуковые сигналы";
        checkBoxDarkTheme.Name = "checkBoxDarkTheme";
        checkBoxDarkTheme.Text = "Использовать тёмную тему";
        AddFullRow(settingsRows, 0, CreateActionRow(
            checkBoxNotifications, checkBoxSound, checkBoxDarkTheme));
        AddFullRow(settingsRows, 1, CreateActionRow(
            CreateButton("buttonSettings", "Применить настройки", buttonSettings_Click)));
        ConfigureOutput(labelSettings, "Настройки ещё не применены.");
        AddFullRow(settingsRows, 2, labelSettings);
        content.Controls.Add(settingsSection);

        var methodSection = CreateSection("RadioButton — выбор способа", 145);
        var methodRows = CreateRows(methodSection, 3);
        radioButtonDelivery.Name = "radioButtonDelivery";
        radioButtonDelivery.Text = "Доставка";
        radioButtonPickup.Name = "radioButtonPickup";
        radioButtonPickup.Text = "Самовывоз";
        AddFullRow(methodRows, 0, CreateActionRow(radioButtonDelivery, radioButtonPickup));
        AddFullRow(methodRows, 1, CreateActionRow(
            CreateButton("buttonMethod", "Показать выбор", buttonMethod_Click)));
        ConfigureOutput(labelMethod, "Способ пока не выбран.");
        AddFullRow(methodRows, 2, labelMethod);
        content.Controls.Add(methodSection);

        var subjectSection = CreateSection("ComboBox — выбор мероприятия", 145);
        var subjectRows = CreateRows(subjectSection, 3);
        comboBoxSubject.Name = "comboBoxSubject";
        comboBoxSubject.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSubject.Items.AddRange(new object[]
        {
            "Конференция",
            "Мастер-класс",
            "Вебинар"
        });
        AddEntry(subjectRows, 0, "Мероприятие:", comboBoxSubject);
        AddFullRow(subjectRows, 1, CreateActionRow(
            CreateButton("buttonSubject", "Показать мероприятие", buttonSubject_Click)));
        ConfigureOutput(labelSubject, "Выберите мероприятие.");
        AddFullRow(subjectRows, 2, labelSubject);
        content.Controls.Add(subjectSection);

        var ageSection = CreateSection("int.TryParse и MessageBox — проверка возраста", 145);
        var ageRows = CreateRows(ageSection, 3);
        AddEntry(ageRows, 0, "Возраст:", textBoxAge);
        AddFullRow(ageRows, 1, CreateActionRow(
            CreateButton("buttonAge", "Проверить возраст", buttonAge_Click)));
        ConfigureOutput(labelAge, "Возраст ещё не проверен.");
        AddFullRow(ageRows, 2, labelAge);
        content.Controls.Add(ageSection);
    }

    private void BuildQuestionnairePage()
    {
        var content = CreatePageContent(tabPageQuestionnaire);
        var section = CreateSection("Регистрация участника мероприятия", 420);
        var rows = CreateRows(section, 7);
        rows.RowStyles[5] = new RowStyle(SizeType.Percent, 100);

        var nameInput = new TextBox { Name = "textBoxParticipantName", Dock = DockStyle.Fill };
        var ageInput = new TextBox { Name = "textBoxParticipantAge", Dock = DockStyle.Fill };
        var eventInput = new ComboBox
        {
            Name = "comboBoxParticipantEvent",
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        eventInput.Items.AddRange(new object[]
        {
            "Конференция",
            "Мастер-класс",
            "Вебинар"
        });

        AddEntry(rows, 0, "Имя участника:", nameInput);
        AddEntry(rows, 1, "Возраст:", ageInput);
        AddEntry(rows, 2, "Мероприятие:", eventInput);

        radioButtonInPerson.Name = "radioButtonInPerson";
        radioButtonInPerson.Text = "Очно";
        radioButtonOnline.Name = "radioButtonOnline";
        radioButtonOnline.Text = "Онлайн";
        AddEntry(rows, 3, "Формат участия:", CreateActionRow(
            radioButtonInPerson, radioButtonOnline));

        var notificationChoice = new CheckBox
        {
            Name = "checkBoxParticipantNotifications",
            Text = "Согласен получать уведомления",
            AutoSize = true
        };
        AddEntry(rows, 4, "Уведомления:", notificationChoice);
        ConfigureOutput(labelQuestionnaireResult, "Заполните анкету и нажмите «Отправить».");
        AddFullRow(rows, 5, labelQuestionnaireResult);

        var actions = CreateActionRow(
            CreateButton("buttonSubmit", "Отправить анкету",
                (_, _) => SubmitQuestionnaire(nameInput, ageInput, eventInput, notificationChoice)),
            CreateButton("buttonClear", "Очистить", (_, _) =>
                ClearQuestionnaire(nameInput, ageInput, eventInput, notificationChoice)));
        AddFullRow(rows, 6, actions);
        content.Controls.Add(section);
    }

    private void buttonShow_Click(object? sender, EventArgs e)
    {
        var name = textBoxName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(
                "Введите имя.",
                "Проверка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            textBoxName.Focus();
            return;
        }

        labelMessage.Text = $"Здравствуйте, {name}!";
    }

    private void buttonCity_Click(object? sender, EventArgs e)
    {
        var city = textBoxCity.Text.Trim();
        if (string.IsNullOrWhiteSpace(city))
        {
            labelCity.Text = "Введите название города.";
            textBoxCity.Focus();
            return;
        }

        labelCity.Text = $"Ваш город: {city}";
    }

    private void buttonCount_Click(object? sender, EventArgs e)
    {
        clickCount++;
        labelCount.Text = $"Нажатий: {clickCount}";
    }

    private void buttonDate_Click(object? sender, EventArgs e)
    {
        labelDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        labelDate.Visible = true;
    }

    private void buttonSettings_Click(object? sender, EventArgs e)
    {
        var choices = new[]
        {
            checkBoxNotifications.Checked ? "уведомления включены" : "уведомления выключены",
            checkBoxSound.Checked ? "звук включён" : "звук выключен",
            checkBoxDarkTheme.Checked ? "тёмная тема включена" : "тёмная тема выключена"
        };

        labelSettings.Text = $"Настройки: {string.Join("; ", choices)}.";
    }

    private void buttonMethod_Click(object? sender, EventArgs e)
    {
        if (radioButtonDelivery.Checked)
        {
            labelMethod.Text = "Выбран способ: доставка.";
        }
        else if (radioButtonPickup.Checked)
        {
            labelMethod.Text = "Выбран способ: самовывоз.";
        }
        else
        {
            labelMethod.Text = "Сначала выберите способ.";
        }
    }

    private void buttonSubject_Click(object? sender, EventArgs e)
    {
        if (comboBoxSubject.SelectedItem is null)
        {
            labelSubject.Text = "Сначала выберите мероприятие.";
            return;
        }

        labelSubject.Text = $"Вы выбрали: {comboBoxSubject.SelectedItem}.";
    }

    private void buttonAge_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(textBoxAge.Text, out var age))
        {
            MessageBox.Show(
                "Введите возраст целым числом.",
                "Некорректный ввод",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            textBoxAge.Focus();
            return;
        }

        if (age < 0 || age > 120)
        {
            MessageBox.Show(
                "Возраст должен быть от 0 до 120.",
                "Некорректный возраст",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            textBoxAge.Focus();
            return;
        }

        labelAge.Text = $"Возраст: {age}";
    }

    private void SubmitQuestionnaire(
        TextBox nameInput,
        TextBox ageInput,
        ComboBox eventInput,
        CheckBox notificationChoice)
    {
        var name = nameInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowQuestionnaireError("Введите имя участника.", nameInput);
            return;
        }

        if (!int.TryParse(ageInput.Text, out var age))
        {
            ShowQuestionnaireError("Введите возраст целым числом.", ageInput);
            return;
        }

        if (age < 0 || age > 120)
        {
            ShowQuestionnaireError("Возраст должен быть от 0 до 120.", ageInput);
            return;
        }

        if (eventInput.SelectedItem is null)
        {
            MessageBox.Show(
                "Выберите мероприятие.",
                "Анкета участника",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            eventInput.Focus();
            return;
        }

        if (!radioButtonInPerson.Checked && !radioButtonOnline.Checked)
        {
            MessageBox.Show(
                "Выберите формат участия.",
                "Анкета участника",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var attendance = radioButtonInPerson.Checked ? "очно" : "онлайн";
        var notifications = notificationChoice.Checked ? "согласен" : "не согласен";
        labelQuestionnaireResult.Text =
            $"Заявка отправлена: {name}, {age} лет; мероприятие — {eventInput.SelectedItem}; " +
            $"участие — {attendance}; уведомления — {notifications}.";
    }

    private static void ShowQuestionnaireError(string message, Control control)
    {
        MessageBox.Show(
            message,
            "Анкета участника",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        control.Focus();
    }

    private void ClearQuestionnaire(
        TextBox nameInput,
        TextBox ageInput,
        ComboBox eventInput,
        CheckBox notificationChoice)
    {
        nameInput.Clear();
        ageInput.Clear();
        eventInput.SelectedIndex = -1;
        radioButtonInPerson.Checked = false;
        radioButtonOnline.Checked = false;
        notificationChoice.Checked = false;
        labelQuestionnaireResult.Text = "Заполните анкету и нажмите «Отправить».";
        nameInput.Focus();
    }

    private static FlowLayoutPanel CreatePageContent(TabPage page)
    {
        var content = new FlowLayoutPanel
        {
            AutoScroll = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(10),
            WrapContents = false
        };
        page.Controls.Add(content);
        return content;
    }

    private static GroupBox CreateSection(string title, int height)
    {
        return new GroupBox
        {
            Text = title,
            Width = 940,
            Height = height,
            Padding = new Padding(10),
            Margin = new Padding(5, 5, 5, 10)
        };
    }

    private static TableLayoutPanel CreateRows(GroupBox section, int rowCount)
    {
        var rows = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = rowCount,
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var row = 0; row < rowCount; row++)
        {
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        }

        section.Controls.Add(rows);
        return rows;
    }

    private static void AddEntry(TableLayoutPanel rows, int row, string caption, Control input)
    {
        var label = new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false
        };
        input.Margin = new Padding(3, 4, 3, 4);
        rows.Controls.Add(label, 0, row);
        rows.Controls.Add(input, 1, row);
    }

    private static void AddFullRow(TableLayoutPanel rows, int row, Control control)
    {
        control.Margin = new Padding(3, 4, 3, 4);
        rows.Controls.Add(control, 0, row);
        rows.SetColumnSpan(control, 2);
    }

    private static FlowLayoutPanel CreateActionRow(params Control[] controls)
    {
        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0)
        };
        row.Controls.AddRange(controls);
        return row;
    }

    private static Button CreateButton(string name, string text, EventHandler handler)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(140, 28),
            UseVisualStyleBackColor = true
        };
        button.Click += handler;
        return button;
    }

    private static void ConfigureOutput(Label label, string text)
    {
        label.Text = text;
        label.AutoSize = true;
        label.MaximumSize = new Size(850, 0);
        label.Padding = new Padding(2, 5, 2, 2);
        label.Anchor = AnchorStyles.Left;
    }
}

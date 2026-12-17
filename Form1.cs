namespace UchetPoseshchaemosti
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            string fullName = Microsoft.VisualBasic.Interaction
                .InputBox("Введите ФИО студента:", "Добавление студента")
                .Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                return;
            }

            using (var connection = UchetPoseshchaemosti.Data.Database.GetConnection())
            {
                using var command = connection.CreateCommand();

                command.CommandText =
                    "INSERT INTO Students (FullName) VALUES ($fullName);";

                command.Parameters.AddWithValue("$fullName", fullName);
                command.ExecuteNonQuery();

                using var idCommand = connection.CreateCommand();
                idCommand.CommandText = "SELECT last_insert_rowid();";

                long studentId = (long)idCommand.ExecuteScalar()!;

                int rowIndex = dataGridView1.Rows.Add();

                dataGridView1.Rows[rowIndex].Cells["Number"].Value = rowIndex + 1;
                dataGridView1.Rows[rowIndex].Cells["StudentName"].Value = fullName;
                dataGridView1.Rows[rowIndex].Tag = studentId;
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Выберите студента для удаления.");
                return;
            }

            var row = dataGridView1.CurrentRow;

            if (row.Tag == null)
            {
                MessageBox.Show("Не удалось определить студента.");
                return;
            }

            long studentId = Convert.ToInt64(row.Tag);

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранного студента?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            using (var connection = UchetPoseshchaemosti.Data.Database.GetConnection())
            {
                using var command = connection.CreateCommand();

                command.CommandText = "DELETE FROM Students WHERE Id = $id;";
                command.Parameters.AddWithValue("$id", studentId);

                command.ExecuteNonQuery();
            }

            dataGridView1.Rows.Remove(row);

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (!dataGridView1.Rows[i].IsNewRow)
                {
                    dataGridView1.Rows[i].Cells["Number"].Value = i + 1;
                }
            }

            MessageBox.Show("Студент успешно удалён.");
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            string attendanceDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Проверка заполненности отметок у всех студентов.
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow || row.Tag == null)
                {
                    continue;
                }

                object? statusValue = row.Cells["AttendanceStatus"].Value;

                if (statusValue == null ||
                    string.IsNullOrWhiteSpace(statusValue.ToString()))
                {
                    MessageBox.Show(
                        "Выберите статус посещаемости для каждого студента.",
                        "Не все отметки заполнены",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
return;
                }
            }

            // Сохранение всех отметок в одной транзакции.
            using (var connection = UchetPoseshchaemosti.Data.Database.GetConnection())
            using (var transaction = connection.BeginTransaction())
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Tag == null)
                    {
                        continue;
                    }

                    long studentId = Convert.ToInt64(row.Tag);
                    string status = row.Cells["AttendanceStatus"].Value!.ToString()!;

                    using var command = connection.CreateCommand();

                    command.Transaction = transaction;

                    command.CommandText = @"
                        INSERT INTO Attendance (StudentId, AttendanceDate, Status)
                        VALUES ($studentId, $attendanceDate, $status)
                        ON CONFLICT (StudentId, AttendanceDate)
                        DO UPDATE SET Status = excluded.Status;
                    ";

                    command.Parameters.AddWithValue("$studentId", studentId);
                    command.Parameters.AddWithValue("$attendanceDate", attendanceDate);
                    command.Parameters.AddWithValue("$status", status);

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }

            MessageBox.Show("Посещаемость успешно сохранена.");
        }

        private void btnShowAttendance_Click(object sender, EventArgs e)
        {
            string attendanceDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            int number = 1;
            int presentCount = 0;
            int absentCount = 0;
            int lateCount = 0;
            int unmarkedCount = 0;

            dataGridView1.Rows.Clear();

            using (var connection = UchetPoseshchaemosti.Data.Database.GetConnection())
            {
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    SELECT Students.Id, Students.FullName, Attendance.Status
                    FROM Students
                    LEFT JOIN Attendance
                        ON Students.Id = Attendance.StudentId
                        AND Attendance.AttendanceDate = $attendanceDate
                    ORDER BY Students.FullName;
                ";

                command.Parameters.AddWithValue("$attendanceDate", attendanceDate);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    long studentId = reader.GetInt64(0);
                    string fullName = reader.GetString(1);

                    string? status = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2);

                    if (status == null)
                    {
                        unmarkedCount++;
                    }
                    else if (status == "Присутствовал")
                    {
                        presentCount++;
                    }
                    else if (status == "Отсутствовал")
                    {
                        absentCount++;
                    }
                    else if (status == "Опоздал")
                    {
                        lateCount++;
                    }

                    int rowIndex = dataGridView1.Rows.Add();

                    dataGridView1.Rows[rowIndex].Cells["Number"].Value = number;
                    dataGridView1.Rows[rowIndex].Cells["StudentName"].Value = fullName;
                    dataGridView1.Rows[rowIndex].Cells["AttendanceStatus"].Value = status;

                    dataGridView1.Rows[rowIndex].Tag = studentId;

                    number++;
                }
            }

            MessageBox.Show(
$"Посещаемость за {dateTimePicker1.Value:dd.MM.yyyy}\n\n" +
                $"Присутствовали: {presentCount}\n" +
                $"Отсутствовали: {absentCount}\n" +
                $"Опоздали: {lateCount}\n" +
                $"Без отметки: {unmarkedCount}\n\n" +
                $"Всего студентов: {number - 1}",
                "Итоги посещаемости",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}

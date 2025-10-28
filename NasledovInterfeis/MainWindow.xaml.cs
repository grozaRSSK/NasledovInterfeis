using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Student;

namespace NasledovInterfeis
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<StudentRSSK> _students;

        public MainWindow()
        {
            InitializeComponent();
            _students = new List<StudentRSSK>();
            InitializeTestData();
        }

        private void InitializeTestData() // Инициализация 
        {
            _students.Add(new StudentRSSK("Никита", "Захаров", 18, 2345678));
            _students.Add(new StudentRSSK("Максим", "Кузнецов", 19, 8765432));
            _students.Add(new StudentRSSK("Андрей", "Громов", 18, 1234567));
            UpdateStudentsList();
        }

        private void UpdateStudentsList() // Обновление списка в ListBox
        {
            lstStudents.ItemsSource = null;
            lstStudents.ItemsSource = _students;
        }

        private void BtnCreateStudent_Click(object sender, RoutedEventArgs e)  // Кнопка "Создать студента"
        {
            try
            {
                StudentRSSK student = new StudentRSSK(
                    txtFirstName.Text,
                    txtLastName.Text,
                    int.Parse(txtAge.Text),
                     int.Parse(txtStudentId.Text)
                );

                _students.Add(student);
                UpdateStudentsList();
                txtStudentInfo.Text = student.GetInfo();
                MessageBox.Show("Студент успешно создан!");
            }
            catch 
            {
                MessageBox.Show("Ошибка при создании студента!");
            }
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            txtStudentId.Clear();
        }

        private void BtnCompare_Click(object sender, RoutedEventArgs e)  // Kнопкa "Сравнить" IComparable
        {
            List<StudentRSSK> selectedStudents = lstStudents.SelectedItems.Cast<StudentRSSK>().ToList(); // получение списка студентов 
            if (selectedStudents.Count != 2)
            {
                MessageBox.Show("Для сравнения нужно выбрать ровно 2 студента!");
                return;
            }

            try
            {
                StudentRSSK student1 = selectedStudents[0];
                StudentRSSK student2 = selectedStudents[1];
                string result = $"Сравнение студентов:\n";
                result += $"1. {student1.Last} {student1.First} (ID: {student1.StudentId})\n";
                result += $"2. {student2.Last} {student2.First} (ID: {student2.StudentId})\n\n";
                int comparisonResult = student1.CompareTo(student2);
                if (comparisonResult == 0)
                {
                    result += "Студенты имеют одинаковые фамилии";
                }
                else if (comparisonResult < 0)
                {
                    result += $"Студент {student1.Last} {student1.First} идет раньше чем\n {student2.Last} {student2.First} в алфавитном порядке";
                }
                else
                {
                    result += $"Студент {student1.Last} {student1.First} идет позже чем\n {student2.Last} {student2.First} в алфавитном порядке";
                }
                txtComparison.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сравнении: {ex.Message}");
            }
        }

        private void BtnClone_Click(object sender, RoutedEventArgs e) // Kнопкa "Клонировать"  ICloneable
        {
            if (lstStudents.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента для клонирования");
                return;
            }
            try
            {
                StudentRSSK original = (StudentRSSK)lstStudents.SelectedItem;
                StudentRSSK clone = (StudentRSSK)original.Clone();
                StudentRSSK modifiedClone = new StudentRSSK(
                clone.First + " (клон)",
                    clone.Last,
                    clone.Age,
                    clone.StudentId + 1000000
                );
                _students.Add(modifiedClone);
                UpdateStudentsList();
                txtCloning.Text = $"Оригинал:\n{original.GetInfo()}\n\n";
                txtCloning.Text += $"Клон:\n{modifiedClone.GetInfo()}";
                MessageBox.Show("Студент успешно клонирован!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при клонировании: {ex.Message}");
            }
        }

 
        private void BtnSort_Click(object sender, RoutedEventArgs e) // Kнопкa "Сортировать"  IComparable
        {
            if (_students.Count == 0)
            {
                MessageBox.Show("Нет студентов для сортировки");
                return;
            }
            try
            {
                _students.Sort();
                UpdateStudentsList();
                MessageBox.Show("Список студентов отсортирован по фамилии!");
            }
            catch 
            {
                MessageBox.Show("Ошибка при сортировке! ");
            }
        }

        private void Выход_Click(object sender, RoutedEventArgs e)  // Выход
        {
            this.Close(); 
        }

        private void Опрограмме_Click(object sender, RoutedEventArgs e) // Кнопка О программе
        {
            MessageBox.Show("Выполнил Громов Андрей Васильевич, Вариант - 6, Реализовать расчет задачи: " +
                "\r\nСоздать интерфейсы – человек и печать (для формирования информации об \r\nобъекте)."+
                "\r\nСоздать класс – студент. Класс должен включать конструкторы функцию для формирования строки информации о студенте."+
                "\r\nСравнение производить по фамилии.");
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e) // Кнопка посхалка
        {
            if (myImage.Visibility == Visibility.Visible)
            {
                myImage.Visibility = Visibility.Collapsed;
            }
            else
            {
                myImage.Visibility = Visibility.Visible;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e) // Чистка TEXBOX слева
        {
            txtStudentInfo.Clear();
            txtComparison.Clear();
            txtCloning.Clear();
        }

        private void DeletButton_Click(object sender, RoutedEventArgs e) // Кнопка удаление студента
        {
            if (lstStudents.SelectedItem != null)
            {
                StudentRSSK selectedStudent = (StudentRSSK)lstStudents.SelectedItem;  // получение выбранного студента
                _students.Remove(selectedStudent);
                lstStudents.ItemsSource = null;
                lstStudents.ItemsSource = _students;
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления!");
            }
        }
    }
}
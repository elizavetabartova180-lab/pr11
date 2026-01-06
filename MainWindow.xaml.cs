using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr11
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Student> students = new List<Student>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeStudents();
        }

        private void InitializeStudents()
        {
            students.Add(new Student("Аликин", "Лев", "Александрович"));
            students.Add(new Student("Бартова", "Елизавета", "Юрьевна"));
            students.Add(new Student("Белослудцева", "Яна", "Сергеевна"));
            students.Add(new Student("Богданов", "Вадим", "Игоревич"));
            students.Add(new Student("Братчиков", "Максим", "Викторович"));
            students.Add(new Student("Гафмуллин", "Марсель", "Рамилевич"));
            students.Add(new Student("Гафмуллин", "Эльдар", "Рамилевич"));
            students.Add(new Student("Гончарова", "Анастасия", "Андреевна"));
            students.Add(new Student("Григорьев", "Роман", "Олегович"));
            students.Add(new Student("Закурин", "Данил", "Владимирович"));
            students.Add(new Student("Казаков", "Михаил", "Алексеевич"));
            students.Add(new Student("Климов", "Степан", "Петрович"));
            students.Add(new Student("Князев", "Арсений", "Вадимович"));
            students.Add(new Student("Коневский", "Богдан", "Иванович"));
            students.Add(new Student("Котылко", "Анастасия", "Владимировна"));
            students.Add(new Student("Крюков", "Матвей", "Сергеевич"));
            students.Add(new Student("Мацкевич", "Влад", "Денисович"));
            students.Add(new Student("Мыльников", "Михаил", "Анатольевич"));
            students.Add(new Student("Осенников", "Евгений", "Валерьевич"));
            students.Add(new Student("Пешин", "Григорий", "Георгиевич"));
            students.Add(new Student("Сабитов", "Назир", "Рашидович"));
            students.Add(new Student("Смертина", "Екатерина", "Павловна"));
            students.Add(new Student("Ходжиев", "Дамир", "Рустамович"));
            students.Add(new Student("Цой", "Кирилл", "Витальевич"));
            students.Add(new Student("Шаповалов", "Дмитрий", "Иванович"));
            students.Add(new Student("Шашин", "Алексей", "Николаевич"));
            students.Add(new Student("Ширинкин", "Иван", "Степанович"));
        }

        private string DisplayStudents(List<Student> studentList)
        {
            return DisplayStudents(studentList, ",");
        }

        private string DisplayStudents(List<Student> studentList, string separator)
        {
            List<string> fullNames = new List<string>();
            foreach (var student in studentList)
            {
                fullNames.Add($"{student.LastName} {student.FirstName} {student.MiddleName}");
            }
            return string.Join(separator + " ", fullNames);
        }

        private void ShowCommaBtn_Click(object sender, RoutedEventArgs e)
        {
            string result = DisplayStudents(students);
            OutputTextBlock.Text = result;
        }

        private void ShowCustomBtn_Click(object sender, RoutedEventArgs e)
        {
            string separator = SeparatorTextBox.Text.Trim();
            if (string.IsNullOrEmpty(separator)) separator = ",";

            string result = DisplayStudents(students, separator);
            OutputTextBlock.Text = result;
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            OutputTextBlock.Text = "";
        }
    }

    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        public Student(string lastName, string firstName, string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }
    }
}

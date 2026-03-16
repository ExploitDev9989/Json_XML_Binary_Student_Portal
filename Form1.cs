using System.Text.Json;
using System.Xml.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        List<Student> students = new List<Student>();
        Student student;
        string jsonpath = @"C:\Users\miguels main pc\Desktop\New folder (2)\CCAD22json.txt";
        string xmlpath = @"C:\Users\miguels main pc\Desktop\New folder (2)\CCAD22json.xml";
        string binarypath = @"C:\Users\miguels main pc\Desktop\New folder (2)\CCAD22binary.bin";

        public Form1()
        {
            AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
            Student s1 = new Student { StudentId = 1, FirstName = "Miguel", Age = 25, GPA = 4 };
            Student s2 = new Student { StudentId = 2, FirstName = "Alex", Age = 22, GPA = 3 };
            Student s3 = new Student { StudentId = 3, FirstName = "Sarah", Age = 21, GPA = 3.8f };
            students.Add(s1);
            students.Add(s2);
            students.Add(s3);
            InitializeComponent();
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            student = new Student()
            {
                StudentId = int.Parse(txtId.Text),
                FirstName = txtName.Text,
                Age = int.Parse(txtAge.Text),
                GPA = float.Parse(txtGPA.Text)
            };
            students.Add(student);

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;

            MessageBox.Show("Student added successfully");



        }

        private void btnJSONSer_Click(object sender, EventArgs e)
        {
            if (File.Exists(jsonpath))
            {
                File.Delete(jsonpath);
            }

            FileStream fs = new FileStream(jsonpath, FileMode.Create, FileAccess.Write);
            JsonSerializer.Serialize(fs, students);
            fs.Close();
            MessageBox.Show("Student object Serialized to JSON successfully");


        }

        private void btnDSer_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream(jsonpath, FileMode.Open, FileAccess.Read))
            {
                students = JsonSerializer.Deserialize<List<Student>>(fs);
            }

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;

            MessageBox.Show("Students deserialized from JSON successfully!");
        }

        private void btnXMLSer_Click(object sender, EventArgs e)
        {
            if (File.Exists(xmlpath))
            {
                File.Delete(xmlpath);
            }

            FileStream fs = new FileStream(xmlpath, FileMode.CreateNew, FileAccess.Write);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Student>));
            xmlSerializer.Serialize(fs, students);
            fs.Close();
            MessageBox.Show("Student object Serialized to XML successfully");



        }

        private void btnXMLDSer_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(xmlpath, FileMode.Open, FileAccess.Read);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Student));
            var obj = (Student)xmlSerializer.Deserialize(fs);
            MessageBox.Show($"Student object deserialized from XML successfully!\nID: {obj.StudentId}\nName: {obj.FirstName}\nAge: {obj.Age}\nGPA: {obj.GPA}");
            fs.Close();
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            dgvStudents.DataSource = students;
        }

        private void btnBiSer_Click(object sender, EventArgs e)
        {
            if(File.Exists(binarypath))
            {
                File.Delete(binarypath);
            }
            using (FileStream fs = new FileStream(binarypath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(students.Count);

                foreach (Student s in students)
                {
                    writer.Write(s.StudentId);
                    writer.Write(s.FirstName);
                    writer.Write(s.Age);
                    writer.Write(s.GPA);
                }
            }

            MessageBox.Show("Students serialized to Binary successfully!");
        }
            

        private void btnBiDeSer_Click(object sender, EventArgs e)
        {

            students.Clear();

            using (FileStream fs = new FileStream(binarypath, FileMode.Open, FileAccess.Read))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                int count = reader.ReadInt32();

                for (int i = 0; i < count; i++)
                {
                    Student s = new Student
                    {
                        StudentId = reader.ReadInt32(),
                        FirstName = reader.ReadString(),
                        Age = reader.ReadInt32(),
                        GPA = reader.ReadSingle()
                    };

                    students.Add(s);
                }
            }

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;

            MessageBox.Show("Students deserialized from Binary successfully!");
        }
    }
}


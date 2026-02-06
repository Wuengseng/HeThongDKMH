using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace He_Thong_DKMH
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

    }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            SearchCourses searchCourses = new SearchCourses();
            pn_search_courses.Controls.Clear();
            pn_search_courses.Controls.Add(searchCourses);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            course_register course_Register = new course_register();
            pn_search_courses.Controls.Clear();
            pn_search_courses.Controls.Add(course_Register);
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void pn_search_courses_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

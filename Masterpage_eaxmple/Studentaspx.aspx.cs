using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Masterpage_eaxmple
{
    public partial class Studentaspx : System.Web.UI.Page
    {

        List<Students> GetStudents()
        {
            return new List<Students>
            {
                new Students{EnrollmentNo=101, name="Aarav Shah",  Department="CE", Semester=3, City="Ahmedabad", Marks=78},
                new Students{EnrollmentNo=102, name="Diya Patel",  Department="IT", Semester=5, City="Surat",     Marks=85},
                new Students{EnrollmentNo=103, name="Kabir Mehta", Department="ME", Semester=1, City="Rajkot",    Marks=62},
                new Students{EnrollmentNo=104, name="Isha Joshi",  Department="CE", Semester=5, City="Ahmedabad", Marks=91},
                new Students{EnrollmentNo=105, name="Rohan Desai", Department="IT", Semester=3, City="Vadodara",  Marks=55},
                new Students{EnrollmentNo=106, name="Meera Nair",  Department="CE", Semester=7, City="Surat",     Marks=88},
                new Students{EnrollmentNo=107, name="Neel Trivedi",Department="ME", Semester=3, City="Ahmedabad", Marks=70},
                new Students{EnrollmentNo=108, name="Sara Khan",   Department="IT", Semester=7, City="Rajkot",    Marks=95},
                new Students{EnrollmentNo=109, name="Yash Pandya", Department="CE", Semester=1, City="Vadodara",  Marks=48},
                new Students{EnrollmentNo=110, name="Tanvi Rao",   Department="IT", Semester=5, City="Ahmedabad", Marks=80}
            };
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (!IsPostBack)
            {
                gvStudents.DataSource = GetStudents();
                gvStudents.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            List<Students> students = GetStudents();

            if(ddlDept.SelectedValue != "")
            {
                students = students.Where(s => s.Department == ddlDept.SelectedValue).ToList();
            }

            if(ddlSem.SelectedValue != "")
            {
                int sem = int.Parse(ddlSem.SelectedValue);
                students = students.Where(s => s.Semester == sem).ToList();
            }

            if(txtCity.Text.Trim() != "")
            {
                string city = txtCity.Text.Trim().ToLower();
                students = students.Where(s => s.City.ToLower() == city).ToList();
            }

            if(txtMarks.Text.Trim() != "")
            {
                int marks = int.Parse(txtMarks.Text);
                students = students.Where(s => s.Marks >= marks).ToList();
            }


            var result = students.Select(s => new
            {
                s.EnrollmentNo,
                s.name,
                s.Department,
                s.Semester,
                s.City,
                s.Marks
            }).ToList();

            if (result.Count == 0)
                lblMsg.Text = "No records found.";
            else
                lblMsg.Text = "";

            gvStudents.DataSource = result;
            gvStudents.DataBind();

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlDept.SelectedIndex = 0;
            ddlSem.SelectedIndex = 0;
            txtCity.Text = "";
            txtMarks.Text = "";
            lblMsg.Text = "";


            gvStudents.DataSource = GetStudents();
            gvStudents.DataBind();
        }
    }
}
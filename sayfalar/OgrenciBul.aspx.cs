using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
	public partial class OgrenciBul : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				LoadStudentList();
			}
		}

		protected void SearchButton_Click(object sender, EventArgs e)
		{
			string searchQuery = SearchBox.Text.Trim();
			LoadStudentList(searchQuery);
		}

		private void LoadStudentList(string searchQuery = "")
		{
			DataSet1TableAdapters.TBL_OGRENCITableAdapter dt = new DataSet1TableAdapters.TBL_OGRENCITableAdapter();
			var studentTable = dt.OgrenciListesi();

			var studentList = studentTable.AsEnumerable().Select(row => new
			{
				OGRID = row["OGRID"].ToString(),
				NUMARA = row["NUMARA"].ToString(),
				OGRAD = row["OGRAD"].ToString(),
				OGRSOYAD = row["OGRSOYAD"].ToString(),
				OGRTEL = row["OGRTEL"].ToString(),
				OGRMAIL = row["OGRMAIL"].ToString(),
				OGRSIFRE = row["OGRSIFRE"].ToString()
			}).ToList();

			if (!string.IsNullOrEmpty(searchQuery))
			{
				studentList = studentList.Where(student =>
					student.OGRAD.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0 ||
					student.NUMARA.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
			}

			Repeater1.DataSource = studentList;
			Repeater1.DataBind();
		}
	}
}

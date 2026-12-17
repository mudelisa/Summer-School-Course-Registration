using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace WebApplication2
{
	public partial class OgrenciDersler : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				LoadDersler();
			}
		}

		private void LoadDersler()
		{
			int studentId = GetCurrentStudentId(); // Öğrenci ID'sini al

			using (SqlConnection conn = new SqlConnection("Data Source=IREMSASUS;Initial Catalog=Web;" +
				                                       "Integrated Security=True;TrustServerCertificate=True"))
			{
				conn.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT D.DERSID, D.DERSAD FROM TBL_OGRENCI_DERSLER" +
					     " OD INNER JOIN TBL_DERSLER D ON OD.DERSID = D.DERSID WHERE OD.OGRENCIID = @OGRENCIID", conn))
				{
					cmd.Parameters.AddWithValue("@OGRENCIID", studentId);
					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						DataTable dt = new DataTable();
						da.Fill(dt);
						RepeaterOgrenciDersler.DataSource = dt;
						RepeaterOgrenciDersler.DataBind();
					}
				}
			}
		}

		// Mevcut öğrencinin ID'sini al (kendi doğrulamanıza göre implement edebilirsiniz)
		private int GetCurrentStudentId()
		{
			// Burada oturumdan veya başka bir kaynaktan öğrenci ID'sini alabilirsiniz
			return 2; // Bu sadece bir örnek. Gerçek uygulamada oturumdan alınabilir.
		}
	}
}

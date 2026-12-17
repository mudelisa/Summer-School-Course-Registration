using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace WebApplication2
{
	public partial class DersKayit : System.Web.UI.Page
	{
		// Sayfa yüklendiğinde ders listesini getirir
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				LoadDersListesi();
			}
		}

		// Dersleri yükleme ve Repeater'a bağlama
		private void LoadDersListesi()
		{
			DataSet1TableAdapters.TBL_DERSLERTableAdapter dt = new DataSet1TableAdapters.TBL_DERSLERTableAdapter();
			RepeaterDersler.DataSource = dt.DersListesi(); // TBL_DERSLER tablosundan dersleri alıyoruz
			RepeaterDersler.DataBind();
		}

		// Öğrenci bir ders seçtiğinde çalışacak metot
		protected void btnSec_Click(object sender, EventArgs e)
		{
			Button btnSecilenDers = (Button)sender;
			byte dersId = Convert.ToByte(btnSecilenDers.CommandArgument);

			// Mevcut öğrencinin ID'sini al
			int studentId = GetCurrentStudentId();
			lblMessage.Text = $"Kontrol edilen öğrenci ID'si: {studentId}"; // Öğrenci ID'sini göster

			// Öğrencinin varlığını kontrol et
			bool studentExists = CheckStudentExists(studentId);
			lblMessage.Text += $"<br>Öğrenci var mı: {studentExists}"; // Öğrenci varlığını göster

			if (studentExists)
			{
				// Öğrencinin bu derse zaten kayıtlı olup olmadığını kontrol et
				bool alreadyEnrolled = CheckIfAlreadyEnrolled(studentId, dersId);

				if (!alreadyEnrolled)
				{
					// Seçilen dersin kontenjanını kontrol et
					DataSet1TableAdapters.TBL_DERSLERTableAdapter dt = new DataSet1TableAdapters.TBL_DERSLERTableAdapter();
					var dersTable = dt.GetDersById(dersId);

					if (dersTable.Rows.Count > 0)
					{
						var dersRow = dersTable.Rows[0];
						int kontenjan = Convert.ToInt32(dersRow["KONTENJAN"]);

						if (kontenjan > 0)
						{
							// Kontenjan varsa, öğrenciyi bu derse kaydet
							dt.OgrenciDersEkle(dersId, studentId);

							// Kontenjanı bir azaltıyoruz
							dt.UpdateDers(kontenjan - 1, dersId);

							lblMessage.Text += "<br>Ders başarıyla kaydedildi.";
						}
						else
						{
							lblMessage.Text += "<br>Bu dersin kontenjanı dolmuş.";
						}
					}
					else
					{
						lblMessage.Text += "<br>Ders bulunamadı.";
					}
				}
				else
				{
					lblMessage.Text += "<br>Öğrenci bu derse zaten kayıtlı.";
				}
			}
			else
			{
				lblMessage.Text += "<br>Öğrenci bulunamadı.";
			}
		}

		// Öğrencinin varlığını kontrol eden metot
		private bool CheckStudentExists(int studentId)
		{
			using (SqlConnection conn = new SqlConnection("Data Source=IREMSASUS;Initial Catalog=Web;Integrated Security" +
				                                           "=True;TrustServerCertificate=True"))
			{
				conn.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TBL_OGRENCI WHERE OGRID = @OGRID", conn))
				{
					cmd.Parameters.AddWithValue("@OGRID", studentId);
					int count = (int)cmd.ExecuteScalar();
					return count > 0;
				}
			}
		}

		// Öğrencinin bu derse zaten kayıtlı olup olmadığını kontrol eden metot
		private bool CheckIfAlreadyEnrolled(int studentId, byte dersId)
		{
			using (SqlConnection conn = new SqlConnection("Data Source=IREMSASUS;Initial Catalog=Web;Integrated Security" +
				"                                     =True;TrustServerCertificate=True"))
			{
				conn.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TBL_OGRENCI_DERSLER WHERE OGRENCIID" +
					                                      " = @OGRENCIID AND DERSID = @DERSID", conn))
				{
					cmd.Parameters.AddWithValue("@OGRENCIID", studentId); // Sütun adı güncellendi
					cmd.Parameters.AddWithValue("@DERSID", dersId);
					int count = (int)cmd.ExecuteScalar();
					return count > 0;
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

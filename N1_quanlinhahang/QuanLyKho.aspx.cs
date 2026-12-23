using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;

namespace N1_quanlinhahang
{
    public partial class QuanLyKho : System.Web.UI.Page
    {
        private readonly KetNoiCSDL db = new KetNoiCSDL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void ThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);

            lblThongBao.CssClass = thanhCong
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";

            lblThongBao.Visible = true;
        }

        private bool LoadData()
        {
            try
            {
                string sql = @"
                    SELECT
                        masanpham,
                        tennl,
                        donvitinh,
                        muctoithieunl
                    FROM NGUYENLIEU
                    ORDER BY masanpham";

                gvKho.DataSource = db.LayDuLieu(sql);
                gvKho.DataBind();

                return true;
            }
            catch (SqlException)
            {
                ThongBao(
                    "Kh\u00f4ng t\u1ea3i \u0111\u01b0\u1ee3c " +
                    "danh s\u00e1ch. Ki\u1ec3m tra k\u1ebft n\u1ed1i " +
                    "SQL Server.",
                    false
                );

                return false;
            }
        }

        // Accept 5, 5.5 or 5,5. Thousands separators are not accepted.
        private bool ThuDocMucToiThieu(string text, out decimal ketQua)
        {
            ketQua = 0;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim();

            if (text.Contains(",") && text.Contains("."))
            {
                return false;
            }

            string chuanHoa = text.Replace(',', '.');

            bool hopLe = decimal.TryParse(
                chuanHoa,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out ketQua
            );

            return hopLe
                && ketQua >= 0
                && ketQua <= 99999999.99m
                && decimal.Round(ketQua, 2) == ketQua;
        }

        private bool DuLieuHopLe(
            string maSP,
            string tenNL,
            string donViTinh,
            string mucText,
            out decimal mucToiThieu)
        {
            mucToiThieu = 0;

            if (string.IsNullOrWhiteSpace(maSP) ||
                string.IsNullOrWhiteSpace(tenNL) ||
                string.IsNullOrWhiteSpace(donViTinh) ||
                maSP.Length > 20 ||
                tenNL.Length > 100 ||
                donViTinh.Length > 20)
            {
                ThongBao(
                    "Vui l\u00f2ng nh\u1eadp \u0111\u1ea7y \u0111\u1ee7 " +
                    "m\u00e3, t\u00ean v\u00e0 \u0111\u01a1n v\u1ecb " +
                    "t\u00ednh. M\u00e3 t\u1ed1i \u0111a 20 k\u00fd " +
                    "t\u1ef1, t\u00ean t\u1ed1i \u0111a 100 k\u00fd " +
                    "t\u1ef1, \u0111\u01a1n v\u1ecb t\u1ed1i \u0111a " +
                    "20 k\u00fd t\u1ef1.",
                    false
                );

                return false;
            }

            if (!ThuDocMucToiThieu(mucText, out mucToiThieu))
            {
                ThongBao(
                    "M\u1ee9c t\u1ed1i thi\u1ec3u ph\u1ea3i t\u1eeb " +
                    "0 \u0111\u1ebfn 99999999,99 v\u00e0 c\u00f3 " +
                    "t\u1ed1i \u0111a 2 ch\u1eef s\u1ed1 th\u1eadp ph\u00e2n.",
                    false
                );

                return false;
            }

            return true;
        }

        private void ThemThamSo(
            SqlCommand cmd,
            string maSP,
            string tenNL,
            string donViTinh,
            decimal mucToiThieu)
        {
            cmd.Parameters.Add(
                "@masanpham",
                SqlDbType.VarChar,
                20
            ).Value = maSP;

            cmd.Parameters.Add(
                "@tennl",
                SqlDbType.NVarChar,
                100
            ).Value = tenNL;

            cmd.Parameters.Add(
                "@donvitinh",
                SqlDbType.NVarChar,
                20
            ).Value = donViTinh;

            SqlParameter pMuc = cmd.Parameters.Add(
                "@muctoithieu",
                SqlDbType.Decimal
            );

            pMuc.Precision = 10;
            pMuc.Scale = 2;
            pMuc.Value = mucToiThieu;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text.Trim();
            string tenNL = txtTenNL.Text.Trim();
            string donViTinh = txtDVT.Text.Trim();

            decimal mucToiThieu;

            if (!DuLieuHopLe(
                maSP,
                tenNL,
                donViTinh,
                txtMucToiTheu.Text,
                out mucToiThieu))
            {
                return;
            }

            try
            {
                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        INSERT INTO NGUYENLIEU
                        (
                            masanpham,
                            tennl,
                            donvitinh,
                            muctoithieunl
                        )
                        VALUES
                        (
                            @masanpham,
                            @tennl,
                            @donvitinh,
                            @muctoithieu
                        )";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        ThemThamSo(
                            cmd,
                            maSP,
                            tenNL,
                            donViTinh,
                            mucToiThieu
                        );

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtMaSP.Text = "";
                txtTenNL.Text = "";
                txtDVT.Text = "";
                txtMucToiTheu.Text = "";

                gvKho.EditIndex = -1;

                if (LoadData())
                {
                    ThongBao(
                        "Th\u00eam nguy\u00ean li\u1ec7u " +
                        "th\u00e0nh c\u00f4ng.",
                        true
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ThongBao(
                        "M\u00e3 nguy\u00ean li\u1ec7u " +
                        "\u0111\u00e3 t\u1ed3n t\u1ea1i.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Kh\u00f4ng th\u1ec3 th\u00eam nguy\u00ean " +
                        "li\u1ec7u. Ki\u1ec3m tra d\u1eef li\u1ec7u " +
                        "v\u00e0 k\u1ebft n\u1ed1i.",
                        false
                    );
                }
            }
        }

        protected void gvKho_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvKho.EditIndex = e.NewEditIndex;
            LoadData();
        }

        protected void gvKho_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvKho.EditIndex = -1;
            LoadData();
        }

        protected void gvKho_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            string maSP =
                gvKho.DataKeys[e.RowIndex].Value.ToString();

            GridViewRow row = gvKho.Rows[e.RowIndex];

            TextBox txtTen =
                row.FindControl("txtSuaTenNL") as TextBox;

            TextBox txtDonVi =
                row.FindControl("txtSuaDVT") as TextBox;

            TextBox txtMuc =
                row.FindControl("txtSuaMucToiThieu") as TextBox;

            if (txtTen == null || txtDonVi == null || txtMuc == null)
            {
                ThongBao(
                    "Kh\u00f4ng t\u00ecm th\u1ea5y \u00f4 ch\u1ec9nh " +
                    "s\u1eeda. Ki\u1ec3m tra file QuanLyKho.aspx.",
                    false
                );

                return;
            }

            string tenNL = txtTen.Text.Trim();
            string donViTinh = txtDonVi.Text.Trim();

            decimal mucToiThieu;

            if (!DuLieuHopLe(
                maSP,
                tenNL,
                donViTinh,
                txtMuc.Text,
                out mucToiThieu))
            {
                return;
            }

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        UPDATE NGUYENLIEU
                        SET
                            tennl = @tennl,
                            donvitinh = @donvitinh,
                            muctoithieunl = @muctoithieu
                        WHERE masanpham = @masanpham";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        ThemThamSo(
                            cmd,
                            maSP,
                            tenNL,
                            donViTinh,
                            mucToiThieu
                        );

                        con.Open();
                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvKho.EditIndex = -1;

                if (!LoadData())
                {
                    return;
                }

                if (soDong > 0)
                {
                    ThongBao(
                        "C\u1eadp nh\u1eadt nguy\u00ean li\u1ec7u " +
                        "th\u00e0nh c\u00f4ng.",
                        true
                    );
                }
                else
                {
                    ThongBao(
                        "Kh\u00f4ng t\u00ecm th\u1ea5y " +
                        "nguy\u00ean li\u1ec7u.",
                        false
                    );
                }
            }
            catch (SqlException)
            {
                ThongBao(
                    "Kh\u00f4ng th\u1ec3 c\u1eadp nh\u1eadt. " +
                    "Ki\u1ec3m tra d\u1eef li\u1ec7u v\u00e0 " +
                    "k\u1ebft n\u1ed1i.",
                    false
                );
            }
        }

        protected void gvKho_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            string maSP =
                gvKho.DataKeys[e.RowIndex].Value.ToString();

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        DELETE FROM NGUYENLIEU
                        WHERE masanpham = @masanpham";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@masanpham",
                            SqlDbType.VarChar,
                            20
                        ).Value = maSP;

                        con.Open();
                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvKho.EditIndex = -1;

                if (!LoadData())
                {
                    return;
                }

                if (soDong > 0)
                {
                    ThongBao(
                        "X\u00f3a nguy\u00ean li\u1ec7u " +
                        "th\u00e0nh c\u00f4ng.",
                        true
                    );
                }
                else
                {
                    ThongBao(
                        "Kh\u00f4ng t\u00ecm th\u1ea5y " +
                        "nguy\u00ean li\u1ec7u.",
                        false
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ThongBao(
                        "Kh\u00f4ng th\u1ec3 x\u00f3a v\u00ec " +
                        "nguy\u00ean li\u1ec7u \u0111ang " +
                        "\u0111\u01b0\u1ee3c s\u1eed d\u1ee5ng.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Kh\u00f4ng th\u1ec3 x\u00f3a. " +
                        "Ki\u1ec3m tra k\u1ebft n\u1ed1i.",
                        false
                    );
                }
            }
        }
    }
}

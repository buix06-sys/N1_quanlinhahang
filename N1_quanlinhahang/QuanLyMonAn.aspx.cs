using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;

namespace N1_quanlinhahang
{
    public partial class QuanLyMonAn : System.Web.UI.Page
    {
        private readonly KetNoiCSDL db = new KetNoiCSDL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        // Hiển thị thông báo trên giao diện.
        private void ThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);

            lblThongBao.CssClass = thanhCong
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";

            lblThongBao.Visible = true;
        }

        // Tải danh sách món ăn.
        private void LoadData()
        {
            try
            {
                string sql = @"
                    SELECT
                        mamonan,
                        tenmonan,
                        dongia,
                        trangthaimonan,
                        madanhmuc
                    FROM MONAN
                    ORDER BY mamonan";

                gvMonAn.DataSource = db.LayDuLieu(sql);
                gvMonAn.DataBind();
            }
            catch (SqlException)
            {
                ThongBao(
                    "Không thể tải danh sách món ăn. " +
                    "Vui lòng kiểm tra kết nối SQL Server và cơ sở dữ liệu.",
                    false
                );
            }
        }

        // Chấp nhận giá dạng 45000 hoặc 45000,50.
        private bool ThuDocDonGia(string text, out decimal donGia)
        {
            text = (text ?? "").Trim();

            bool hopLe = decimal.TryParse(
                text,
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint,
                CultureInfo.GetCultureInfo("vi-VN"),
                out donGia
            );

            return hopLe
                && donGia >= 0
                && donGia <= 9999999999999999.99m
                && decimal.Round(donGia, 2) == donGia;
        }

        private void ThemThamSoDonGia(SqlCommand cmd, decimal donGia)
        {
            SqlParameter parameter =
                cmd.Parameters.Add("@dongia", SqlDbType.Decimal);

            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = donGia;
        }

        private bool DanhMucTonTai(SqlConnection con, string maDanhMuc)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM DANHMUC
                WHERE madanhmuc = @madanhmuc";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add(
                    "@madanhmuc",
                    SqlDbType.VarChar,
                    20
                ).Value = maDanhMuc;

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Thêm món ăn.
        protected void btnThem_Click(object sender, EventArgs e)
        {
            string maMon = txtMaMon.Text.Trim();
            string tenMon = txtTenMon.Text.Trim();
            string maDanhMuc = txtMaDM.Text.Trim();

            decimal donGia;

            if (string.IsNullOrWhiteSpace(maMon) ||
                string.IsNullOrWhiteSpace(tenMon) ||
                string.IsNullOrWhiteSpace(maDanhMuc))
            {
                ThongBao(
                    "Vui lòng nhập đầy đủ mã món, tên món và mã danh mục.",
                    false
                );
                return;
            }

            if (maMon.Length > 20 ||
                tenMon.Length > 100 ||
                maDanhMuc.Length > 20)
            {
                ThongBao("Thông tin nhập vượt quá độ dài cho phép.", false);
                return;
            }

            if (!ThuDocDonGia(txtDonGia.Text, out donGia))
            {
                ThongBao(
                    "Đơn giá không hợp lệ. Ví dụ: 45000 hoặc 45000,50.",
                    false
                );
                return;
            }

            try
            {
                using (SqlConnection con = db.LayKetNoi())
                {
                    con.Open();

                    if (!DanhMucTonTai(con, maDanhMuc))
                    {
                        ThongBao(
                            "Mã danh mục không tồn tại. Vui lòng kiểm tra lại.",
                            false
                        );
                        return;
                    }

                    const string sql = @"
                        INSERT INTO MONAN
                        (
                            mamonan,
                            tenmonan,
                            dongia,
                            trangthaimonan,
                            madanhmuc
                        )
                        VALUES
                        (
                            @mamonan,
                            @tenmonan,
                            @dongia,
                            @trangthaimonan,
                            @madanhmuc
                        )";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@mamonan",
                            SqlDbType.VarChar,
                            20
                        ).Value = maMon;

                        cmd.Parameters.Add(
                            "@tenmonan",
                            SqlDbType.NVarChar,
                            100
                        ).Value = tenMon;

                        ThemThamSoDonGia(cmd, donGia);

                        cmd.Parameters.Add(
                            "@trangthaimonan",
                            SqlDbType.NVarChar,
                            20
                        ).Value = "Đang bán";

                        cmd.Parameters.Add(
                            "@madanhmuc",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDanhMuc;

                        cmd.ExecuteNonQuery();
                    }
                }

                txtMaMon.Text = "";
                txtTenMon.Text = "";
                txtDonGia.Text = "";
                txtMaDM.Text = "";

                gvMonAn.EditIndex = -1;
                LoadData();

                ThongBao("Thêm món ăn thành công.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ThongBao(
                        "Mã món đã tồn tại. Vui lòng nhập mã khác.",
                        false
                    );
                }
                else if (ex.Number == 547)
                {
                    ThongBao(
                        "Mã danh mục không hợp lệ hoặc không còn tồn tại.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể thêm món ăn. Vui lòng kiểm tra kết nối " +
                        "và dữ liệu nhập.",
                        false
                    );
                }
            }
        }

        // Chuyển dòng sang chế độ sửa.
        protected void gvMonAn_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvMonAn.EditIndex = e.NewEditIndex;
            LoadData();
        }

        // Hủy sửa.
        protected void gvMonAn_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvMonAn.EditIndex = -1;
            LoadData();
        }

        // Lưu thay đổi.
        protected void gvMonAn_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvMonAn.Rows[e.RowIndex];

            string maMon =
                gvMonAn.DataKeys[e.RowIndex].Value.ToString();

            TextBox txtTen =
                (TextBox)row.FindControl("txtSuaTenMon");

            TextBox txtGia =
                (TextBox)row.FindControl("txtSuaDonGia");

            TextBox txtTrangThai =
                (TextBox)row.FindControl("txtSuaTrangThai");

            TextBox txtDanhMuc =
                (TextBox)row.FindControl("txtSuaMaDM");

            if (txtTen == null ||
                txtGia == null ||
                txtTrangThai == null ||
                txtDanhMuc == null)
            {
                ThongBao(
                    "Không tìm thấy ô chỉnh sửa. Hãy kiểm tra file ASPX.",
                    false
                );
                return;
            }

            string tenMon = txtTen.Text.Trim();
            string trangThai = txtTrangThai.Text.Trim();
            string maDanhMuc = txtDanhMuc.Text.Trim();

            decimal donGia;

            if (string.IsNullOrWhiteSpace(tenMon) ||
                string.IsNullOrWhiteSpace(trangThai) ||
                string.IsNullOrWhiteSpace(maDanhMuc))
            {
                ThongBao(
                    "Vui lòng nhập đầy đủ tên món, trạng thái và mã danh mục.",
                    false
                );
                return;
            }

            if (tenMon.Length > 100 ||
                trangThai.Length > 20 ||
                maDanhMuc.Length > 20)
            {
                ThongBao("Thông tin nhập vượt quá độ dài cho phép.", false);
                return;
            }

            if (!ThuDocDonGia(txtGia.Text, out donGia))
            {
                ThongBao(
                    "Đơn giá không hợp lệ. Ví dụ: 45000 hoặc 45000,50.",
                    false
                );
                return;
            }

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    con.Open();

                    if (!DanhMucTonTai(con, maDanhMuc))
                    {
                        ThongBao(
                            "Mã danh mục không tồn tại. Vui lòng kiểm tra lại.",
                            false
                        );
                        return;
                    }

                    const string sql = @"
                        UPDATE MONAN
                        SET
                            tenmonan = @tenmonan,
                            dongia = @dongia,
                            trangthaimonan = @trangthaimonan,
                            madanhmuc = @madanhmuc
                        WHERE mamonan = @mamonan";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@mamonan",
                            SqlDbType.VarChar,
                            20
                        ).Value = maMon;

                        cmd.Parameters.Add(
                            "@tenmonan",
                            SqlDbType.NVarChar,
                            100
                        ).Value = tenMon;

                        ThemThamSoDonGia(cmd, donGia);

                        cmd.Parameters.Add(
                            "@trangthaimonan",
                            SqlDbType.NVarChar,
                            20
                        ).Value = trangThai;

                        cmd.Parameters.Add(
                            "@madanhmuc",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDanhMuc;

                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvMonAn.EditIndex = -1;
                LoadData();

                if (soDong > 0)
                {
                    ThongBao("Cập nhật món ăn thành công.", true);
                }
                else
                {
                    ThongBao(
                        "Không tìm thấy món ăn. Có thể món đã bị xóa.",
                        false
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ThongBao(
                        "Mã danh mục không hợp lệ hoặc không còn tồn tại.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể cập nhật món ăn. Vui lòng kiểm tra lại dữ liệu.",
                        false
                    );
                }
            }
        }

        // Xóa món ăn.
        protected void gvMonAn_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            string maMon =
                gvMonAn.DataKeys[e.RowIndex].Value.ToString();

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    const string sql = @"
                        DELETE FROM MONAN
                        WHERE mamonan = @mamonan";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@mamonan",
                            SqlDbType.VarChar,
                            20
                        ).Value = maMon;

                        con.Open();
                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvMonAn.EditIndex = -1;
                LoadData();

                if (soDong > 0)
                {
                    ThongBao("Xóa món ăn thành công.", true);
                }
                else
                {
                    ThongBao(
                        "Không tìm thấy món ăn. Có thể món đã bị xóa.",
                        false
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ThongBao(
                        "Không thể xóa món ăn vì món đang được sử dụng " +
                        "trong dữ liệu liên quan.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể xóa món ăn. Vui lòng kiểm tra kết nối.",
                        false
                    );
                }
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;

namespace N1_quanlinhahang
{
    public partial class QuanLyDonHang : System.Web.UI.Page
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
                        d.madonhang,
                        d.ngaydonhang,
                        d.trangthaidonhang,
                        d.madatban,
                        b.maban,
                        d.makhachhang,
                        d.manhanvien
                    FROM DONHANG d
                    LEFT JOIN DATBAN b
                        ON d.madatban = b.madatban
                    ORDER BY d.ngaydonhang DESC, d.madonhang DESC";

                gvDonHang.DataSource = db.LayDuLieu(sql);
                gvDonHang.DataBind();

                return true;
            }
            catch (SqlException)
            {
                ThongBao(
                    "Không thể tải đơn hàng. Vui lòng kiểm tra kết nối SQL Server.",
                    false
                );

                return false;
            }
        }

        private bool MaHopLe(string ma)
        {
            return !string.IsNullOrWhiteSpace(ma)
                && ma.Length <= 20;
        }

        // Thêm đơn hàng.
        protected void btnThem_Click(object sender, EventArgs e)
        {
            string maDonHang = txtMaDH.Text.Trim();
            string maKhachHang = txtMaKH.Text.Trim();
            string maNhanVien = txtMaNV.Text.Trim();
            string maDatBan = txtMaDatBan.Text.Trim();

            if (!MaHopLe(maDonHang) ||
                !MaHopLe(maKhachHang) ||
                !MaHopLe(maNhanVien) ||
                !MaHopLe(maDatBan))
            {
                ThongBao(
                    "Vui lòng nhập đầy đủ các mã. Mỗi mã tối đa 20 ký tự.",
                    false
                );
                return;
            }

            try
            {
                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        INSERT INTO DONHANG
                        (
                            madonhang,
                            ngaydonhang,
                            trangthaidonhang,
                            ghichu,
                            manhanvien,
                            makhachhang,
                            madatban
                        )
                        VALUES
                        (
                            @madonhang,
                            GETDATE(),
                            N'Chờ xử lý',
                            NULL,
                            @manhanvien,
                            @makhachhang,
                            @madatban
                        )";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@madonhang",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDonHang;

                        cmd.Parameters.Add(
                            "@manhanvien",
                            SqlDbType.VarChar,
                            20
                        ).Value = maNhanVien;

                        cmd.Parameters.Add(
                            "@makhachhang",
                            SqlDbType.VarChar,
                            20
                        ).Value = maKhachHang;

                        cmd.Parameters.Add(
                            "@madatban",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDatBan;

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtMaDH.Text = "";
                txtMaKH.Text = "";
                txtMaNV.Text = "";
                txtMaDatBan.Text = "";

                gvDonHang.EditIndex = -1;

                if (LoadData())
                {
                    ThongBao("Thêm đơn hàng thành công.", true);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ThongBao(
                        "Mã đơn hàng đã tồn tại. Vui lòng nhập mã khác.",
                        false
                    );
                }
                else if (ex.Number == 547)
                {
                    ThongBao(
                        "Mã khách hàng, nhân viên hoặc đặt bàn không tồn tại.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể thêm đơn hàng. Vui lòng kiểm tra kết nối.",
                        false
                    );
                }
            }
        }

        protected void gvDonHang_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvDonHang.EditIndex = e.NewEditIndex;
            LoadData();
        }

        protected void gvDonHang_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvDonHang.EditIndex = -1;
            LoadData();
        }

        // Sửa khách hàng và nhân viên của đơn chưa thanh toán.
        protected void gvDonHang_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            string maDonHang =
                gvDonHang.DataKeys[e.RowIndex].Value.ToString();

            GridViewRow row = gvDonHang.Rows[e.RowIndex];

            TextBox txtKH =
                row.FindControl("txtSuaMaKH") as TextBox;

            TextBox txtNV =
                row.FindControl("txtSuaMaNV") as TextBox;

            if (txtKH == null || txtNV == null)
            {
                ThongBao(
                    "Không tìm thấy ô chỉnh sửa. Vui lòng kiểm tra file ASPX.",
                    false
                );
                return;
            }

            string maKH = txtKH.Text.Trim();
            string maNV = txtNV.Text.Trim();

            if (!MaHopLe(maKH) || !MaHopLe(maNV))
            {
                ThongBao(
                    "Vui lòng nhập mã khách hàng và mã nhân viên hợp lệ.",
                    false
                );
                return;
            }

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        UPDATE DONHANG
                        SET
                            makhachhang = @makhachhang,
                            manhanvien = @manhanvien
                        WHERE
                            madonhang = @madonhang
                            AND NOT EXISTS
                            (
                                SELECT 1
                                FROM THANHTOAN
                                WHERE madonhang = @madonhang
                            )";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@madonhang",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDonHang;

                        cmd.Parameters.Add(
                            "@makhachhang",
                            SqlDbType.VarChar,
                            20
                        ).Value = maKH;

                        cmd.Parameters.Add(
                            "@manhanvien",
                            SqlDbType.VarChar,
                            20
                        ).Value = maNV;

                        con.Open();
                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvDonHang.EditIndex = -1;

                if (!LoadData())
                {
                    return;
                }

                if (soDong > 0)
                {
                    ThongBao("Cập nhật đơn hàng thành công.", true);
                }
                else
                {
                    ThongBao(
                        "Đơn hàng không tồn tại hoặc đã có bản ghi thanh toán.",
                        false
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ThongBao(
                        "Mã khách hàng hoặc mã nhân viên không tồn tại.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể cập nhật đơn hàng. Vui lòng kiểm tra kết nối.",
                        false
                    );
                }
            }
        }

        // Ghi nhận thanh toán thủ công.
        protected void gvDonHang_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ThanhToan")
            {
                return;
            }

            int rowIndex;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out rowIndex
            ))
            {
                ThongBao("Không xác định được đơn hàng.", false);
                return;
            }

            if (rowIndex < 0 || rowIndex >= gvDonHang.DataKeys.Count)
            {
                ThongBao("Không xác định được đơn hàng.", false);
                return;
            }

            string maDonHang =
                gvDonHang.DataKeys[rowIndex].Value.ToString();

            string hinhThuc = ddlHinhThuc.SelectedValue;

            if (hinhThuc != "Tiền mặt" &&
                hinhThuc != "Chuyển khoản")
            {
                ThongBao("Phương thức thanh toán không hợp lệ.", false);
                return;
            }

            try
            {
                using (SqlConnection con = db.LayKetNoi())
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            string maNhanVien;
                            string trangThaiDon;

                            // Khóa đơn hàng trong lúc ghi nhận thanh toán.
                            string sqlDonHang = @"
                                SELECT
                                    manhanvien,
                                    trangthaidonhang
                                FROM DONHANG WITH (UPDLOCK, HOLDLOCK)
                                WHERE madonhang = @madonhang";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlDonHang, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@madonhang",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maDonHang;

                                using (SqlDataReader reader =
                                    cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new InvalidOperationException(
                                            "Đơn hàng không tồn tại."
                                        );
                                    }

                                    maNhanVien =
                                        Convert.ToString(reader["manhanvien"]);

                                    trangThaiDon =
                                        Convert.ToString(
                                            reader["trangthaidonhang"]
                                        );
                                }
                            }

                            if (trangThaiDon == "Đã thanh toán" ||
                                trangThaiDon == "Đã hủy")
                            {
                                throw new InvalidOperationException(
                                    "Đơn hàng đã thanh toán hoặc đã hủy."
                                );
                            }

                            // Kiểm tra đơn đã có bản ghi thanh toán chưa.
                            string sqlKiemTra = @"
                                SELECT COUNT(*)
                                FROM THANHTOAN WITH (UPDLOCK, HOLDLOCK)
                                WHERE madonhang = @madonhang";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlKiemTra, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@madonhang",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maDonHang;

                                int soBanGhi =
                                    Convert.ToInt32(cmd.ExecuteScalar());

                                if (soBanGhi > 0)
                                {
                                    throw new InvalidOperationException(
                                        "Đơn hàng đã có bản ghi thanh toán."
                                    );
                                }
                            }

                            // Tính tổng tiền từ chi tiết đơn hàng.
                            decimal tongTien;
                            int soChiTiet;
                            int soChiTietKhongHopLe;

                            string sqlTongTien = @"
                                SELECT
                                    COUNT(*) AS SoChiTiet,
                                    COALESCE(
                                        SUM(
                                            CAST(soluong AS decimal(18,2))
                                            * dongia
                                        ),
                                        0
                                    ) AS TongTien,
                                    COALESCE(
                                        SUM(
                                            CASE
                                                WHEN soluong <= 0 OR dongia < 0
                                                THEN 1
                                                ELSE 0
                                            END
                                        ),
                                        0
                                    ) AS SoKhongHopLe
                                FROM CHITIETDONHANG WITH (UPDLOCK, HOLDLOCK)
                                WHERE madonhang = @madonhang";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlTongTien, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@madonhang",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maDonHang;

                                using (SqlDataReader reader =
                                    cmd.ExecuteReader())
                                {
                                    reader.Read();

                                    soChiTiet =
                                        Convert.ToInt32(reader["SoChiTiet"]);

                                    tongTien =
                                        Convert.ToDecimal(reader["TongTien"]);

                                    soChiTietKhongHopLe =
                                        Convert.ToInt32(
                                            reader["SoKhongHopLe"]
                                        );
                                }
                            }

                            if (soChiTiet == 0)
                            {
                                throw new InvalidOperationException(
                                    "Đơn hàng chưa có món ăn. " +
                                    "Vui lòng thêm chi tiết trước khi thanh toán."
                                );
                            }

                            if (soChiTietKhongHopLe > 0 ||
                                tongTien <= 0 ||
                                tongTien > 9999999999999999.99m)
                            {
                                throw new InvalidOperationException(
                                    "Chi tiết đơn hàng hoặc tổng tiền không hợp lệ."
                                );
                            }

                            // Tạo mã ngắn phù hợp VARCHAR(20).
                            string maThanhToan =
                                "TT" +
                                Guid.NewGuid()
                                    .ToString("N")
                                    .Substring(0, 18)
                                    .ToUpperInvariant();

                            string maHoaDon =
                                "HD" +
                                Guid.NewGuid()
                                    .ToString("N")
                                    .Substring(0, 18)
                                    .ToUpperInvariant();

                            string sqlThanhToan = @"
                                INSERT INTO THANHTOAN
                                (
                                    mathanhtoan,
                                    mahoadon,
                                    ngayhoadon,
                                    tongtien,
                                    loaitt,
                                    tinhtrang,
                                    hinhthuc,
                                    sotien,
                                    ngaythanhtoan,
                                    trangthai,
                                    manhanvien,
                                    madonhang
                                )
                                VALUES
                                (
                                    @mathanhtoan,
                                    @mahoadon,
                                    GETDATE(),
                                    @tongtien,
                                    N'Thanh toán đủ',
                                    N'Đã xác nhận',
                                    @hinhthuc,
                                    @sotien,
                                    GETDATE(),
                                    N'Đã thanh toán',
                                    @manhanvien,
                                    @madonhang
                                )";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlThanhToan,
                                    con,
                                    transaction
                                ))
                            {
                                cmd.Parameters.Add(
                                    "@mathanhtoan",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maThanhToan;

                                cmd.Parameters.Add(
                                    "@mahoadon",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maHoaDon;

                                SqlParameter pTong =
                                    cmd.Parameters.Add(
                                        "@tongtien",
                                        SqlDbType.Decimal
                                    );

                                pTong.Precision = 18;
                                pTong.Scale = 2;
                                pTong.Value = tongTien;

                                SqlParameter pSoTien =
                                    cmd.Parameters.Add(
                                        "@sotien",
                                        SqlDbType.Decimal
                                    );

                                pSoTien.Precision = 18;
                                pSoTien.Scale = 2;
                                pSoTien.Value = tongTien;

                                cmd.Parameters.Add(
                                    "@hinhthuc",
                                    SqlDbType.NVarChar,
                                    30
                                ).Value = hinhThuc;

                                cmd.Parameters.Add(
                                    "@manhanvien",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNhanVien;

                                cmd.Parameters.Add(
                                    "@madonhang",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maDonHang;

                                cmd.ExecuteNonQuery();
                            }

                            string sqlCapNhat = @"
                                UPDATE DONHANG
                                SET trangthaidonhang = N'Đã thanh toán'
                                WHERE madonhang = @madonhang";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlCapNhat,
                                    con,
                                    transaction
                                ))
                            {
                                cmd.Parameters.Add(
                                    "@madonhang",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maDonHang;

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            if (LoadData())
                            {
                                ThongBao(
                                    "Đã ghi nhận thanh toán. Tổng tiền: " +
                                    tongTien.ToString("N0") + " đồng.",
                                    true
                                );
                            }
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (InvalidOperationException)
                            {
                                // Giao dịch không còn ở trạng thái hoạt động.
                            }

                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                ThongBao(ex.Message, false);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ThongBao(
                        "Không thể ghi nhận vì dữ liệu thanh toán bị trùng. " +
                        "Vui lòng tải lại trang và kiểm tra.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể ghi nhận thanh toán. " +
                        "Vui lòng kiểm tra kết nối và dữ liệu.",
                        false
                    );
                }
            }
        }

        // Xóa đơn hàng nếu không có dữ liệu liên quan.
        protected void gvDonHang_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            string maDonHang =
                gvDonHang.DataKeys[e.RowIndex].Value.ToString();

            try
            {
                int soDong;

                using (SqlConnection con = db.LayKetNoi())
                {
                    string sql = @"
                        DELETE FROM DONHANG
                        WHERE madonhang = @madonhang";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(
                            "@madonhang",
                            SqlDbType.VarChar,
                            20
                        ).Value = maDonHang;

                        con.Open();
                        soDong = cmd.ExecuteNonQuery();
                    }
                }

                gvDonHang.EditIndex = -1;

                if (!LoadData())
                {
                    return;
                }

                if (soDong > 0)
                {
                    ThongBao("Xóa đơn hàng thành công.", true);
                }
                else
                {
                    ThongBao(
                        "Không tìm thấy đơn hàng. Có thể đơn đã bị xóa.",
                        false
                    );
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ThongBao(
                        "Không thể xóa đơn vì đã có chi tiết hoặc dữ liệu thanh toán.",
                        false
                    );
                }
                else
                {
                    ThongBao(
                        "Không thể xóa đơn hàng. Vui lòng kiểm tra kết nối.",
                        false
                    );
                }
            }
        }
    }
}

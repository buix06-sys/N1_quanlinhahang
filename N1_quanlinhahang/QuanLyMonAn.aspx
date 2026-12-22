<%@ Page
    Title="Quản Lý Món Ăn"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyMonAn.aspx.cs"
    Inherits="N1_quanlinhahang.QuanLyMonAn" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <h3 class="mb-4 font-weight-bold text-white">
        <i class="fas fa-hamburger text-warning mr-2"></i>
        Quản Lý Thực Đơn Món Ăn
    </h3>

    <%-- Thông báo kết quả --%>
    <asp:Label
        ID="lblThongBao"
        runat="server"
        Visible="false"
        EnableViewState="false">
    </asp:Label>

    <%-- Form thêm món --%>
    <div class="card p-4 mb-4 shadow-sm">

        <h5 class="text-warning mb-3">
            Thêm Món Ăn Mới
        </h5>

        <div class="form-row">

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaMon"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20"
                    placeholder="Mã món (MA007)">
                </asp:TextBox>
            </div>

            <div class="col-md-3 mb-2">
                <asp:TextBox
                    ID="txtTenMon"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="100"
                    placeholder="Tên món ăn">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtDonGia"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20"
                    placeholder="Đơn giá, ví dụ: 45000">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaDM"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20"
                    placeholder="Mã danh mục (DM01)">
                </asp:TextBox>
            </div>

            <div class="col-md-3 mb-2">
                <asp:Button
                    ID="btnThem"
                    runat="server"
                    Text="Thêm Món"
                    CssClass="btn btn-warning btn-block font-weight-bold"
                    OnClick="btnThem_Click" />
            </div>

        </div>

        <small class="text-muted">
            Mã danh mục phải tồn tại trong bảng danh mục.
            Đơn giá nhập dạng 45000 hoặc 45000,50.
        </small>

    </div>

    <%-- Danh sách món ăn --%>
    <div class="card shadow-sm">
        <div class="card-body">

            <div class="table-responsive">

                <asp:GridView
                    ID="gvMonAn"
                    runat="server"
                    CssClass="table table-bordered table-hover table-striped"
                    AutoGenerateColumns="False"
                    DataKeyNames="mamonan"
                    EmptyDataText="Chưa có món ăn nào."
                    OnRowEditing="gvMonAn_RowEditing"
                    OnRowUpdating="gvMonAn_RowUpdating"
                    OnRowCancelingEdit="gvMonAn_RowCancelingEdit"
                    OnRowDeleting="gvMonAn_RowDeleting">

                    <Columns>

                        <asp:BoundField
                            DataField="mamonan"
                            HeaderText="Mã Món"
                            ReadOnly="True" />

                        <asp:TemplateField HeaderText="Tên Món Ăn">

                            <ItemTemplate>
                                <%#: Eval("tenmonan") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaTenMon"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    Text='<%# Bind("tenmonan") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Đơn Giá">

                            <ItemTemplate>
                                <%#: Eval("dongia", "{0:N0}") %> đ
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaDonGia"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("dongia", "{0:0.##}") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Trạng Thái">

                            <ItemTemplate>
                                <%#: Eval("trangthaimonan") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaTrangThai"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("trangthaimonan") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mã Danh Mục">

                            <ItemTemplate>
                                <%#: Eval("madanhmuc") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaMaDM"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("madanhmuc") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thao Tác">

                            <ItemTemplate>

                                <asp:LinkButton
                                    ID="btnSua"
                                    runat="server"
                                    CommandName="Edit"
                                    CssClass="btn btn-sm btn-warning mr-1"
                                    CausesValidation="false">
                                    Sửa
                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnXoa"
                                    runat="server"
                                    CommandName="Delete"
                                    CssClass="btn btn-sm btn-danger"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('Bạn có chắc muốn xóa món ăn này không?');">
                                    Xóa
                                </asp:LinkButton>

                            </ItemTemplate>

                            <EditItemTemplate>

                                <asp:LinkButton
                                    ID="btnLuu"
                                    runat="server"
                                    CommandName="Update"
                                    CssClass="btn btn-sm btn-success mr-1">
                                    Lưu
                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnHuy"
                                    runat="server"
                                    CommandName="Cancel"
                                    CausesValidation="false"
                                    CssClass="btn btn-sm btn-secondary">
                                    Hủy
                                </asp:LinkButton>

                            </EditItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>
    </div>

</asp:Content>

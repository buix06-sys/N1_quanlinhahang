<%@ Page
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyDonHang.aspx.cs"
    Inherits="N1_quanlinhahang.QuanLyDonHang" %>

<script runat="server">

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        // Text is written as Unicode escapes so the source file stays ASCII.
        txtMaDH.Attributes["placeholder"] =
            "M\u00e3 \u0111\u01a1n h\u00e0ng";

        txtMaKH.Attributes["placeholder"] =
            "M\u00e3 kh\u00e1ch h\u00e0ng";

        txtMaNV.Attributes["placeholder"] =
            "M\u00e3 nh\u00e2n vi\u00ean";

        txtMaDatBan.Attributes["placeholder"] =
            "M\u00e3 \u0111\u1eb7t b\u00e0n";

        btnThem.Text =
            "Th\u00eam \u0111\u01a1n h\u00e0ng";

        // The values match those checked in QuanLyDonHang.aspx.cs.
        ddlHinhThuc.Items.Clear();

        ddlHinhThuc.Items.Add(
            new System.Web.UI.WebControls.ListItem(
                "Ti\u1ec1n m\u1eb7t",
                "Ti\u1ec1n m\u1eb7t"
            )
        );

        ddlHinhThuc.Items.Add(
            new System.Web.UI.WebControls.ListItem(
                "Chuy\u1ec3n kho\u1ea3n",
                "Chuy\u1ec3n kho\u1ea3n"
            )
        );

        gvDonHang.EmptyDataText =
            "Ch\u01b0a c\u00f3 \u0111\u01a1n h\u00e0ng n\u00e0o.";

        gvDonHang.Columns[0].HeaderText =
            "M\u00e3 \u0111\u01a1n h\u00e0ng";

        gvDonHang.Columns[1].HeaderText =
            "Ng\u00e0y \u0111\u01a1n h\u00e0ng";

        gvDonHang.Columns[2].HeaderText =
            "Tr\u1ea1ng th\u00e1i";

        gvDonHang.Columns[3].HeaderText =
            "M\u00e3 \u0111\u1eb7t b\u00e0n";

        gvDonHang.Columns[4].HeaderText =
            "M\u00e3 b\u00e0n";

        gvDonHang.Columns[5].HeaderText =
            "M\u00e3 kh\u00e1ch h\u00e0ng";

        gvDonHang.Columns[6].HeaderText =
            "M\u00e3 nh\u00e2n vi\u00ean";

        gvDonHang.Columns[7].HeaderText =
            "Thanh to\u00e1n";

        gvDonHang.Columns[8].HeaderText =
            "Thao t\u00e1c";
    }

</script>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <h3 class="mb-4 font-weight-bold text-white">
        <i class="fas fa-file-invoice-dollar text-warning mr-2"></i>
        Qu&#7843;n L&#253; &#272;&#417;n H&#224;ng
        v&#224; Thanh To&#225;n
    </h3>

    <asp:Label
        ID="lblThongBao"
        runat="server"
        Visible="false"
        EnableViewState="false">
    </asp:Label>

    <!-- Add order -->
    <div class="card p-4 mb-4 shadow-sm border-warning">

        <h5 class="text-warning mb-3">
            <i class="fas fa-plus-circle mr-2"></i>
            Th&#234;m &#272;&#417;n H&#224;ng M&#7899;i
        </h5>

        <div class="form-row">

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaDH"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaKH"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaNV"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-3 mb-2">
                <asp:TextBox
                    ID="txtMaDatBan"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-3 mb-2">
                <asp:Button
                    ID="btnThem"
                    runat="server"
                    CssClass="btn btn-warning btn-block font-weight-bold"
                    OnClick="btnThem_Click" />
            </div>

        </div>

        <small class="text-muted">
            M&#227; b&#224;n &#273;&#432;&#7907;c l&#7845;y t&#7915;
            m&#227; &#273;&#7863;t b&#224;n. Kh&#225;ch h&#224;ng,
            nh&#226;n vi&#234;n v&#224; &#273;&#7863;t b&#224;n
            ph&#7843;i t&#7891;n t&#7841;i trong c&#417; s&#7903;
            d&#7919; li&#7879;u.
        </small>

    </div>

    <!-- Payment method -->
    <div class="card p-4 mb-4 shadow-sm">

        <h5 class="text-warning mb-3">
            Ph&#432;&#417;ng Th&#7913;c Thanh To&#225;n
        </h5>

        <div class="form-row">

            <div class="col-md-4 mb-2">
                <asp:DropDownList
                    ID="ddlHinhThuc"
                    runat="server"
                    CssClass="form-control">
                </asp:DropDownList>
            </div>

            <div class="col-md-8 mb-2 text-muted">
                Ch&#7885;n ph&#432;&#417;ng th&#7913;c,
                sau &#273;&#243; nh&#7845;n
                &#8220;Ghi nh&#7853;n thanh to&#225;n&#8221;
                t&#7841;i &#273;&#417;n h&#224;ng t&#432;&#417;ng
                &#7913;ng.
            </div>

        </div>

    </div>

    <!-- Order list -->
    <div class="card shadow-sm">

        <div class="card-header bg-dark border-secondary">

            <h5 class="text-info font-weight-bold mb-0">
                <i class="fas fa-list mr-2"></i>
                Danh S&#225;ch &#272;&#417;n H&#224;ng
            </h5>

        </div>

        <div class="card-body">

            <div class="table-responsive">

                <asp:GridView
                    ID="gvDonHang"
                    runat="server"
                    CssClass="table table-bordered table-hover table-striped text-white"
                    AutoGenerateColumns="False"
                    DataKeyNames="madonhang"
                    OnRowEditing="gvDonHang_RowEditing"
                    OnRowUpdating="gvDonHang_RowUpdating"
                    OnRowCancelingEdit="gvDonHang_RowCancelingEdit"
                    OnRowCommand="gvDonHang_RowCommand"
                    OnRowDeleting="gvDonHang_RowDeleting">

                    <Columns>

                        <asp:BoundField
                            DataField="madonhang"
                            ReadOnly="True" />

                        <asp:BoundField
                            DataField="ngaydonhang"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}"
                            ReadOnly="True" />

                        <asp:BoundField
                            DataField="trangthaidonhang"
                            ReadOnly="True" />

                        <asp:BoundField
                            DataField="madatban"
                            ReadOnly="True" />

                        <asp:BoundField
                            DataField="maban"
                            ReadOnly="True" />

                        <asp:TemplateField>

                            <ItemTemplate>
                                <%#: Eval("makhachhang") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaMaKH"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("makhachhang") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>
                                <%#: Eval("manhanvien") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaMaNV"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("manhanvien") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>

                                <asp:LinkButton
                                    ID="btnThanhToan"
                                    runat="server"
                                    CommandName="ThanhToan"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    CssClass="btn btn-sm btn-success"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('Xac nhan da nhan du tien cho don hang nay?');">
                                    Ghi nh&#7853;n thanh to&#225;n
                                </asp:LinkButton>

                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>

                                <asp:LinkButton
                                    ID="btnSua"
                                    runat="server"
                                    CommandName="Edit"
                                    CssClass="btn btn-sm btn-info mr-1"
                                    CausesValidation="false">
                                    S&#7917;a
                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnXoa"
                                    runat="server"
                                    CommandName="Delete"
                                    CssClass="btn btn-sm btn-danger"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('Ban co chac muon xoa don hang nay khong?');">
                                    X&#243;a
                                </asp:LinkButton>

                            </ItemTemplate>

                            <EditItemTemplate>

                                <asp:LinkButton
                                    ID="btnLuu"
                                    runat="server"
                                    CommandName="Update"
                                    CssClass="btn btn-sm btn-success mr-1">
                                    L&#432;u
                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnHuy"
                                    runat="server"
                                    CommandName="Cancel"
                                    CssClass="btn btn-sm btn-secondary"
                                    CausesValidation="false">
                                    H&#7911;y
                                </asp:LinkButton>

                            </EditItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

</asp:Content>

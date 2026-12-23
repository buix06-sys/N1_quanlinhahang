<%@ Page
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyKho.aspx.cs"
    Inherits="N1_quanlinhahang.QuanLyKho" %>

<script runat="server">

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        txtMaSP.Attributes["placeholder"] =
            "M\u00e3 nguy\u00ean li\u1ec7u";

        txtTenNL.Attributes["placeholder"] =
            "T\u00ean nguy\u00ean li\u1ec7u";

        txtDVT.Attributes["placeholder"] =
            "\u0110\u01a1n v\u1ecb t\u00ednh";

        txtMucToiTheu.Attributes["placeholder"] =
            "M\u1ee9c t\u1ed1i thi\u1ec3u";

        btnThem.Text =
            "Th\u00eam nguy\u00ean li\u1ec7u";

        gvKho.EmptyDataText =
            "Ch\u01b0a c\u00f3 nguy\u00ean li\u1ec7u n\u00e0o.";

        gvKho.Columns[0].HeaderText =
            "M\u00e3 nguy\u00ean li\u1ec7u";

        gvKho.Columns[1].HeaderText =
            "T\u00ean nguy\u00ean li\u1ec7u";

        gvKho.Columns[2].HeaderText =
            "\u0110\u01a1n v\u1ecb t\u00ednh";

        gvKho.Columns[3].HeaderText =
            "M\u1ee9c t\u1ed1i thi\u1ec3u";

        gvKho.Columns[4].HeaderText =
            "Thao t\u00e1c";
    }

</script>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <h3 class="mb-4 font-weight-bold text-white">
        <i class="fas fa-boxes text-warning mr-2"></i>
        Qu&#7843;n L&#253; Kho Nguy&#234;n Li&#7879;u
    </h3>

    <asp:Label
        ID="lblThongBao"
        runat="server"
        Visible="false"
        EnableViewState="false">
    </asp:Label>

    <!-- Add ingredient -->
    <div class="card p-4 mb-4 shadow-sm">

        <h5 class="text-warning mb-3">
            Th&#234;m Nguy&#234;n Li&#7879;u M&#7899;i
        </h5>

        <div class="form-row">

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMaSP"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-3 mb-2">
                <asp:TextBox
                    ID="txtTenNL"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="100">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtDVT"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="20">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mb-2">
                <asp:TextBox
                    ID="txtMucToiTheu"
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
            M&#7913;c t&#7889;i thi&#7875;u c&#243; th&#7875;
            nh&#7853;p 5, 5,5 ho&#7863;c 5.5.
        </small>

    </div>

    <!-- Ingredient list -->
    <div class="card shadow-sm">

        <div class="card-body">

            <div class="table-responsive">

                <asp:GridView
                    ID="gvKho"
                    runat="server"
                    CssClass="table table-bordered table-hover table-striped"
                    AutoGenerateColumns="False"
                    DataKeyNames="masanpham"
                    OnRowEditing="gvKho_RowEditing"
                    OnRowUpdating="gvKho_RowUpdating"
                    OnRowCancelingEdit="gvKho_RowCancelingEdit"
                    OnRowDeleting="gvKho_RowDeleting">

                    <Columns>

                        <asp:BoundField
                            DataField="masanpham"
                            ReadOnly="True" />

                        <asp:TemplateField>

                            <ItemTemplate>
                                <%#: Eval("tennl") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaTenNL"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    Text='<%# Bind("tennl") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>
                                <%#: Eval("donvitinh") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaDVT"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("donvitinh") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>
                                <%#: Eval("muctoithieunl", "{0:0.##}") %>
                            </ItemTemplate>

                            <EditItemTemplate>
                                <asp:TextBox
                                    ID="txtSuaMucToiThieu"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    Text='<%# Bind("muctoithieunl", "{0:0.##}") %>'>
                                </asp:TextBox>
                            </EditItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField>

                            <ItemTemplate>

                                <asp:LinkButton
                                    ID="btnSua"
                                    runat="server"
                                    CommandName="Edit"
                                    CausesValidation="false"
                                    CssClass="btn btn-sm btn-info mr-1">
                                    S&#7917;a
                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnXoa"
                                    runat="server"
                                    CommandName="Delete"
                                    CausesValidation="false"
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Ban co chac muon xoa nguyen lieu nay?');">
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
                                    CausesValidation="false"
                                    CssClass="btn btn-sm btn-secondary">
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

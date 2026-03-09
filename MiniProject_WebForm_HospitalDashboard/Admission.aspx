<%@ Page Title="Hospital Admissions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admission.aspx.cs" Inherits="MiniProject_WebForm_HospitalDashboard.Admission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm border-0 mb-4">
        <div class="card-body p-4">
            <h3 class="mb-4" style="color: #2c3e50;">Schedule Hospital Admission</h3>
            
            <div class="row mb-3">
                <div class="col-md-6">
                    <label class="form-label fw-bold">Select Patient</label>
                    <asp:DropDownList ID="ddlPatient" runat="server" CssClass="form-select" Required="true"></asp:DropDownList>
                </div>
                <div class="col-md-6">
                    <label class="form-label fw-bold">Select Doctor</label>
                    <asp:DropDownList ID="ddlDoctor" runat="server" CssClass="form-select" Required="true"></asp:DropDownList>
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-6">
                    <label class="form-label fw-bold">Admission Date</label>
                    <asp:TextBox ID="txtAdmissionDate" runat="server" TextMode="Date" CssClass="form-control" Required="true" />
                </div>
                <div class="col-md-6">
                    <label class="form-label fw-bold">Admission Type</label>
                    <asp:DropDownList ID="ddlAdmissionType" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlAdmissionType_SelectedIndexChanged" Required="true">
                        <asp:ListItem Text="Outpatient" Value="Outpatient"></asp:ListItem>
                        <asp:ListItem Text="Inpatient" Value="Inpatient"></asp:ListItem>
                        <asp:ListItem Text="Emergency" Value="Emergency"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <asp:Panel ID="pnlRoomSection" runat="server" Visible="false" CssClass="p-3 mb-3 bg-light rounded border">
                <div class="row">
                    <div class="col-md-6">
                        <label class="form-label fw-bold">Room Type</label>
                        <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged">
                            <asp:ListItem Text="-- Select Room Type --" Value=""></asp:ListItem>
                            <asp:ListItem Text="General" Value="General"></asp:ListItem>
                            <asp:ListItem Text="VIP" Value="VIP"></asp:ListItem>
                            <asp:ListItem Text="ICU" Value="ICU"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <label class="form-label fw-bold">Room Number</label>
                        <asp:DropDownList ID="ddlRoomNumber" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Choose a Room --" Value=""></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </asp:Panel>

            <asp:HiddenField ID="hfAdmissionId" runat="server" />
            <asp:Button ID="btnSave" runat="server" Text="Schedule Admission" CssClass="btn btn-success px-4 py-2" OnClick="btnSave_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="ms-3 fw-bold"></asp:Label>
        </div>
    </div>

    <asp:Panel ID="pnlAdmissionList" runat="server" CssClass="card shadow-sm border-0">
        <div class="card-body p-4" style="overflow-x: auto;">
            <h4 class="mb-3" style="color: #2c3e50;">Admission Records</h4>
            
            <asp:GridView ID="gvAdmissions" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-bordered" DataKeyNames="ID" OnRowCommand="gvAdmissions_RowCommand">
                <HeaderStyle CssClass="table-dark" />
                <Columns>
                    <asp:BoundField DataField="AdmissionDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
                    <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
                    <asp:BoundField DataField="AdmissionType" HeaderText="Type" />
                    <asp:BoundField DataField="RoomType" HeaderText="Room Type" />
                    <asp:BoundField DataField="RoomNumber" HeaderText="Room No." />
                    
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditAction" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-sm btn-primary" CausesValidation="false">Edit</asp:LinkButton>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteAction" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this admission record?');" CausesValidation="false">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
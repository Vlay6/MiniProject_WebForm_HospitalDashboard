<%@ Page Title="Patient Registration" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PatientRegister.aspx.cs" Inherits="MiniProject_WebForm_HospitalDashboard.PatientRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .form-row { display: flex; gap: 15px; margin-bottom: 15px; }
        .form-group { flex: 1; display: flex; flex-direction: column; }
        .form-group input, .form-group select { padding: 8px; border: 1px solid #ccc; border-radius: 4px; }
        .btn-submit { background-color: #28a745; color: white; padding: 10px 20px; border: none; border-radius: 4px; cursor: pointer; font-weight: bold; }
        .table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .table th, .table td { padding: 10px; border: 1px solid #ddd; text-align: left; }
        .table th { background-color: #007bff; color: white; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="card shadow-sm border-0 mb-4">
        <div class="card-body p-4">
            <h3 class="mb-4" style="color: #2c3e50;">Register New Patient</h3>
            
            <div class="row mb-3">
                <div class="col-md-4">
                    <label class="form-label fw-bold">Name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Required="true" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Identification (IC)</label>
                    <asp:TextBox ID="txtIC" runat="server" CssClass="form-control" Required="true" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Gender</label>
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-4">
                    <label class="form-label fw-bold">Date of Birth</label>
                    <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Age</label>
                    <asp:TextBox ID="txtAge" runat="server" TextMode="Number" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Height (cm)</label>
                    <asp:TextBox ID="txtHeight" runat="server" TextMode="Number" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Weight (kg)</label>
                    <asp:TextBox ID="txtWeight" runat="server" TextMode="Number" CssClass="form-control" />
                </div>
            </div>

            <div class="row mb-4">
                <div class="col-md-3">
                    <label class="form-label fw-bold">Phone Number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" Required="true" />
                </div>
                <div class="col-md-3">
                    <label class="form-label fw-bold">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Postcode</label>
                    <asp:TextBox ID="txtPostcode" runat="server" CssClass="form-control" />
                </div>
            </div>

            <asp:HiddenField ID="hfPatientId" runat="server" />
            <asp:Button ID="btnSave" runat="server" Text="Register Patient" CssClass="btn btn-success px-4 py-2" OnClick="btnSave_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="ms-3 text-success fw-bold"></asp:Label>
        </div>
    </div>

    <asp:Panel ID="pnlPatientList" runat="server" CssClass="card shadow-sm border-0">
        <div class="card-body p-4" style="overflow-x: auto;">
            <h4 class="mb-3" style="color: #2c3e50;">Registered Patients List</h4>
            
            <asp:GridView ID="gvPatients" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-bordered" DataKeyNames="ID" OnRowCommand="gvPatients_RowCommand">
                <HeaderStyle CssClass="table-dark" />
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="Identification" HeaderText="IC" />
                    <asp:BoundField DataField="DOB" HeaderText="DOB" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="Age" HeaderText="Age" />
                    <asp:BoundField DataField="Gender" HeaderText="Gender" />
                    <asp:BoundField DataField="Height" HeaderText="Height" />
                    <asp:BoundField DataField="Weight" HeaderText="Weight" />
                    <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Address" HeaderText="Address" />
                    <asp:BoundField DataField="Postcode" HeaderText="Postcode" />
                    
                    <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditAction" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-sm btn-primary mb-1" CausesValidation="false">Edit</asp:LinkButton>
        
                        <asp:LinkButton ID="btnDelete" runat="server" 
                            CommandName="DeleteAction" 
                            CommandArgument='<%# Eval("ID") %>' 
                            CssClass="btn btn-sm btn-danger mb-1" 
                            OnClientClick="return confirm('Are you sure you want to permanently delete this patient? This will also remove all their admission and appointment records.');" 
                            CausesValidation="false">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
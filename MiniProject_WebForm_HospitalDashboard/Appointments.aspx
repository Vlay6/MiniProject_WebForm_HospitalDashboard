<%@ Page Title="Schedule Appointment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Appointments.aspx.cs" Inherits="MiniProject_WebForm_HospitalDashboard.Appointment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .calendar-table th { background-color: #343a40; color: white; text-align: center; font-size: 0.9rem; }
        .calendar-table td { padding: 5px !important; vertical-align: middle; }
        .slot-btn { font-size: 0.85rem; font-weight: bold; padding: 10px 0; border-radius: 4px; transition: 0.2s; }
        .slot-free { border: 1px dashed #ccc; color: #6c757d; background: transparent; }
        .slot-free:hover { background: #e9ecef; color: #333; }
        .slot-booked { box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2 style="color: #2c3e50; font-weight: bold;">📅 Schedule Appointment</h2>
    </div>

    <div class="row">
        <div class="col-lg-8">
            <div class="card shadow-sm border-0">
                <div class="card-body p-4">
                    
                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <asp:Button ID="btnPrevWeek" runat="server" Text="&laquo; Prev Week" CssClass="btn btn-outline-secondary fw-bold" OnClick="btnPrevWeek_Click" />
                        <h4 class="mb-0 fw-bold" style="color: #2c3e50;">
                            <asp:Label ID="lblWeekRange" runat="server"></asp:Label>
                        </h4>
                        <asp:Button ID="btnNextWeek" runat="server" Text="Next Week &raquo;" CssClass="btn btn-outline-secondary fw-bold" OnClick="btnNextWeek_Click" />
                    </div>

                    <div class="table-responsive">
                        <asp:Table ID="tblCalendar" runat="server" CssClass="table table-bordered calendar-table w-100"></asp:Table>
                    </div>

                </div>
            </div>
        </div>

        <div class="col-lg-4">
            
            <asp:Panel ID="pnlPlaceholder" runat="server" CssClass="card shadow-sm border-0 bg-light text-center p-5 h-100 d-flex justify-content-center">
                <h5 class="text-muted">Select an available slot or an existing appointment on the calendar to manage it.</h5>
            </asp:Panel>

            <asp:Panel ID="pnlActionForm" runat="server" Visible="false" CssClass="card shadow-sm border-0 h-100">
                <div class="card-body p-4">
                    <h4 class="mb-1" style="color: #2c3e50;"><asp:Label ID="lblFormTitle" runat="server"></asp:Label></h4>
                    <p class="text-muted fw-bold mb-4"><asp:Label ID="lblSelectedDateTime" runat="server"></asp:Label></p>
                    
                    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3"></asp:Label>

                    <div class="mb-3">
                        <label class="form-label fw-bold">Select Patient</label>
                        <asp:DropDownList ID="ddlPatient" runat="server" CssClass="form-select" Required="true"></asp:DropDownList>
                    </div>

                    <div class="mb-4">
                        <label class="form-label fw-bold">Select Doctor</label>
                        <asp:DropDownList ID="ddlDoctor" runat="server" CssClass="form-select" Required="true"></asp:DropDownList>
                    </div>

                    <asp:HiddenField ID="hfApptID" runat="server" />
                    <asp:HiddenField ID="hfSelectedDate" runat="server" />
                    <asp:HiddenField ID="hfSelectedTime" runat="server" />

                    <asp:Button ID="btnSave" runat="server" Text="Confirm" CssClass="btn btn-success w-100 py-2 mb-2 fw-bold" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete Appointment" CssClass="btn btn-outline-danger w-100 py-2 mb-2 fw-bold" OnClick="btnDelete_Click" OnClientClick="return confirm('Are you sure you want to cancel this appointment?');" />
                    <asp:Button ID="btnCancelForm" runat="server" Text="Cancel" CssClass="btn btn-secondary w-100 py-2 fw-bold" CausesValidation="false" OnClick="btnCancelForm_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>

</asp:Content>
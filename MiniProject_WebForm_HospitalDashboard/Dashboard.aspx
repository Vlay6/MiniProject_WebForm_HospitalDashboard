<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MiniProject_WebForm_HospitalDashboard.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2 style="color: #2c3e50; font-weight: bold;">DHS System Overview</h2>
        <h5 class="text-muted">Welcome back, <asp:Label ID="lblUsername" runat="server"></asp:Label>!</h5>
    </div>

    <div class="row">
        <div class="col-md-4 mb-4">
            <div class="card shadow-sm border-0 h-100" style="border-left: 5px solid #007bff !important;">
                <div class="card-body">
                    <h5 class="card-title text-primary fw-bold">Patients</h5>
                    <p class="card-text text-muted">Register new patients or update existing medical profiles.</p>
                    
                    <h1 class="my-3 text-primary fw-bold">
                        <asp:Label ID="lblPatientCount" runat="server" Text="0"></asp:Label>
                    </h1>
                    
                    <a href="PatientRegister.aspx" class="btn btn-outline-primary mt-2">Manage Patients</a>
                </div>
            </div>
        </div>
        
        <div class="col-md-4 mb-4">
            <div class="card shadow-sm border-0 h-100" style="border-left: 5px solid #28a745 !important;">
                <div class="card-body">
                    <h5 class="card-title text-success fw-bold">Admissions</h5>
                    <p class="card-text text-muted">Process hospital admissions and assign wards.</p>
                    
                    <h1 class="my-3 text-success fw-bold">
                        <asp:Label ID="lblAdmissionCount" runat="server" Text="0"></asp:Label>
                    </h1>

                    <a href="Admission.aspx" class="btn btn-outline-success mt-2">View Admissions</a>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-4">
            <div class="card shadow-sm border-0 h-100" style="border-left: 5px solid #17a2b8 !important;">
                <div class="card-body">
                    <h5 class="card-title text-info fw-bold">Appointments</h5>
                    <p class="card-text text-muted">Schedule and manage upcoming clinical visits.</p>
                    
                    <h1 class="my-3 text-info fw-bold">
                        <asp:Label ID="lblAppointmentCount" runat="server" Text="0"></asp:Label>
                    </h1>

                    <a href="Appointments.aspx" class="btn btn-outline-info mt-2">Check Schedule</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
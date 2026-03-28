<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ticket.aspx.cs" Inherits="cinemas_Kumari.Ticket" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-5">

    <div class="card shadow-lg p-4 text-center">

        <h2 class="mb-3">🎟️ Booking Confirmation</h2>

        <asp:Label ID="lblTicket" runat="server" CssClass="alert alert-success d-block mb-3"></asp:Label>

        <a href="ViewMovies.aspx" class="btn btn-primary">Back to Movies</a>

    </div>

</div>

</asp:Content>
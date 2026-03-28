<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewMovies.aspx.cs" Inherits="cinemas_Kumari.ViewMovies" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-4">
    <h2 class="text-center mb-4">🎬 Movie List</h2>

    <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-hover text-center"
        AutoGenerateColumns="true">
    </asp:GridView>
</div>

</asp:Content>
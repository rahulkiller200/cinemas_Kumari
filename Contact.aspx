<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Cinemas_kumari.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <h2 id="title"><%: Title %>.</h2>
        <h3>Your contact page.</h3>
        <address>
            Kumari Cinemas<br />
            Sanepa, KTM 98052-6399<br />
            <abbr title="Phone">P:</abbr>
            986.273.8557
        </address>

        <address>
            <strong>Support:</strong>   <a href="mailto:Support@example.com">Support@kumaricinemas.com</a><br />
            <strong>Marketing:</strong> <a href="mailto:Marketing@example.com">Marketing@gmail.com</a><br />
        </address>
    </main>
</asp:Content>

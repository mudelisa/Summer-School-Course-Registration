<%@ Page Title="" Language="C#" MasterPageFile="~/Ogrenci.Master" AutoEventWireup="true" CodeBehind="OgrenciDersKaydı.aspx.cs" Inherits="WebApplication2.DersKayit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <form id="form1" runat="server">
        <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
        
        <h3>Dersler:</h3>
        <asp:Repeater ID="RepeaterDersler" runat="server">
            <HeaderTemplate>
                <table class="table table-striped">
                    <thead>
                        <tr>
                            <th>Ders ID</th>
                            <th>Ders Adı</th>
                            <th>Kontenjan</th>
                            <th>Seç</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("DERSID") %></td>
                    <td><%# Eval("DERSAD") %></td>
                    <td><%# Eval("KONTENJAN") %></td>
                    <td>
                        <asp:Button ID="btnSec" runat="server" Text="Seç" CommandArgument='<%# Eval("DERSID") %>' OnClick="btnSec_Click" />
                    </td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>

    </form>
</asp:Content>

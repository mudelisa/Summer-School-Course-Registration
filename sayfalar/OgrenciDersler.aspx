<%@ Page Title="" Language="C#" MasterPageFile="~/Ogrenci.Master" AutoEventWireup="true" CodeBehind="OgrenciDersler.aspx.cs" Inherits="WebApplication2.OgrenciDersler" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <form id="form1" runat="server">
        <h3>Öğrencinin Kaydolduğu Dersler:</h3>
        <asp:Repeater ID="RepeaterOgrenciDersler" runat="server">
            <HeaderTemplate>
                <table class="table table-striped" style="float: right;">
                    <thead>
                        <tr>
                            <th>Ders ID</th>
                            <th>Ders Adı</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("DERSID") %></td>
                    <td><%# Eval("DERSAD") %></td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </form>
</asp:Content>

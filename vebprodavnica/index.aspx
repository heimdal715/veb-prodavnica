<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="vebprodavnica.index" %>

<!DOCTYPE html>

<html>
<head runat="server">
 <title>Почетна | Веб продавница</title>
 <meta charset="utf-8" />
 <link href="appdata/Style.css" rel="stylesheet" />
</head>
<body>
 <form id="form1" runat="server">
 <div id="container">
 <!-------------------------- header ---------------------->
 <table id="header">
 <tr id="prvavrsta">
 <td id="zadatak">Задатак Б17</td>
 <td id="naslov">Веб продавница</td>
 </tr>
 <tr id="drugavrsta">
 <td><img src="appdata/webshop.png" id="logoslika"/></td>
 <td id="podnaslov">Веб продавница</td>
 </tr>
 </table>
 <div id="margina">
 <!-------------------------- sredina (podaci) ---------------------->
 <table id="sredina">
 <tr> <!-- horizontalna linija -->
 <td colspan="7"><hr /></td>
 </tr>
 <tr> <!-- tekst - parametri za pretragu -->
 <td colspan="7">Параметри за претрагу : </td>
 </tr>
 <tr> <!-- 1. vrsta podaci -->
 <td><asp:Label ID="Label1" runat="server" Text="Произвођач :">
 </asp:Label></td>
 <td><asp:DropDownList ID="DropDownList1" runat="server">
 </asp:DropDownList></td>\<td><asp:Label ID="Label2" runat="server" Text="Камера :">
 </asp:Label></td>
 <td><asp:DropDownList ID="DropDownList2" runat="server">
 </asp:DropDownList></td>
 <td><asp:Label ID="Label3" runat="server" Text="Екран :">
 </asp:Label></td>
 <td><asp:DropDownList ID="DropDownList3" runat="server">
 </asp:DropDownList></td>
 <td colspan="2"><asp:Button ID="Button1" runat="server" Text="Тражи"
 OnClick="Button1_Click" /></td>
 </tr>
 <tr> <!-- 2. vrsta podaci -->
 <td><asp:Label ID="Label4" runat="server" Text="RAM :">
 </asp:Label></td>
 <td><asp:DropDownList ID="DropDownList4" runat="server">
 <asp:ListItem></asp:ListItem>
 <asp:ListItem>512MB</asp:ListItem>
 <asp:ListItem>1GB</asp:ListItem>
 <asp:ListItem>1.5GB</asp:ListItem>
 <asp:ListItem>2GB</asp:ListItem>
 <asp:ListItem>3GB</asp:ListItem>
 </asp:DropDownList></td>
 <td></td>
 <td></td>
 <td><asp:Label ID="Label5" runat="server" Text="Процесор :">
 </asp:Label></td>
 <td><asp:DropDownList ID="DropDownList5" runat="server">
 </asp:DropDownList></td>
 </tr>
 <tr> <!-- horizontalna linija -->
 <td colspan="7"><hr /></td>
 </tr>
 </table>
 <!-------------------------- Tabela ---------------------->
 <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
 <Columns>
 <asp:ImageField DataImageUrlField="Slika"
 SortExpression="Slika" ControlStyle-Height="100px"
 ControlStyle-Width="150px">
 <ControlStyle Height="200px" Width="150px"></ControlStyle>
 <HeaderStyle Width="200px" />
 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
 </asp:ImageField>
 <asp:TemplateField HeaderText="Карактеристике">
 <ItemTemplate>

<div id="razmak"><b><%# Eval("Naziv")%></b></div>

<div>Произвођач : <%# Eval("Proizvodjac") %></div>
 <div>RAM: <%# Eval("Ram") %></div>
 <div>Процесор : <%# Eval("Procesor") %></div>
 <div>Екран :<%# Eval("Ekran") %></div>
 <div>Камера : <%# Eval("Kamera") %></div>
 </ItemTemplate>
 <HeaderStyle ForeColor="White"/>
 </asp:TemplateField>
 <asp:BoundField DataField="Cena" HeaderText="Цена"
 SortExpression="Cena" >
 <HeaderStyle Width="150px" ForeColor="White" />
 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle BackColor="#1F4A6F" />
 </asp:GridView>
 </div>
     <!-------------------------- footer ---------------------->
 <table id="footer">
 <tr>
 <td id="skola">Техничка школа Младеновац</td>
 <td><a href="uputstvo.html">Упутство</a></td>
 <td><a href="oautoru.html">О аутору</a></td>
 </tr>
 </table>
 </div>
 </form>
</body>
</html>

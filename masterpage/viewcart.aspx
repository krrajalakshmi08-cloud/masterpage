<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewcart.aspx.cs" Inherits="masterpage.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .GridViewStyle {
            border-collapse: collapse;
        }
        .GridViewStyle th {
            border: 1px solid #ccc;
        }
        .GridViewStyle td {
            border: 1px solid #ccc;
        }
        .fa-2x {
            font-size: 2em;
        }
    </style>
</head>
<body>
    <form id="formMain" runat="server">

        <br />
        <br />
        <br />
        <br />
        <br />
        <br />

        <br /><br />

        <asp:GridView ID="GridView1" runat="server" Height="243px" Width="1030px"
            CssClass="GridViewStyle"
            GridLines="None" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="cart_id" ForeColor="#333333"
            OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowDeleting="GridView1_RowDeleting"
            OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:CommandField ShowEditButton="True" />
                <asp:CommandField ShowDeleteButton="True" />
                <asp:BoundField DataField="name" HeaderText="product name" />
                <asp:BoundField DataField="price" HeaderText="product price" />
                <asp:ImageField DataImageUrlField="image" HeaderText="product image">
                    <ControlStyle Height="150px" Width="150px" />
                </asp:ImageField>
                <asp:BoundField DataField="quantity" HeaderText="quantity" />
                <asp:BoundField DataField="sub_total" HeaderText="subtotal" />
            </Columns>
            <EditRowStyle BackColor="#999999" />
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#E9E7E2" />
            <SortedAscendingHeaderStyle BackColor="#506C8C" />
            <SortedDescendingCellStyle BackColor="#FFFDF8" />
            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
        </asp:GridView>

        <br /><br />

        <asp:Label ID="Label1" runat="server" CssClass="fa-2x" Text="Grand Total:"></asp:Label>
        <asp:Label ID="Label2" runat="server" CssClass="fa-2x" Text="₹"></asp:Label>
        <asp:Label ID="Label3" runat="server" CssClass="fa-2x" Text="Label"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button2" runat="server" Height="47px" OnClick="Button2_Click" Text="CONFIRM BOOKING" Width="193px" />
        <asp:Label ID="Label4" runat="server" Text="Label"></asp:Label>
        
        <div>
        </div>
    </form>
</body>
</html>
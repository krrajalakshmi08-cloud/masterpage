<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="prodctdetail.aspx.cs" Inherits="masterpage.prodctdetail" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        /* Place your CSS code here, exactly as provided */
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f2f2f2;
        }
        .product-card { max-width: 1000px; margin: 50px auto; background-color: #ffffff; border-radius: 12px; box-shadow: 0 8px 30px rgba(0, 0, 0, 0.08); overflow: hidden; display: flex; flex-wrap: wrap; padding: 30px; }
        .product-image { flex: 1; min-width: 300px; padding: 20px; text-align: center; }
        .product-image img { max-width: 100%; border-radius: 10px; box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1); }
        .product-details { flex: 1; min-width: 300px; padding: 20px; }
        .product-details h2 { font-size: 30px; color: #222; margin-bottom: 10px; }
        .product-details p.description { font-size: 16px; color: #555; margin-bottom: 20px; }
        .product-details .price { font-size: 26px; font-weight: bold; color: #e53935; margin-bottom: 25px; }
        .quantity-wrapper { display: flex; align-items: center; gap: 10px; margin-bottom: 25px; }
        .quantity-wrapper input[type="text"] { width: 60px; height: 40px; text-align: center; font-size: 18px; border: 1px solid #ccc; border-radius: 6px; }
        .quantity-wrapper button { padding: 8px 14px; font-size: 18px; border: none; background-color: #007bff; color: #fff; border-radius: 6px; cursor: pointer; }
        .quantity-wrapper button:hover { background-color: #0056b3; }
        .action-buttons { display: flex; gap: 15px; }
        .action-buttons button { padding: 12px 20px; font-size: 16px; border: none; border-radius: 6px; cursor: pointer; transition: 0.3s; }
        .add-to-cart { background-color: #ff9800; color: #000; }
        .add-to-cart:hover { background-color: #e68900; }
        .continue-shopping { background-color: #4caf50; color: #fff; }
        .continue-shopping:hover { background-color: #388e3c; }
        @media (max-width: 768px) {
            .product-card { flex-direction: column; align-items: center; }
            .product-details { text-align: center; }
            .action-buttons { flex-direction: column; width: 100%; }
            .action-buttons button { width: 100%; }
        }
        .auto-style1 {
            margin-top: 0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="product-card">
            <!-- Product Image -->
            <div class="product-image">
                <asp:Image ID="Image1" runat="server" Width="350px" Height="350px" />
            </div>

            <!-- Product Details -->
            <div class="product-details">
                <h2><asp:Label ID="Label2" runat="server" Text="Product Name"></asp:Label></h2>
                <p class="description"><asp:Label ID="Label1" runat="server" Text="Product description here..."></asp:Label></p>
                <div class="price">₹ <asp:Label ID="Label3" runat="server"></asp:Label></div>
                <div class="quantity-wrapper">
                    <asp:TextBox ID="TextBox1" runat="server" Width="60px"></asp:TextBox>
                    <asp:Button ID="Button1" runat="server" Text="+" Width="40px" Height="40px" OnClick="Button1_Click" />
                    <asp:Button ID="Button2" runat="server" Text="-" Width="40px" Height="40px" OnClick="Button2_Click" />
                    <asp:Label ID="Label4" runat="server" Text="" ForeColor="Red" Font-Bold="True" Visible="False"></asp:Label>
                </div>
                <!-- Buttons -->
                <div class="action-buttons">
                    <asp:Button ID="AddToCartButton" runat="server" Text="Add to Cart" CssClass="add-to-cart" Width="180px" Height="50px" OnClick="AddToCartButton_Click" />
                    <asp:Button ID="ContinueButton" runat="server" Text="View Cart" CssClass="continue-shopping" Width="180px" Height="50px" OnClick="ContinueButton_Click" />
                    <asp:Button ID="Button3" runat="server" BackColor="#FFFF99" CssClass="auto-style1" ForeColor="#9900FF" Height="50px" OnClick="Button3_Click" Text="Continue Shopping" Width="151px" />
                </div>
                <asp:Label ID="Label5" runat="server" Text="" Visible="False"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>

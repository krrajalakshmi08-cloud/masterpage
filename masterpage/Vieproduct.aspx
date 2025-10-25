<%@ Page Title="View Products" Language="C#" MasterPageFile="~/Site2.Master" AutoEventWireup="true" CodeBehind="Vieproduct.aspx.cs" Inherits="masterpage.Vieproduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        /* Container Layout */
        .product-list {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 25px;
            padding: 30px;
        }

        /* Product Card Styling */
        .product-card {
            background-color: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.15);
            transition: all 0.3s ease;
            padding: 15px;
            text-align: center;
            width: 230px;
            cursor: pointer;
            overflow: hidden;
        }

        /* Hover pop-up / shadow effect */
        .product-card:hover {
            transform: translateY(-8px) scale(1.03);
            box-shadow: 0 10px 25px rgba(0, 0, 0, 0.25);
        }

        /* Image Styling */
        .product-image {
            border-radius: 10px;
            object-fit: cover;
            height: 180px;
            width: 200px;
            transition: transform 0.3s ease;
        }

        /* Slight zoom on image hover */
        .product-card:hover .product-image {
            transform: scale(1.05);
        }

        /* Text Styling */
        .product-info {
            margin-top: 10px;
        }

        .product-name {
            font-weight: bold;
            font-size: 16px;
            color: #333;
            display: block;
            margin-bottom: 5px;
        }

        .product-price {
            color: #27ae60;
            font-size: 15px;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .product-description {
            color: #777;
            font-size: 14px;
        }

        /* Responsive Design */
        @media screen and (max-width: 768px) {
            .product-card {
                width: 45%;
            }
        }

        @media screen and (max-width: 480px) {
            .product-card {
                width: 90%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-list">
        <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal">
            <ItemTemplate>
                <div class="product-card">
                    <asp:ImageButton 
                        ID="ImageButton1" 
                        runat="server" 
                        ImageUrl='<%# Eval("image") %>' 
                        Height="180px" Width="200px"
                        CommandArgument='<%# Eval("product_id") %>'
                        OnCommand="ImageButton1_Command"
                        CssClass="product-image" />
                    
                    <div class="product-info">
                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("name") %>' CssClass="product-name"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Text='<%# "₹" + Eval("price") %>' CssClass="product-price"></asp:Label>
                        <asp:Label ID="Label3" runat="server" Text='<%# Eval("description") %>' CssClass="product-description"></asp:Label>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>
    </div>
</asp:Content>
